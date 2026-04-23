using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;

namespace ScientificArticlesDBAdmin;

public static class DatabaseHelper
{
    private static string ConnectionString => $"Data Source={AppData.DatabasePath}";

    public static void CreateDatabaseWithFakeData()
    {
        var directory = Path.GetDirectoryName(AppData.DatabasePath);
        if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        if (File.Exists(AppData.DatabasePath))
            File.Delete(AppData.DatabasePath);

        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using (var pragma = connection.CreateCommand())
        {
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            pragma.ExecuteNonQuery();
        }

        using (var command = connection.CreateCommand())
        {
            command.CommandText = GetSchemaSql();
            command.ExecuteNonQuery();
        }

        using var transaction = connection.BeginTransaction();
        SeedLookupTables(connection, transaction);
        SeedAuthors(connection, transaction);
        SeedArticles(connection, transaction);
        transaction.Commit();
    }

    public static DataTable GetArticles(string? author = null, string? academicTitle = null, int? minRating = null, int? maxRating = null, string? journal = null)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        var sql = new StringBuilder(@"
SELECT
    a.id AS 'ID',
    a.title AS 'Название статьи',
    a.publication_date AS 'Дата публикации',
    a.rating AS 'Рейтинг',
    j.name AS 'Журнал',
    COALESCE(GROUP_CONCAT(DISTINCT sf.name), '') AS 'Научные области',
    COALESCE(GROUP_CONCAT(DISTINCT au.last_name || ' ' || au.first_name), '') AS 'Авторы'
FROM Article a
JOIN Journal j ON j.id = a.journal_id
LEFT JOIN ArticleAuthor aa ON aa.article_id = a.id
LEFT JOIN Author au ON au.id = aa.author_id
LEFT JOIN AcademicTitle at ON at.id = au.academic_title_id
LEFT JOIN ArticleScienceField asf ON asf.article_id = a.id
LEFT JOIN ScienceField sf ON sf.id = asf.sciencefield_id
WHERE 1 = 1
");

        using var command = connection.CreateCommand();

        if (!string.IsNullOrWhiteSpace(author))
        {
            sql.AppendLine("AND (au.first_name || ' ' || au.last_name LIKE @author OR au.last_name || ' ' || au.first_name LIKE @author)");
            command.Parameters.AddWithValue("@author", $"%{author}%");
        }

        if (!string.IsNullOrWhiteSpace(academicTitle))
        {
            sql.AppendLine("AND at.title LIKE @academicTitle");
            command.Parameters.AddWithValue("@academicTitle", $"%{academicTitle}%");
        }

        if (minRating.HasValue)
        {
            sql.AppendLine("AND a.rating >= @minRating");
            command.Parameters.AddWithValue("@minRating", minRating.Value);
        }

        if (maxRating.HasValue)
        {
            sql.AppendLine("AND a.rating <= @maxRating");
            command.Parameters.AddWithValue("@maxRating", maxRating.Value);
        }

        if (!string.IsNullOrWhiteSpace(journal))
        {
            sql.AppendLine("AND j.name LIKE @journal");
            command.Parameters.AddWithValue("@journal", $"%{journal}%");
        }

        sql.AppendLine(@"
GROUP BY a.id, a.title, a.publication_date, a.rating, j.name
ORDER BY a.publication_date DESC, a.rating DESC;");

        command.CommandText = sql.ToString();
        using var reader = command.ExecuteReader();
        return ReadReaderToDataTable(reader);
    }

    public static DataTable QueryArticlesByAuthorPeriod(string author, DateTime dateFrom, DateTime dateTo)
    {
        return ExecuteDataTable(@"
SELECT DISTINCT
    a.title AS 'Название статьи',
    a.publication_date AS 'Дата публикации',
    a.rating AS 'Рейтинг',
    j.name AS 'Журнал'
FROM Article a
JOIN Journal j ON j.id = a.journal_id
JOIN ArticleAuthor aa ON aa.article_id = a.id
JOIN Author au ON au.id = aa.author_id
WHERE (au.first_name || ' ' || au.last_name LIKE @author OR au.last_name || ' ' || au.first_name LIKE @author)
  AND date(a.publication_date) BETWEEN date(@dateFrom) AND date(@dateTo)
ORDER BY a.publication_date;",
            new SqliteParameter("@author", $"%{author}%"),
            new SqliteParameter("@dateFrom", dateFrom.ToString("yyyy-MM-dd")),
            new SqliteParameter("@dateTo", dateTo.ToString("yyyy-MM-dd")));
    }

    public static DataTable QueryCoauthorsByAuthorPeriod(string author, DateTime dateFrom, DateTime dateTo)
    {
        return ExecuteDataTable(@"
SELECT DISTINCT
    co.last_name || ' ' || co.first_name AS 'Соавтор',
    at.title AS 'Ученое звание',
    p.title AS 'Должность'
FROM Author target
JOIN ArticleAuthor aa1 ON aa1.author_id = target.id
JOIN Article a ON a.id = aa1.article_id
JOIN ArticleAuthor aa2 ON aa2.article_id = a.id
JOIN Author co ON co.id = aa2.author_id AND co.id <> target.id
LEFT JOIN AcademicTitle at ON at.id = co.academic_title_id
LEFT JOIN Position p ON p.id = co.position_id
WHERE (target.first_name || ' ' || target.last_name LIKE @author OR target.last_name || ' ' || target.first_name LIKE @author)
  AND date(a.publication_date) BETWEEN date(@dateFrom) AND date(@dateTo)
ORDER BY 1;",
            new SqliteParameter("@author", $"%{author}%"),
            new SqliteParameter("@dateFrom", dateFrom.ToString("yyyy-MM-dd")),
            new SqliteParameter("@dateTo", dateTo.ToString("yyyy-MM-dd")));
    }

    public static DataTable QueryTopArticlesByField(string scienceField, int topN)
    {
        return ExecuteDataTable(@"
SELECT
    a.title AS 'Название статьи',
    a.rating AS 'Рейтинг',
    a.publication_date AS 'Дата публикации',
    j.name AS 'Журнал'
FROM Article a
JOIN Journal j ON j.id = a.journal_id
JOIN ArticleScienceField asf ON asf.article_id = a.id
JOIN ScienceField sf ON sf.id = asf.sciencefield_id
WHERE sf.name LIKE @scienceField
ORDER BY a.rating DESC, a.publication_date DESC
LIMIT @topN;",
            new SqliteParameter("@scienceField", $"%{scienceField}%"),
            new SqliteParameter("@topN", topN));
    }

    public static DataTable QueryArticleCountByFieldJournalPeriod(string scienceField, string journal, DateTime dateFrom, DateTime dateTo)
    {
        return ExecuteDataTable(@"
SELECT
    sf.name AS 'Научная область',
    j.name AS 'Журнал',
    COUNT(DISTINCT a.id) AS 'Количество статей'
FROM Article a
JOIN Journal j ON j.id = a.journal_id
JOIN ArticleScienceField asf ON asf.article_id = a.id
JOIN ScienceField sf ON sf.id = asf.sciencefield_id
WHERE sf.name LIKE @scienceField
  AND j.name LIKE @journal
  AND date(a.publication_date) BETWEEN date(@dateFrom) AND date(@dateTo)
GROUP BY sf.name, j.name;",
            new SqliteParameter("@scienceField", $"%{scienceField}%"),
            new SqliteParameter("@journal", $"%{journal}%"),
            new SqliteParameter("@dateFrom", dateFrom.ToString("yyyy-MM-dd")),
            new SqliteParameter("@dateTo", dateTo.ToString("yyyy-MM-dd")));
    }

    public static void AddJournal(string name) => ExecuteNonQuery("INSERT INTO Journal(name) VALUES (@name);", new SqliteParameter("@name", name));
    public static void AddScienceField(string name) => ExecuteNonQuery("INSERT INTO ScienceField(name) VALUES (@name);", new SqliteParameter("@name", name));
    public static void AddAcademicTitle(string title) => ExecuteNonQuery("INSERT INTO AcademicTitle(title) VALUES (@title);", new SqliteParameter("@title", title));
    public static void AddPosition(string title) => ExecuteNonQuery("INSERT INTO Position(title) VALUES (@title);", new SqliteParameter("@title", title));

    public static void AddAuthor(string firstName, string lastName, int academicTitleId, int positionId)
        => ExecuteNonQuery(@"INSERT INTO Author(first_name, last_name, academic_title_id, position_id)
                             VALUES (@firstName, @lastName, @academicTitleId, @positionId);",
            new SqliteParameter("@firstName", firstName),
            new SqliteParameter("@lastName", lastName),
            new SqliteParameter("@academicTitleId", academicTitleId),
            new SqliteParameter("@positionId", positionId));

    public static void AddArticle(string title, DateTime publicationDate, int rating, int journalId, List<int> authorIds, List<int> scienceFieldIds)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        var articleId = Convert.ToInt32(ExecuteScalar(connection, transaction,
            @"INSERT INTO Article(title, publication_date, rating, journal_id)
              VALUES (@title, @publicationDate, @rating, @journalId);
              SELECT last_insert_rowid();",
            new SqliteParameter("@title", title),
            new SqliteParameter("@publicationDate", publicationDate.ToString("yyyy-MM-dd")),
            new SqliteParameter("@rating", rating),
            new SqliteParameter("@journalId", journalId)));

        foreach (var authorId in authorIds.Distinct())
        {
            ExecuteNonQuery(connection, transaction,
                "INSERT INTO ArticleAuthor(article_id, author_id) VALUES (@articleId, @authorId);",
                new SqliteParameter("@articleId", articleId),
                new SqliteParameter("@authorId", authorId));
        }

        foreach (var scienceFieldId in scienceFieldIds.Distinct())
        {
            ExecuteNonQuery(connection, transaction,
                "INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (@articleId, @scienceFieldId);",
                new SqliteParameter("@articleId", articleId),
                new SqliteParameter("@scienceFieldId", scienceFieldId));
        }

        transaction.Commit();
    }

    public static DataTable GetLookupTable(string tableName, string displayColumn)
    {
        return ExecuteDataTable($"SELECT id, {displayColumn} AS name FROM {tableName} ORDER BY name;");
    }

    private static DataTable ExecuteDataTable(string sql, params SqliteParameter[] parameters)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var parameter in parameters)
            command.Parameters.Add(parameter);

        using var reader = command.ExecuteReader();
        return ReadReaderToDataTable(reader);
    }

    private static DataTable ReadReaderToDataTable(SqliteDataReader reader)
    {
        var table = new DataTable();

        for (int i = 0; i < reader.FieldCount; i++)
            table.Columns.Add(reader.GetName(i), typeof(string));

        while (reader.Read())
        {
            var row = table.NewRow();
            for (int i = 0; i < reader.FieldCount; i++)
                row[i] = reader.IsDBNull(i) ? string.Empty : Convert.ToString(reader.GetValue(i)) ?? string.Empty;
            table.Rows.Add(row);
        }

        return table;
    }

    private static object? ExecuteScalar(SqliteConnection connection, SqliteTransaction transaction, string sql, params SqliteParameter[] parameters)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        foreach (var parameter in parameters)
            command.Parameters.Add(parameter);
        return command.ExecuteScalar();
    }

    private static void ExecuteNonQuery(string sql, params SqliteParameter[] parameters)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var parameter in parameters)
            command.Parameters.Add(parameter);
        command.ExecuteNonQuery();
    }

    private static void ExecuteNonQuery(SqliteConnection connection, SqliteTransaction transaction, string sql, params SqliteParameter[] parameters)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        foreach (var parameter in parameters)
            command.Parameters.Add(parameter);
        command.ExecuteNonQuery();
    }

    private static void SeedLookupTables(SqliteConnection connection, SqliteTransaction transaction)
    {
        string[] journals =
        {
            "Вестник университета",
            "Современная наука",
            "Физика и технологии",
            "Биомедицинские исследования",
            "Философский журнал"
        };

        string[] fields =
        {
            "Квантовая оптика",
            "Молекулярная физика",
            "Генная инженерия",
            "Философия науки",
            "Информационные технологии",
            "Математическое моделирование"
        };

        string[] titles =
        {
            "Доцент",
            "Профессор",
            "Кандидат наук",
            "Доктор наук",
            "Старший научный сотрудник"
        };

        string[] positions =
        {
            "Преподаватель",
            "Доцент кафедры",
            "Профессор кафедры",
            "Научный сотрудник",
            "Заведующий лабораторией"
        };

        foreach (var item in journals)
            ExecuteNonQuery(connection, transaction, "INSERT INTO Journal(name) VALUES (@name);", new SqliteParameter("@name", item));
        foreach (var item in fields)
            ExecuteNonQuery(connection, transaction, "INSERT INTO ScienceField(name) VALUES (@name);", new SqliteParameter("@name", item));
        foreach (var item in titles)
            ExecuteNonQuery(connection, transaction, "INSERT INTO AcademicTitle(title) VALUES (@title);", new SqliteParameter("@title", item));
        foreach (var item in positions)
            ExecuteNonQuery(connection, transaction, "INSERT INTO Position(title) VALUES (@title);", new SqliteParameter("@title", item));
    }

    private static void SeedAuthors(SqliteConnection connection, SqliteTransaction transaction)
    {
        var authors = new (string FirstName, string LastName, int AcademicTitleId, int PositionId)[]
        {
            ("Иван", "Петров", 1, 2),
            ("Анна", "Соколова", 2, 3),
            ("Дмитрий", "Кузнецов", 3, 4),
            ("Елена", "Иванова", 4, 5),
            ("Сергей", "Орлов", 5, 4),
            ("Мария", "Волкова", 1, 1),
            ("Олег", "Смирнов", 2, 2),
            ("Наталья", "Федорова", 3, 1)
        };

        foreach (var author in authors)
        {
            ExecuteNonQuery(connection, transaction,
                @"INSERT INTO Author(first_name, last_name, academic_title_id, position_id)
                  VALUES (@firstName, @lastName, @academicTitleId, @positionId);",
                new SqliteParameter("@firstName", author.FirstName),
                new SqliteParameter("@lastName", author.LastName),
                new SqliteParameter("@academicTitleId", author.AcademicTitleId),
                new SqliteParameter("@positionId", author.PositionId));
        }
    }

    private static void SeedArticles(SqliteConnection connection, SqliteTransaction transaction)
    {
        var articles = new[]
        {
            new { Title = "Квантовые эффекты в оптических системах", Date = "2022-03-15", Rating = 88, JournalId = 3, Authors = new[] { 1, 2 }, Fields = new[] { 1 } },
            new { Title = "Методы молекулярного анализа сложных структур", Date = "2022-09-21", Rating = 76, JournalId = 2, Authors = new[] { 3, 5 }, Fields = new[] { 2 } },
            new { Title = "Современные подходы к генной инженерии", Date = "2023-01-10", Rating = 95, JournalId = 4, Authors = new[] { 4, 6 }, Fields = new[] { 3 } },
            new { Title = "Философия науки в эпоху цифровизации", Date = "2023-04-18", Rating = 67, JournalId = 5, Authors = new[] { 2, 8 }, Fields = new[] { 4 } },
            new { Title = "Моделирование распределенных информационных систем", Date = "2023-06-09", Rating = 91, JournalId = 1, Authors = new[] { 1, 7, 8 }, Fields = new[] { 5, 6 } },
            new { Title = "Новые методы численного моделирования", Date = "2024-02-12", Rating = 83, JournalId = 2, Authors = new[] { 7, 3 }, Fields = new[] { 6 } },
            new { Title = "Биофизические аспекты редактирования генома", Date = "2024-05-30", Rating = 98, JournalId = 4, Authors = new[] { 4, 5, 6 }, Fields = new[] { 2, 3 } },
            new { Title = "Интеллектуальный анализ научных публикаций", Date = "2024-11-08", Rating = 89, JournalId = 1, Authors = new[] { 1, 2, 7 }, Fields = new[] { 5 } },
            new { Title = "Теоретические основания междисциплинарных исследований", Date = "2025-01-19", Rating = 73, JournalId = 5, Authors = new[] { 8, 2 }, Fields = new[] { 4, 6 } },
            new { Title = "Алгоритмы обработки экспериментальных данных", Date = "2025-03-03", Rating = 86, JournalId = 1, Authors = new[] { 3, 7 }, Fields = new[] { 5, 6 } }
        };

        foreach (var article in articles)
        {
            var articleId = Convert.ToInt32(ExecuteScalar(connection, transaction,
                @"INSERT INTO Article(title, publication_date, rating, journal_id)
                  VALUES (@title, @publicationDate, @rating, @journalId);
                  SELECT last_insert_rowid();",
                new SqliteParameter("@title", article.Title),
                new SqliteParameter("@publicationDate", article.Date),
                new SqliteParameter("@rating", article.Rating),
                new SqliteParameter("@journalId", article.JournalId)));

            foreach (var authorId in article.Authors.Distinct())
            {
                ExecuteNonQuery(connection, transaction,
                    "INSERT INTO ArticleAuthor(article_id, author_id) VALUES (@articleId, @authorId);",
                    new SqliteParameter("@articleId", articleId),
                    new SqliteParameter("@authorId", authorId));
            }

            foreach (var fieldId in article.Fields.Distinct())
            {
                ExecuteNonQuery(connection, transaction,
                    "INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (@articleId, @fieldId);",
                    new SqliteParameter("@articleId", articleId),
                    new SqliteParameter("@fieldId", fieldId));
            }
        }
    }

    private static string GetSchemaSql() => @"
CREATE TABLE Journal(
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL UNIQUE
);

CREATE TABLE AcademicTitle(
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    title TEXT NOT NULL UNIQUE
);

CREATE TABLE Position(
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    title TEXT NOT NULL UNIQUE
);

CREATE TABLE ScienceField(
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL UNIQUE
);

CREATE TABLE Author(
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    first_name TEXT NOT NULL,
    last_name TEXT NOT NULL,
    academic_title_id INTEGER NOT NULL,
    position_id INTEGER NOT NULL,
    FOREIGN KEY (academic_title_id) REFERENCES AcademicTitle(id),
    FOREIGN KEY (position_id) REFERENCES Position(id)
);

CREATE TABLE Article(
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    title TEXT NOT NULL,
    publication_date TEXT NOT NULL,
    rating INTEGER NOT NULL CHECK(rating >= 0 AND rating <= 100),
    journal_id INTEGER NOT NULL,
    FOREIGN KEY (journal_id) REFERENCES Journal(id)
);

CREATE TABLE ArticleAuthor(
    article_id INTEGER NOT NULL,
    author_id INTEGER NOT NULL,
    PRIMARY KEY(article_id, author_id),
    FOREIGN KEY (article_id) REFERENCES Article(id) ON DELETE CASCADE,
    FOREIGN KEY (author_id) REFERENCES Author(id) ON DELETE CASCADE
);

CREATE TABLE ArticleScienceField(
    article_id INTEGER NOT NULL,
    sciencefield_id INTEGER NOT NULL,
    PRIMARY KEY(article_id, sciencefield_id),
    FOREIGN KEY (article_id) REFERENCES Article(id) ON DELETE CASCADE,
    FOREIGN KEY (sciencefield_id) REFERENCES ScienceField(id) ON DELETE CASCADE
);
";
}

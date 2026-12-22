using System.Data;
using Microsoft.Data.Sqlite;

namespace ScientificArticlesDBAdmin;

public static class DatabaseHelper
{
    private static string ConnectionString()
    {
        SqliteConnectionStringBuilder settings = new SqliteConnectionStringBuilder();
        settings.DataSource = AppData.DatabasePath;
        settings.ForeignKeys = true;
        return settings.ToString();
    }

    public static void CreateDatabase()
    {
        string script = File.ReadAllText(AppData.ScriptPath);
        Directory.CreateDirectory(Path.GetDirectoryName(AppData.DatabasePath) ?? AppContext.BaseDirectory);
        using SqliteConnection connection = new SqliteConnection(ConnectionString());
        connection.Open();

        // Если загрузка примеров прервётся, старые записи останутся на месте.
        using SqliteTransaction transaction = connection.BeginTransaction();
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = @"
DROP TABLE IF EXISTS ArticleAuthor;
DROP TABLE IF EXISTS ArticleScienceField;
DROP TABLE IF EXISTS Article;
DROP TABLE IF EXISTS Author;
DROP TABLE IF EXISTS Journal;
DROP TABLE IF EXISTS AcademicTitle;
DROP TABLE IF EXISTS Position;
DROP TABLE IF EXISTS ScienceField;
" + script;
        command.ExecuteNonQuery();
        transaction.Commit();
    }

    public static DataTable GetArticles(string author, string academicTitle, int minRating, int maxRating, string journal)
    {
        // Фильтр после группировки сохраняет в строке всех соавторов.
        return ExecuteDataTable(@"
SELECT a.id AS 'ID',
       a.title AS 'Название статьи',
       a.publication_date AS 'Дата публикации',
       a.rating AS 'Рейтинг',
       j.name AS 'Журнал',
       GROUP_CONCAT(DISTINCT sf.name) AS 'Научные области',
       GROUP_CONCAT(DISTINCT au.last_name || ' ' || au.first_name) AS 'Авторы'
FROM Article a
JOIN Journal j ON j.id = a.journal_id
JOIN ArticleAuthor aa ON aa.article_id = a.id
JOIN Author au ON au.id = aa.author_id
JOIN AcademicTitle at ON at.id = au.academic_title_id
JOIN ArticleScienceField af ON af.article_id = a.id
JOIN ScienceField sf ON sf.id = af.sciencefield_id
WHERE a.rating BETWEEN @minRating AND @maxRating
  AND contains_text(j.name, @journal)
GROUP BY a.id
HAVING MAX((contains_text(au.first_name || ' ' || au.last_name, @author) OR contains_text(au.last_name || ' ' || au.first_name, @author))
           AND contains_text(at.title, @academicTitle)) = 1
ORDER BY a.publication_date DESC, a.rating DESC;",
            new SqliteParameter("@author", author),
            new SqliteParameter("@academicTitle", academicTitle),
            new SqliteParameter("@minRating", minRating),
            new SqliteParameter("@maxRating", maxRating),
            new SqliteParameter("@journal", journal));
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
WHERE (contains_text(au.first_name || ' ' || au.last_name, @author) OR contains_text(au.last_name || ' ' || au.first_name, @author))
  AND date(a.publication_date) BETWEEN date(@dateFrom) AND date(@dateTo)
ORDER BY a.publication_date;",
            new SqliteParameter("@author", author),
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
WHERE (contains_text(target.first_name || ' ' || target.last_name, @author) OR contains_text(target.last_name || ' ' || target.first_name, @author))
  AND date(a.publication_date) BETWEEN date(@dateFrom) AND date(@dateTo)
ORDER BY 1;",
            new SqliteParameter("@author", author),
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
WHERE contains_text(sf.name, @scienceField)
GROUP BY a.id
ORDER BY a.rating DESC, a.publication_date DESC
LIMIT @topN;",
            new SqliteParameter("@scienceField", scienceField),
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
WHERE contains_text(sf.name, @scienceField)
  AND contains_text(j.name, @journal)
  AND date(a.publication_date) BETWEEN date(@dateFrom) AND date(@dateTo)
GROUP BY sf.name, j.name;",
            new SqliteParameter("@scienceField", scienceField),
            new SqliteParameter("@journal", journal),
            new SqliteParameter("@dateFrom", dateFrom.ToString("yyyy-MM-dd")),
            new SqliteParameter("@dateTo", dateTo.ToString("yyyy-MM-dd")));
    }

    public static void AddJournal(string name)
    {
        ExecuteNonQuery("INSERT INTO Journal(name) VALUES (@name);", new SqliteParameter("@name", name));
    }

    public static void AddScienceField(string name)
    {
        ExecuteNonQuery("INSERT INTO ScienceField(name) VALUES (@name);", new SqliteParameter("@name", name));
    }

    public static void AddAcademicTitle(string title)
    {
        ExecuteNonQuery("INSERT INTO AcademicTitle(title) VALUES (@title);", new SqliteParameter("@title", title));
    }

    public static void AddPosition(string title)
    {
        ExecuteNonQuery("INSERT INTO Position(title) VALUES (@title);", new SqliteParameter("@title", title));
    }

    public static void AddAuthor(string firstName, string lastName, int academicTitleId, int positionId)
    {
        ExecuteNonQuery(@"INSERT INTO Author(first_name, last_name, academic_title_id, position_id)
                             VALUES (@firstName, @lastName, @academicTitleId, @positionId);",
            new SqliteParameter("@firstName", firstName),
            new SqliteParameter("@lastName", lastName),
            new SqliteParameter("@academicTitleId", academicTitleId),
            new SqliteParameter("@positionId", positionId));
    }

    public static void AddArticle(string title, DateTime publicationDate, int rating, int journalId, List<int> authorIds, List<int> scienceFieldIds)
    {
        using SqliteConnection connection = new SqliteConnection(ConnectionString());
        connection.Open();
        using SqliteTransaction transaction = connection.BeginTransaction();

        int articleId = Convert.ToInt32(ExecuteScalar(connection, transaction,
            @"INSERT INTO Article(title, publication_date, rating, journal_id)
              VALUES (@title, @publicationDate, @rating, @journalId);
              SELECT last_insert_rowid();",
            new SqliteParameter("@title", title),
            new SqliteParameter("@publicationDate", publicationDate.ToString("yyyy-MM-dd")),
            new SqliteParameter("@rating", rating),
            new SqliteParameter("@journalId", journalId)));

        foreach (int authorId in authorIds)
        {
            ExecuteNonQuery(connection, transaction,
                "INSERT INTO ArticleAuthor(article_id, author_id) VALUES (@articleId, @authorId);",
                new SqliteParameter("@articleId", articleId),
                new SqliteParameter("@authorId", authorId));
        }

        foreach (int scienceFieldId in scienceFieldIds)
        {
            ExecuteNonQuery(connection, transaction,
                "INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (@articleId, @scienceFieldId);",
                new SqliteParameter("@articleId", articleId),
                new SqliteParameter("@scienceFieldId", scienceFieldId));
        }

        transaction.Commit();
    }


    public static DataTable GetLookupTable(string tableName)
    {
        if (tableName == "Journal")
            return ExecuteDataTable("SELECT id, name FROM Journal ORDER BY name;");
        if (tableName == "ScienceField")
            return ExecuteDataTable("SELECT id, name FROM ScienceField ORDER BY name;");
        if (tableName == "AcademicTitle")
            return ExecuteDataTable("SELECT id, title AS name FROM AcademicTitle ORDER BY name;");
        if (tableName == "Position")
            return ExecuteDataTable("SELECT id, title AS name FROM Position ORDER BY name;");
        if (tableName == "Author")
            return ExecuteDataTable("SELECT id, last_name || ' ' || first_name AS name FROM Author ORDER BY name;");
        throw new ArgumentException("Неизвестный справочник.");
    }

    // Сравниваем русские буквы без учёта регистра.
    private static bool ContainsText(string value, string search)
    {
        return value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static DataTable ExecuteDataTable(string sql, params SqliteParameter[] parameters)
    {
        using SqliteConnection connection = new SqliteConnection(ConnectionString());
        connection.Open();
        connection.CreateFunction<string, string, bool>("contains_text", ContainsText);
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (SqliteParameter parameter in parameters)
            command.Parameters.Add(parameter);

        using SqliteDataReader reader = command.ExecuteReader();
        return ReadReaderToDataTable(reader);
    }

    private static DataTable ReadReaderToDataTable(SqliteDataReader reader)
    {
        DataTable table = new DataTable();

        for (int i = 0; i < reader.FieldCount; i++)
        {
            string name = reader.GetName(i);
            if (name == "Рейтинг" || name == "Количество статей" || name == "id" || name == "ID")
                table.Columns.Add(name, typeof(int));
            else
                table.Columns.Add(name);
        }

        while (reader.Read())
        {
            DataRow row = table.NewRow();
            for (int i = 0; i < reader.FieldCount; i++)
                row[i] = reader.GetValue(i);
            table.Rows.Add(row);
        }

        return table;
    }

    private static object? ExecuteScalar(SqliteConnection connection, SqliteTransaction transaction, string sql, params SqliteParameter[] parameters)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        foreach (SqliteParameter parameter in parameters)
            command.Parameters.Add(parameter);
        return command.ExecuteScalar();
    }

    private static void ExecuteNonQuery(string sql, params SqliteParameter[] parameters)
    {
        using SqliteConnection connection = new SqliteConnection(ConnectionString());
        connection.Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (SqliteParameter parameter in parameters)
            command.Parameters.Add(parameter);
        command.ExecuteNonQuery();
    }

    private static void ExecuteNonQuery(SqliteConnection connection, SqliteTransaction transaction, string sql, params SqliteParameter[] parameters)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        foreach (SqliteParameter parameter in parameters)
            command.Parameters.Add(parameter);
        command.ExecuteNonQuery();
    }
}

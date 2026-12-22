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

INSERT INTO Journal(name) VALUES ('Вестник университета');
INSERT INTO Journal(name) VALUES ('Современная наука');
INSERT INTO Journal(name) VALUES ('Физика и технологии');
INSERT INTO Journal(name) VALUES ('Биомедицинские исследования');
INSERT INTO Journal(name) VALUES ('Философский журнал');

INSERT INTO ScienceField(name) VALUES ('Квантовая оптика');
INSERT INTO ScienceField(name) VALUES ('Молекулярная физика');
INSERT INTO ScienceField(name) VALUES ('Генная инженерия');
INSERT INTO ScienceField(name) VALUES ('Философия науки');
INSERT INTO ScienceField(name) VALUES ('Информационные технологии');
INSERT INTO ScienceField(name) VALUES ('Математическое моделирование');

INSERT INTO AcademicTitle(title) VALUES ('Доцент');
INSERT INTO AcademicTitle(title) VALUES ('Профессор');
INSERT INTO AcademicTitle(title) VALUES ('Кандидат наук');
INSERT INTO AcademicTitle(title) VALUES ('Доктор наук');
INSERT INTO AcademicTitle(title) VALUES ('Старший научный сотрудник');

INSERT INTO Position(title) VALUES ('Преподаватель');
INSERT INTO Position(title) VALUES ('Доцент кафедры');
INSERT INTO Position(title) VALUES ('Профессор кафедры');
INSERT INTO Position(title) VALUES ('Научный сотрудник');
INSERT INTO Position(title) VALUES ('Заведующий лабораторией');

INSERT INTO Author(first_name, last_name, academic_title_id, position_id) VALUES ('Иван', 'Петров', 1, 2);
INSERT INTO Author(first_name, last_name, academic_title_id, position_id) VALUES ('Анна', 'Соколова', 2, 3);
INSERT INTO Author(first_name, last_name, academic_title_id, position_id) VALUES ('Дмитрий', 'Кузнецов', 3, 4);
INSERT INTO Author(first_name, last_name, academic_title_id, position_id) VALUES ('Елена', 'Иванова', 4, 5);
INSERT INTO Author(first_name, last_name, academic_title_id, position_id) VALUES ('Сергей', 'Орлов', 5, 4);
INSERT INTO Author(first_name, last_name, academic_title_id, position_id) VALUES ('Мария', 'Волкова', 1, 1);
INSERT INTO Author(first_name, last_name, academic_title_id, position_id) VALUES ('Олег', 'Смирнов', 2, 2);
INSERT INTO Author(first_name, last_name, academic_title_id, position_id) VALUES ('Наталья', 'Федорова', 3, 1);

INSERT INTO Article(title, publication_date, rating, journal_id) VALUES ('Квантовые эффекты в оптических системах', '2022-03-15', 88, 3);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (1, 1);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (1, 2);
INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (1, 1);

INSERT INTO Article(title, publication_date, rating, journal_id) VALUES ('Методы молекулярного анализа сложных структур', '2022-09-21', 76, 2);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (2, 3);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (2, 5);
INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (2, 2);

INSERT INTO Article(title, publication_date, rating, journal_id) VALUES ('Современные подходы к генной инженерии', '2023-01-10', 95, 4);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (3, 4);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (3, 6);
INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (3, 3);

INSERT INTO Article(title, publication_date, rating, journal_id) VALUES ('Философия науки в эпоху цифровизации', '2023-04-18', 67, 5);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (4, 2);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (4, 8);
INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (4, 4);

INSERT INTO Article(title, publication_date, rating, journal_id) VALUES ('Моделирование распределенных информационных систем', '2023-06-09', 91, 1);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (5, 1);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (5, 7);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (5, 8);
INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (5, 5);
INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (5, 6);

INSERT INTO Article(title, publication_date, rating, journal_id) VALUES ('Новые методы численного моделирования', '2024-02-12', 83, 2);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (6, 7);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (6, 3);
INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (6, 6);

INSERT INTO Article(title, publication_date, rating, journal_id) VALUES ('Биофизические аспекты редактирования генома', '2024-05-30', 98, 4);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (7, 4);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (7, 5);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (7, 6);
INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (7, 2);
INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (7, 3);

INSERT INTO Article(title, publication_date, rating, journal_id) VALUES ('Интеллектуальный анализ научных публикаций', '2024-11-08', 89, 1);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (8, 1);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (8, 2);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (8, 7);
INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (8, 5);

INSERT INTO Article(title, publication_date, rating, journal_id) VALUES ('Теоретические основания междисциплинарных исследований', '2025-01-19', 73, 5);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (9, 8);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (9, 2);
INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (9, 4);
INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (9, 6);

INSERT INTO Article(title, publication_date, rating, journal_id) VALUES ('Алгоритмы обработки экспериментальных данных', '2025-03-03', 86, 1);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (10, 3);
INSERT INTO ArticleAuthor(article_id, author_id) VALUES (10, 7);
INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (10, 5);
INSERT INTO ArticleScienceField(article_id, sciencefield_id) VALUES (10, 6);

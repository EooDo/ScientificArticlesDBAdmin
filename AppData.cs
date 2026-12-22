namespace ScientificArticlesDBAdmin;

public static class AppData
{
    public static readonly string ScriptPath = Path.Combine(AppContext.BaseDirectory, "Data", "articles.sql");
    public static readonly string DatabasePath = GetDatabasePath();

    private static string GetDatabasePath()
    {
        return Path.Combine(AppContext.BaseDirectory, "Data", "articles.db");
    }
}

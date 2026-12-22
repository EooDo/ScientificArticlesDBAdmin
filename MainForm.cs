using System.Data;

namespace ScientificArticlesDBAdmin;

public partial class MainForm : Form
{
    private readonly TextBox valueBox = new TextBox();
    private readonly TextBox firstNameBox = new TextBox();
    private readonly TextBox lastNameBox = new TextBox();
    private readonly ComboBox degreeBox = new ComboBox();
    private readonly ComboBox positionBox = new ComboBox();
    private readonly TextBox titleBox = new TextBox();
    private readonly DateTimePicker dateBox = new DateTimePicker();
    private readonly NumericUpDown ratingBox = new NumericUpDown();
    private readonly ComboBox journalBox = new ComboBox();
    private readonly CheckedListBox authorsBox = new CheckedListBox();
    private readonly CheckedListBox fieldsBox = new CheckedListBox();
    private readonly Button saveButton = new Button();
    private readonly TableLayoutPanel panel = new TableLayoutPanel();

    public MainForm()
    {
        InitializeComponent();
        StartPosition = FormStartPosition.CenterScreen;
        queryDateFromPicker.Value = new DateTime(2022, 1, 1);
        queryDateToPicker.Value = DateTime.Today;
        ConfigureGrid(articlesGridView);
        ConfigureGrid(queryGridView);
        panel.Dock = DockStyle.Top;
        panel.AutoSize = true;
        panel.Padding = new Padding(15);
        panel.ColumnCount = 2;
        inputPanel.Controls.Add(panel);
        saveButton.Text = "Сохранить";
        saveButton.AutoSize = true;
        saveButton.Click += Save_Click;

        entityComboBox.Items.Add("Журнал");
        entityComboBox.Items.Add("Научная область");
        entityComboBox.Items.Add("Ученое звание");
        entityComboBox.Items.Add("Должность");
        entityComboBox.Items.Add("Автор");
        entityComboBox.Items.Add("Статья");
        entityComboBox.SelectedIndexChanged += EntityChanged;
        createDbButton.Click += Restore_Click;
        refreshButton.Click += Refresh_Click;
        applyFiltersButton.Click += Refresh_Click;
        resetFiltersButton.Click += Reset_Click;
        articlesByAuthorButton.Click += Query_Click;
        coauthorsButton.Click += Query_Click;
        topArticlesButton.Click += Query_Click;
        countArticlesButton.Click += Query_Click;

        FileInfo file = new FileInfo(AppData.DatabasePath);
        if (!file.Exists || file.Length == 0)
            DatabaseHelper.CreateDatabase();

        entityComboBox.SelectedIndex = 0;
        LoadArticles();
    }

    private void Restore_Click(object? sender, EventArgs e)
    {
        string warning = "Все текущие записи будут заменены примерами. Продолжить?";
        if (MessageBox.Show(warning, "Восстановление базы", MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        try
        {
            DatabaseHelper.CreateDatabase();
            queryGridView.DataSource = null;
            ShowFields();
            Reset_Click(sender, e);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Не удалось восстановить базу");
        }
    }

    private void Refresh_Click(object? sender, EventArgs e)
    {
        LoadArticles();
    }

    private void Reset_Click(object? sender, EventArgs e)
    {
        filterAuthorTextBox.Clear();
        filterAcademicTitleTextBox.Clear();
        filterJournalTextBox.Clear();
        filterMinRatingUpDown.Value = 0;
        filterMaxRatingUpDown.Value = 100;
        LoadArticles();
    }

    private void LoadArticles()
    {
        int min = (int)filterMinRatingUpDown.Value;
        int max = (int)filterMaxRatingUpDown.Value;
        if (min > max)
        {
            MessageBox.Show("Минимальный рейтинг больше максимального.");
            return;
        }

        try
        {
            articlesGridView.DataSource = DatabaseHelper.GetArticles(
                filterAuthorTextBox.Text.Trim(), filterAcademicTitleTextBox.Text.Trim(),
                min, max, filterJournalTextBox.Text.Trim());
            articlesGridView.Columns[0].Visible = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка загрузки статей");
        }
    }

    private void EntityChanged(object? sender, EventArgs e)
    {
        try
        {
            ShowFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка загрузки справочника");
        }
    }

    private void ShowFields()
    {
        for (int i = panel.Controls.Count - 1; i >= 0; i--)
        {
            if (panel.Controls[i] is Label)
                panel.Controls[i].Dispose();
        }
        panel.Controls.Clear();
        panel.RowCount = 0;
        panel.RowStyles.Clear();
        string choice = Convert.ToString(entityComboBox.SelectedItem) ?? "";
        if (choice == "Автор")
        {
            AddField("Имя", firstNameBox);
            AddField("Фамилия", lastNameBox);
            AddField("Ученое звание", degreeBox);
            LoadList(degreeBox, "AcademicTitle");
            AddField("Должность", positionBox);
            LoadList(positionBox, "Position");
        }
        else if (choice == "Статья")
        {
            AddField("Название статьи", titleBox);
            AddField("Дата публикации", dateBox);
            AddField("Рейтинг", ratingBox);
            AddField("Журнал", journalBox);
            LoadList(journalBox, "Journal");
            AddField("Авторы", authorsBox);
            LoadCheckedList(authorsBox, "Author");
            AddField("Научные области", fieldsBox);
            LoadCheckedList(fieldsBox, "ScienceField");
        }
        else
        {
            valueBox.Clear();
            AddField(choice, valueBox);
        }

        int lastRow = panel.RowCount;
        panel.RowCount++;
        panel.Controls.Add(saveButton, 1, lastRow);
    }

    private void AddField(string text, Control field)
    {
        Label label = new Label();
        label.Text = text;
        label.AutoSize = true;
        label.Padding = new Padding(0, 6, 8, 0);
        field.Width = 360;
        int row = panel.RowCount;
        panel.RowCount++;
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.Controls.Add(label, 0, row);
        panel.Controls.Add(field, 1, row);
    }

    private void LoadList(ComboBox box, string table)
    {
        box.DropDownStyle = ComboBoxStyle.DropDownList;
        box.DisplayMember = "name";
        box.ValueMember = "id";
        box.DataSource = DatabaseHelper.GetLookupTable(table);
    }

    private void LoadCheckedList(CheckedListBox box, string table)
    {
        box.Height = 125;
        box.CheckOnClick = true;
        box.DisplayMember = "name";
        box.ValueMember = "id";
        box.DataSource = DatabaseHelper.GetLookupTable(table);
    }

    private List<int> SelectedIds(CheckedListBox box)
    {
        List<int> ids = new List<int>();
        foreach (DataRowView row in box.CheckedItems)
            ids.Add(Convert.ToInt32(row["id"]));

        return ids;
    }

    private void Save_Click(object? sender, EventArgs e)
    {
        try
        {
            string choice = Convert.ToString(entityComboBox.SelectedItem) ?? "";
            if (choice == "Автор")
            {
                if (!SaveAuthor())
                    return;
            }
            else if (choice == "Статья")
            {
                if (!SaveArticle())
                    return;
            }
            else
            {
                string name = valueBox.Text.Trim();
                if (name == "")
                {
                    MessageBox.Show("Не заполнено название.");
                    return;
                }

                if (choice == "Журнал")
                    DatabaseHelper.AddJournal(name);
                else if (choice == "Научная область")
                    DatabaseHelper.AddScienceField(name);
                else if (choice == "Ученое звание")
                    DatabaseHelper.AddAcademicTitle(name);
                else if (choice == "Должность")
                    DatabaseHelper.AddPosition(name);
                valueBox.Clear();
            }

            LoadArticles();
            MessageBox.Show("Запись сохранена.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка сохранения");
        }
    }

    private bool SaveAuthor()
    {
        string firstName = firstNameBox.Text.Trim();
        string lastName = lastNameBox.Text.Trim();
        if (firstName == "" || lastName == "" || degreeBox.Text.Trim() == "" || positionBox.Text.Trim() == "")
        {
            MessageBox.Show("Нужны имя, фамилия, ученое звание и должность.");
            return false;
        }

        int degree = Convert.ToInt32(degreeBox.SelectedValue);
        int position = Convert.ToInt32(positionBox.SelectedValue);
        DatabaseHelper.AddAuthor(firstName, lastName, degree, position);
        firstNameBox.Clear();
        lastNameBox.Clear();
        return true;
    }

    private bool SaveArticle()
    {
        string title = titleBox.Text.Trim();
        List<int> authors = SelectedIds(authorsBox);
        List<int> fields = SelectedIds(fieldsBox);
        if (title == "" || journalBox.SelectedValue == null || authors.Count == 0 || fields.Count == 0)
        {
            MessageBox.Show("Нужны название, журнал, научная область и хотя бы один автор.");
            return false;
        }

        int journal = Convert.ToInt32(journalBox.SelectedValue);
        DatabaseHelper.AddArticle(title, dateBox.Value.Date, (int)ratingBox.Value, journal, authors, fields);
        for (int i = 0; i < fieldsBox.Items.Count; i++)
            fieldsBox.SetItemChecked(i, false);
        titleBox.Clear();
        for (int i = 0; i < authorsBox.Items.Count; i++)
            authorsBox.SetItemChecked(i, false);
        return true;
    }

    private void Query_Click(object? sender, EventArgs e)
    {
        string author = queryAuthorTextBox.Text.Trim();
        string field = queryFieldTextBox.Text.Trim();
        string journal = queryJournalTextBox.Text.Trim();
        DateTime from = queryDateFromPicker.Value.Date;
        DateTime to = queryDateToPicker.Value.Date;

        if (sender != topArticlesButton && from > to)
        {
            MessageBox.Show("Дата начала периода позже даты окончания.");
            return;
        }
        if ((sender == articlesByAuthorButton || sender == coauthorsButton) && author == "")
        {
            MessageBox.Show("Не указан автор.");
            return;
        }

        try
        {
            DataTable result;
            if (sender == articlesByAuthorButton)
                result = DatabaseHelper.QueryArticlesByAuthorPeriod(author, from, to);
            else if (sender == coauthorsButton)
                result = DatabaseHelper.QueryCoauthorsByAuthorPeriod(author, from, to);
            else if (sender == topArticlesButton)
                result = DatabaseHelper.QueryTopArticlesByField(field, (int)topNUpDown.Value);
            else
                result = DatabaseHelper.QueryArticleCountByFieldJournalPeriod(field, journal, from, to);

            queryGridView.DataSource = result;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка запроса");
        }
    }

    private static void ConfigureGrid(DataGridView grid)
    {
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
    }
}

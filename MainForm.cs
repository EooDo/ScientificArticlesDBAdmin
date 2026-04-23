using System.Data;

namespace ScientificArticlesDBAdmin;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        InitializeCustomLogic();
    }

    private void InitializeCustomLogic()
    {
        Text = "Рабочее место администратора БД научных статей";
        StartPosition = FormStartPosition.CenterScreen;

        queryDateFromPicker.Value = new DateTime(DateTime.Now.Year - 2, 1, 1);
        queryDateToPicker.Value = DateTime.Today;

        entityComboBox.Items.AddRange(new object[]
        {
            "Журнал",
            "Научная область",
            "Ученое звание",
            "Должность",
            "Автор",
            "Статья"
        });

        entityComboBox.SelectedIndexChanged += (_, _) => BuildInputForm();
        entityComboBox.SelectedIndex = 0;

        createDbButton.Click += (_, _) => CreateDatabaseAndLoad();
        refreshButton.Click += (_, _) => LoadArticles();
        applyFiltersButton.Click += (_, _) => LoadArticles();
        resetFiltersButton.Click += (_, _) => ResetFilters();

        articlesByAuthorButton.Click += (_, _) => ExecuteQuery(() => DatabaseHelper.QueryArticlesByAuthorPeriod(
            queryAuthorTextBox.Text.Trim(),
            queryDateFromPicker.Value.Date,
            queryDateToPicker.Value.Date));

        coauthorsButton.Click += (_, _) => ExecuteQuery(() => DatabaseHelper.QueryCoauthorsByAuthorPeriod(
            queryAuthorTextBox.Text.Trim(),
            queryDateFromPicker.Value.Date,
            queryDateToPicker.Value.Date));

        topArticlesButton.Click += (_, _) => ExecuteQuery(() => DatabaseHelper.QueryTopArticlesByField(
            queryFieldTextBox.Text.Trim(),
            (int)topNUpDown.Value));

        countArticlesButton.Click += (_, _) => ExecuteQuery(() => DatabaseHelper.QueryArticleCountByFieldJournalPeriod(
            queryFieldTextBox.Text.Trim(),
            queryJournalTextBox.Text.Trim(),
            queryDateFromPicker.Value.Date,
            queryDateToPicker.Value.Date));

        ConfigureGrid(articlesGridView);
        ConfigureGrid(queryGridView);
        LoadArticles();
    }

    private void CreateDatabaseAndLoad()
    {
        try
        {
            DatabaseHelper.CreateDatabaseWithFakeData();
            BuildInputForm();
            LoadArticles();
            MessageBox.Show("База данных создана и тестовые данные успешно загружены.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ResetFilters()
    {
        filterAuthorTextBox.Clear();
        filterAcademicTitleTextBox.Clear();
        filterJournalTextBox.Clear();
        filterMinRatingUpDown.Value = 0;
        filterMaxRatingUpDown.Value = 100;
        LoadArticles();
    }

    private void BuildInputForm()
    {
        inputPanel.Controls.Clear();
        var entity = entityComboBox.SelectedItem?.ToString() ?? string.Empty;

        Control content = entity switch
        {
            "Журнал" => BuildSingleTextEntityForm("Название журнала", DatabaseHelper.AddJournal),
            "Научная область" => BuildSingleTextEntityForm("Название научной области", DatabaseHelper.AddScienceField),
            "Ученое звание" => BuildSingleTextEntityForm("Название ученого звания", DatabaseHelper.AddAcademicTitle),
            "Должность" => BuildSingleTextEntityForm("Название должности", DatabaseHelper.AddPosition),
            "Автор" => BuildAuthorForm(),
            "Статья" => BuildArticleForm(),
            _ => new Label { Text = "Выберите сущность.", Dock = DockStyle.Top, AutoSize = true }
        };

        inputPanel.Controls.Add(content);
    }

    private Control BuildSingleTextEntityForm(string labelText, Action<string> saveAction)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(15),
            ColumnCount = 2
        };

        var valueTextBox = new TextBox { Width = 320 };
        var saveButton = new Button { Text = "Сохранить", AutoSize = true };

        AddRow(panel, labelText, valueTextBox, 0);
        panel.Controls.Add(saveButton, 1, 1);

        saveButton.Click += (_, _) =>
        {
            try
            {
                if (string.IsNullOrWhiteSpace(valueTextBox.Text))
                {
                    MessageBox.Show("Поле не должно быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                saveAction(valueTextBox.Text.Trim());
                valueTextBox.Clear();
                LoadArticles();
                MessageBox.Show("Запись добавлена.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        return panel;
    }

    private Control BuildAuthorForm()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(15),
            ColumnCount = 2
        };

        var firstNameTextBox = new TextBox { Width = 250 };
        var lastNameTextBox = new TextBox { Width = 250 };
        var academicTitleComboBox = CreateLookupComboBox("AcademicTitle", "title");
        var positionComboBox = CreateLookupComboBox("Position", "title");
        var saveButton = new Button { Text = "Сохранить автора", AutoSize = true };

        AddRow(panel, "Имя", firstNameTextBox, 0);
        AddRow(panel, "Фамилия", lastNameTextBox, 1);
        AddRow(panel, "Ученое звание", academicTitleComboBox, 2);
        AddRow(panel, "Должность", positionComboBox, 3);
        panel.Controls.Add(saveButton, 1, 4);

        saveButton.Click += (_, _) =>
        {
            try
            {
                if (string.IsNullOrWhiteSpace(firstNameTextBox.Text) || string.IsNullOrWhiteSpace(lastNameTextBox.Text))
                {
                    MessageBox.Show("Заполните имя и фамилию.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (academicTitleComboBox.SelectedValue is null || positionComboBox.SelectedValue is null)
                {
                    MessageBox.Show("Выберите ученое звание и должность.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DatabaseHelper.AddAuthor(
                    firstNameTextBox.Text.Trim(),
                    lastNameTextBox.Text.Trim(),
                    Convert.ToInt32(academicTitleComboBox.SelectedValue),
                    Convert.ToInt32(positionComboBox.SelectedValue));

                LoadArticles();
                MessageBox.Show("Автор добавлен.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        return panel;
    }

    private Control BuildArticleForm()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(15),
            ColumnCount = 2
        };

        var titleTextBox = new TextBox { Width = 350 };
        var publicationDatePicker = new DateTimePicker { Width = 180 };
        var ratingUpDown = new NumericUpDown { Minimum = 0, Maximum = 100, Width = 120 };
        var journalComboBox = CreateLookupComboBox("Journal", "name");
        var authorsCheckedListBox = CreateLookupCheckedListBox("Author", "last_name || ' ' || first_name");
        var fieldsCheckedListBox = CreateLookupCheckedListBox("ScienceField", "name");
        var saveButton = new Button { Text = "Сохранить статью", AutoSize = true };

        AddRow(panel, "Название статьи", titleTextBox, 0);
        AddRow(panel, "Дата публикации", publicationDatePicker, 1);
        AddRow(panel, "Рейтинг", ratingUpDown, 2);
        AddRow(panel, "Журнал", journalComboBox, 3);
        AddRow(panel, "Авторы", authorsCheckedListBox, 4);
        AddRow(panel, "Научные области", fieldsCheckedListBox, 5);
        panel.Controls.Add(saveButton, 1, 6);

        saveButton.Click += (_, _) =>
        {
            try
            {
                if (string.IsNullOrWhiteSpace(titleTextBox.Text))
                {
                    MessageBox.Show("Введите название статьи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var authorIds = authorsCheckedListBox.CheckedItems.Cast<DataRowView>().Select(x => Convert.ToInt32(x["id"])).ToList();
                var fieldIds = fieldsCheckedListBox.CheckedItems.Cast<DataRowView>().Select(x => Convert.ToInt32(x["id"])).ToList();

                if (journalComboBox.SelectedValue is null || authorIds.Count == 0 || fieldIds.Count == 0)
                {
                    MessageBox.Show("Выберите журнал, хотя бы одного автора и хотя бы одну научную область.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DatabaseHelper.AddArticle(
                    titleTextBox.Text.Trim(),
                    publicationDatePicker.Value.Date,
                    (int)ratingUpDown.Value,
                    Convert.ToInt32(journalComboBox.SelectedValue),
                    authorIds,
                    fieldIds);

                LoadArticles();
                MessageBox.Show("Статья добавлена.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        return panel;
    }

    private ComboBox CreateLookupComboBox(string tableName, string displayColumn)
    {
        var comboBox = new ComboBox
        {
            Width = 280,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        if (File.Exists(AppData.DatabasePath))
        {
            var table = DatabaseHelper.GetLookupTable(tableName, displayColumn);
            comboBox.DataSource = table;
            comboBox.DisplayMember = "name";
            comboBox.ValueMember = "id";
        }

        return comboBox;
    }

    private CheckedListBox CreateLookupCheckedListBox(string tableName, string displayColumn)
    {
        var checkedListBox = new CheckedListBox
        {
            Width = 360,
            Height = 120,
            CheckOnClick = true
        };

        if (File.Exists(AppData.DatabasePath))
        {
            var table = DatabaseHelper.GetLookupTable(tableName, displayColumn);
            checkedListBox.DataSource = table;
            checkedListBox.DisplayMember = "name";
            checkedListBox.ValueMember = "id";
        }

        return checkedListBox;
    }

    private void LoadArticles()
    {
        try
        {
            if (!File.Exists(AppData.DatabasePath))
            {
                articlesGridView.DataSource = null;
                return;
            }

            var table = DatabaseHelper.GetArticles(
                filterAuthorTextBox.Text.Trim(),
                filterAcademicTitleTextBox.Text.Trim(),
                (int)filterMinRatingUpDown.Value,
                (int)filterMaxRatingUpDown.Value,
                filterJournalTextBox.Text.Trim());

            articlesGridView.DataSource = table;
            if (articlesGridView.Columns.Contains("ID"))
                articlesGridView.Columns["ID"].Visible = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExecuteQuery(Func<DataTable> queryAction)
    {
        try
        {
            if (!File.Exists(AppData.DatabasePath))
            {
                MessageBox.Show("Сначала создайте базу данных.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            queryGridView.DataSource = queryAction();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void AddRow(TableLayoutPanel panel, string labelText, Control control, int rowIndex)
    {
        panel.RowCount = rowIndex + 1;
        if (panel.RowStyles.Count <= rowIndex)
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        panel.Controls.Add(new Label
        {
            Text = labelText,
            AutoSize = true,
            Padding = new Padding(0, 8, 8, 0)
        }, 0, rowIndex);

        panel.Controls.Add(control, 1, rowIndex);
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

    private void queryJournalTextBox_TextChanged(object sender, EventArgs e)
    {

    }
}

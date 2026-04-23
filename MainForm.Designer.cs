namespace ScientificArticlesDBAdmin;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tabControl = new TabControl();
        dataTabPage = new TabPage();
        dataTableLayoutPanel = new TableLayoutPanel();
        topButtonsFlowLayoutPanel = new FlowLayoutPanel();
        createDbButton = new Button();
        refreshButton = new Button();
        filterFlowLayoutPanel = new FlowLayoutPanel();
        filterAuthorLabel = new Label();
        filterAuthorTextBox = new TextBox();
        filterAcademicTitleLabel = new Label();
        filterAcademicTitleTextBox = new TextBox();
        filterRatingFromLabel = new Label();
        filterMinRatingUpDown = new NumericUpDown();
        filterRatingToLabel = new Label();
        filterMaxRatingUpDown = new NumericUpDown();
        filterJournalLabel = new Label();
        filterJournalTextBox = new TextBox();
        applyFiltersButton = new Button();
        resetFiltersButton = new Button();
        articlesGridView = new DataGridView();
        inputTabPage = new TabPage();
        inputTableLayoutPanel = new TableLayoutPanel();
        inputTopFlowLayoutPanel = new FlowLayoutPanel();
        entityLabel = new Label();
        entityComboBox = new ComboBox();
        inputPanel = new Panel();
        queriesTabPage = new TabPage();
        queriesTableLayoutPanel = new TableLayoutPanel();
        queryFlowLayoutPanel = new FlowLayoutPanel();
        queryAuthorLabel = new Label();
        queryAuthorTextBox = new TextBox();
        queryDateFromLabel = new Label();
        queryDateFromPicker = new DateTimePicker();
        queryDateToLabel = new Label();
        queryDateToPicker = new DateTimePicker();
        articlesByAuthorButton = new Button();
        coauthorsButton = new Button();
        queryFieldLabel = new Label();
        queryFieldTextBox = new TextBox();
        topNLabel = new Label();
        topNUpDown = new NumericUpDown();
        topArticlesButton = new Button();
        queryJournalLabel = new Label();
        queryJournalTextBox = new TextBox();
        countArticlesButton = new Button();
        queryGridView = new DataGridView();
        tabControl.SuspendLayout();
        dataTabPage.SuspendLayout();
        dataTableLayoutPanel.SuspendLayout();
        topButtonsFlowLayoutPanel.SuspendLayout();
        filterFlowLayoutPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)filterMinRatingUpDown).BeginInit();
        ((System.ComponentModel.ISupportInitialize)filterMaxRatingUpDown).BeginInit();
        ((System.ComponentModel.ISupportInitialize)articlesGridView).BeginInit();
        inputTabPage.SuspendLayout();
        inputTableLayoutPanel.SuspendLayout();
        inputTopFlowLayoutPanel.SuspendLayout();
        queriesTabPage.SuspendLayout();
        queriesTableLayoutPanel.SuspendLayout();
        queryFlowLayoutPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)topNUpDown).BeginInit();
        ((System.ComponentModel.ISupportInitialize)queryGridView).BeginInit();
        SuspendLayout();
        // 
        // tabControl
        // 
        tabControl.Controls.Add(dataTabPage);
        tabControl.Controls.Add(inputTabPage);
        tabControl.Controls.Add(queriesTabPage);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Location = new Point(0, 0);
        tabControl.Margin = new Padding(3, 4, 3, 4);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(1467, 1015);
        tabControl.TabIndex = 0;
        // 
        // dataTabPage
        // 
        dataTabPage.Controls.Add(dataTableLayoutPanel);
        dataTabPage.Location = new Point(4, 29);
        dataTabPage.Margin = new Padding(3, 4, 3, 4);
        dataTabPage.Name = "dataTabPage";
        dataTabPage.Padding = new Padding(3, 4, 3, 4);
        dataTabPage.Size = new Size(1459, 982);
        dataTabPage.TabIndex = 0;
        dataTabPage.Text = "Просмотр и фильтры";
        dataTabPage.UseVisualStyleBackColor = true;
        // 
        // dataTableLayoutPanel
        // 
        dataTableLayoutPanel.ColumnCount = 1;
        dataTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        dataTableLayoutPanel.Controls.Add(topButtonsFlowLayoutPanel, 0, 0);
        dataTableLayoutPanel.Controls.Add(filterFlowLayoutPanel, 0, 1);
        dataTableLayoutPanel.Controls.Add(articlesGridView, 0, 2);
        dataTableLayoutPanel.Dock = DockStyle.Fill;
        dataTableLayoutPanel.Location = new Point(3, 4);
        dataTableLayoutPanel.Margin = new Padding(3, 4, 3, 4);
        dataTableLayoutPanel.Name = "dataTableLayoutPanel";
        dataTableLayoutPanel.RowCount = 3;
        dataTableLayoutPanel.RowStyles.Add(new RowStyle());
        dataTableLayoutPanel.RowStyles.Add(new RowStyle());
        dataTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        dataTableLayoutPanel.Size = new Size(1453, 974);
        dataTableLayoutPanel.TabIndex = 0;
        // 
        // topButtonsFlowLayoutPanel
        // 
        topButtonsFlowLayoutPanel.AutoSize = true;
        topButtonsFlowLayoutPanel.Controls.Add(createDbButton);
        topButtonsFlowLayoutPanel.Controls.Add(refreshButton);
        topButtonsFlowLayoutPanel.Dock = DockStyle.Fill;
        topButtonsFlowLayoutPanel.Location = new Point(3, 4);
        topButtonsFlowLayoutPanel.Margin = new Padding(3, 4, 3, 4);
        topButtonsFlowLayoutPanel.Name = "topButtonsFlowLayoutPanel";
        topButtonsFlowLayoutPanel.Padding = new Padding(9, 11, 9, 11);
        topButtonsFlowLayoutPanel.Size = new Size(1447, 70);
        topButtonsFlowLayoutPanel.TabIndex = 0;
        // 
        // createDbButton
        // 
        createDbButton.AutoSize = true;
        createDbButton.Location = new Point(12, 15);
        createDbButton.Margin = new Padding(3, 4, 3, 4);
        createDbButton.Name = "createDbButton";
        createDbButton.Size = new Size(349, 40);
        createDbButton.TabIndex = 0;
        createDbButton.Text = "Создать БД и загрузить тестовые данные";
        createDbButton.UseVisualStyleBackColor = true;
        // 
        // refreshButton
        // 
        refreshButton.AutoSize = true;
        refreshButton.Location = new Point(367, 15);
        refreshButton.Margin = new Padding(3, 4, 3, 4);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(101, 40);
        refreshButton.TabIndex = 1;
        refreshButton.Text = "Обновить";
        refreshButton.UseVisualStyleBackColor = true;
        // 
        // filterFlowLayoutPanel
        // 
        filterFlowLayoutPanel.AutoSize = true;
        filterFlowLayoutPanel.Controls.Add(filterAuthorLabel);
        filterFlowLayoutPanel.Controls.Add(filterAuthorTextBox);
        filterFlowLayoutPanel.Controls.Add(filterAcademicTitleLabel);
        filterFlowLayoutPanel.Controls.Add(filterAcademicTitleTextBox);
        filterFlowLayoutPanel.Controls.Add(filterRatingFromLabel);
        filterFlowLayoutPanel.Controls.Add(filterMinRatingUpDown);
        filterFlowLayoutPanel.Controls.Add(filterRatingToLabel);
        filterFlowLayoutPanel.Controls.Add(filterMaxRatingUpDown);
        filterFlowLayoutPanel.Controls.Add(filterJournalLabel);
        filterFlowLayoutPanel.Controls.Add(filterJournalTextBox);
        filterFlowLayoutPanel.Controls.Add(applyFiltersButton);
        filterFlowLayoutPanel.Controls.Add(resetFiltersButton);
        filterFlowLayoutPanel.Dock = DockStyle.Fill;
        filterFlowLayoutPanel.Location = new Point(3, 82);
        filterFlowLayoutPanel.Margin = new Padding(3, 4, 3, 4);
        filterFlowLayoutPanel.Name = "filterFlowLayoutPanel";
        filterFlowLayoutPanel.Padding = new Padding(9, 11, 9, 11);
        filterFlowLayoutPanel.Size = new Size(1447, 70);
        filterFlowLayoutPanel.TabIndex = 1;
        // 
        // filterAuthorLabel
        // 
        filterAuthorLabel.AutoSize = true;
        filterAuthorLabel.Location = new Point(12, 24);
        filterAuthorLabel.Margin = new Padding(3, 13, 3, 0);
        filterAuthorLabel.Name = "filterAuthorLabel";
        filterAuthorLabel.Size = new Size(51, 20);
        filterAuthorLabel.TabIndex = 0;
        filterAuthorLabel.Text = "Автор";
        // 
        // filterAuthorTextBox
        // 
        filterAuthorTextBox.Location = new Point(69, 15);
        filterAuthorTextBox.Margin = new Padding(3, 4, 3, 4);
        filterAuthorTextBox.Name = "filterAuthorTextBox";
        filterAuthorTextBox.Size = new Size(182, 27);
        filterAuthorTextBox.TabIndex = 1;
        // 
        // filterAcademicTitleLabel
        // 
        filterAcademicTitleLabel.AutoSize = true;
        filterAcademicTitleLabel.Location = new Point(257, 24);
        filterAcademicTitleLabel.Margin = new Padding(3, 13, 3, 0);
        filterAcademicTitleLabel.Name = "filterAcademicTitleLabel";
        filterAcademicTitleLabel.Size = new Size(113, 20);
        filterAcademicTitleLabel.TabIndex = 2;
        filterAcademicTitleLabel.Text = "Ученое звание";
        // 
        // filterAcademicTitleTextBox
        // 
        filterAcademicTitleTextBox.Location = new Point(376, 15);
        filterAcademicTitleTextBox.Margin = new Padding(3, 4, 3, 4);
        filterAcademicTitleTextBox.Name = "filterAcademicTitleTextBox";
        filterAcademicTitleTextBox.Size = new Size(182, 27);
        filterAcademicTitleTextBox.TabIndex = 3;
        // 
        // filterRatingFromLabel
        // 
        filterRatingFromLabel.AutoSize = true;
        filterRatingFromLabel.Location = new Point(564, 24);
        filterRatingFromLabel.Margin = new Padding(3, 13, 3, 0);
        filterRatingFromLabel.Name = "filterRatingFromLabel";
        filterRatingFromLabel.Size = new Size(83, 20);
        filterRatingFromLabel.TabIndex = 4;
        filterRatingFromLabel.Text = "Рейтинг от";
        // 
        // filterMinRatingUpDown
        // 
        filterMinRatingUpDown.Location = new Point(653, 15);
        filterMinRatingUpDown.Margin = new Padding(3, 4, 3, 4);
        filterMinRatingUpDown.Name = "filterMinRatingUpDown";
        filterMinRatingUpDown.Size = new Size(80, 27);
        filterMinRatingUpDown.TabIndex = 5;
        // 
        // filterRatingToLabel
        // 
        filterRatingToLabel.AutoSize = true;
        filterRatingToLabel.Location = new Point(739, 24);
        filterRatingToLabel.Margin = new Padding(3, 13, 3, 0);
        filterRatingToLabel.Name = "filterRatingToLabel";
        filterRatingToLabel.Size = new Size(26, 20);
        filterRatingToLabel.TabIndex = 6;
        filterRatingToLabel.Text = "до";
        // 
        // filterMaxRatingUpDown
        // 
        filterMaxRatingUpDown.Location = new Point(771, 15);
        filterMaxRatingUpDown.Margin = new Padding(3, 4, 3, 4);
        filterMaxRatingUpDown.Name = "filterMaxRatingUpDown";
        filterMaxRatingUpDown.Size = new Size(80, 27);
        filterMaxRatingUpDown.TabIndex = 7;
        filterMaxRatingUpDown.Value = new decimal(new int[] { 100, 0, 0, 0 });
        // 
        // filterJournalLabel
        // 
        filterJournalLabel.AutoSize = true;
        filterJournalLabel.Location = new Point(857, 24);
        filterJournalLabel.Margin = new Padding(3, 13, 3, 0);
        filterJournalLabel.Name = "filterJournalLabel";
        filterJournalLabel.Size = new Size(63, 20);
        filterJournalLabel.TabIndex = 8;
        filterJournalLabel.Text = "Журнал";
        // 
        // filterJournalTextBox
        // 
        filterJournalTextBox.Location = new Point(926, 15);
        filterJournalTextBox.Margin = new Padding(3, 4, 3, 4);
        filterJournalTextBox.Name = "filterJournalTextBox";
        filterJournalTextBox.Size = new Size(182, 27);
        filterJournalTextBox.TabIndex = 9;
        // 
        // applyFiltersButton
        // 
        applyFiltersButton.AutoSize = true;
        applyFiltersButton.Location = new Point(1114, 15);
        applyFiltersButton.Margin = new Padding(3, 4, 3, 4);
        applyFiltersButton.Name = "applyFiltersButton";
        applyFiltersButton.Size = new Size(187, 40);
        applyFiltersButton.TabIndex = 10;
        applyFiltersButton.Text = "Применить фильтры";
        applyFiltersButton.UseVisualStyleBackColor = true;
        // 
        // resetFiltersButton
        // 
        resetFiltersButton.AutoSize = true;
        resetFiltersButton.Location = new Point(1307, 15);
        resetFiltersButton.Margin = new Padding(3, 4, 3, 4);
        resetFiltersButton.Name = "resetFiltersButton";
        resetFiltersButton.Size = new Size(97, 40);
        resetFiltersButton.TabIndex = 11;
        resetFiltersButton.Text = "Сбросить";
        resetFiltersButton.UseVisualStyleBackColor = true;
        // 
        // articlesGridView
        // 
        articlesGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        articlesGridView.Dock = DockStyle.Fill;
        articlesGridView.Location = new Point(3, 160);
        articlesGridView.Margin = new Padding(3, 4, 3, 4);
        articlesGridView.Name = "articlesGridView";
        articlesGridView.RowHeadersWidth = 51;
        articlesGridView.Size = new Size(1447, 810);
        articlesGridView.TabIndex = 2;
        // 
        // inputTabPage
        // 
        inputTabPage.Controls.Add(inputTableLayoutPanel);
        inputTabPage.Location = new Point(4, 29);
        inputTabPage.Margin = new Padding(3, 4, 3, 4);
        inputTabPage.Name = "inputTabPage";
        inputTabPage.Padding = new Padding(3, 4, 3, 4);
        inputTabPage.Size = new Size(1459, 982);
        inputTabPage.TabIndex = 1;
        inputTabPage.Text = "Ввод данных";
        inputTabPage.UseVisualStyleBackColor = true;
        // 
        // inputTableLayoutPanel
        // 
        inputTableLayoutPanel.ColumnCount = 1;
        inputTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        inputTableLayoutPanel.Controls.Add(inputTopFlowLayoutPanel, 0, 0);
        inputTableLayoutPanel.Controls.Add(inputPanel, 0, 1);
        inputTableLayoutPanel.Dock = DockStyle.Fill;
        inputTableLayoutPanel.Location = new Point(3, 4);
        inputTableLayoutPanel.Margin = new Padding(3, 4, 3, 4);
        inputTableLayoutPanel.Name = "inputTableLayoutPanel";
        inputTableLayoutPanel.RowCount = 2;
        inputTableLayoutPanel.RowStyles.Add(new RowStyle());
        inputTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        inputTableLayoutPanel.Size = new Size(1453, 974);
        inputTableLayoutPanel.TabIndex = 0;
        // 
        // inputTopFlowLayoutPanel
        // 
        inputTopFlowLayoutPanel.AutoSize = true;
        inputTopFlowLayoutPanel.Controls.Add(entityLabel);
        inputTopFlowLayoutPanel.Controls.Add(entityComboBox);
        inputTopFlowLayoutPanel.Dock = DockStyle.Fill;
        inputTopFlowLayoutPanel.Location = new Point(3, 4);
        inputTopFlowLayoutPanel.Margin = new Padding(3, 4, 3, 4);
        inputTopFlowLayoutPanel.Name = "inputTopFlowLayoutPanel";
        inputTopFlowLayoutPanel.Padding = new Padding(9, 11, 9, 11);
        inputTopFlowLayoutPanel.Size = new Size(1447, 58);
        inputTopFlowLayoutPanel.TabIndex = 0;
        // 
        // entityLabel
        // 
        entityLabel.AutoSize = true;
        entityLabel.Location = new Point(12, 23);
        entityLabel.Margin = new Padding(3, 12, 3, 0);
        entityLabel.Name = "entityLabel";
        entityLabel.Size = new Size(266, 20);
        entityLabel.TabIndex = 0;
        entityLabel.Text = "Выберите сущность для добавления:";
        // 
        // entityComboBox
        // 
        entityComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        entityComboBox.FormattingEnabled = true;
        entityComboBox.Location = new Point(284, 15);
        entityComboBox.Margin = new Padding(3, 4, 3, 4);
        entityComboBox.Name = "entityComboBox";
        entityComboBox.Size = new Size(251, 28);
        entityComboBox.TabIndex = 1;
        // 
        // inputPanel
        // 
        inputPanel.AutoScroll = true;
        inputPanel.Dock = DockStyle.Fill;
        inputPanel.Location = new Point(3, 70);
        inputPanel.Margin = new Padding(3, 4, 3, 4);
        inputPanel.Name = "inputPanel";
        inputPanel.Size = new Size(1447, 900);
        inputPanel.TabIndex = 1;
        // 
        // queriesTabPage
        // 
        queriesTabPage.Controls.Add(queriesTableLayoutPanel);
        queriesTabPage.Location = new Point(4, 29);
        queriesTabPage.Margin = new Padding(3, 4, 3, 4);
        queriesTabPage.Name = "queriesTabPage";
        queriesTabPage.Padding = new Padding(3, 4, 3, 4);
        queriesTabPage.Size = new Size(1459, 982);
        queriesTabPage.TabIndex = 2;
        queriesTabPage.Text = "Интерактивные запросы";
        queriesTabPage.UseVisualStyleBackColor = true;
        // 
        // queriesTableLayoutPanel
        // 
        queriesTableLayoutPanel.ColumnCount = 1;
        queriesTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        queriesTableLayoutPanel.Controls.Add(queryFlowLayoutPanel, 0, 0);
        queriesTableLayoutPanel.Controls.Add(queryGridView, 0, 1);
        queriesTableLayoutPanel.Dock = DockStyle.Fill;
        queriesTableLayoutPanel.Location = new Point(3, 4);
        queriesTableLayoutPanel.Margin = new Padding(3, 4, 3, 4);
        queriesTableLayoutPanel.Name = "queriesTableLayoutPanel";
        queriesTableLayoutPanel.RowCount = 2;
        queriesTableLayoutPanel.RowStyles.Add(new RowStyle());
        queriesTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        queriesTableLayoutPanel.Size = new Size(1453, 974);
        queriesTableLayoutPanel.TabIndex = 0;
        // 
        // queryFlowLayoutPanel
        // 
        queryFlowLayoutPanel.AutoSize = true;
        queryFlowLayoutPanel.Controls.Add(queryAuthorLabel);
        queryFlowLayoutPanel.Controls.Add(queryAuthorTextBox);
        queryFlowLayoutPanel.Controls.Add(queryDateFromLabel);
        queryFlowLayoutPanel.Controls.Add(queryDateFromPicker);
        queryFlowLayoutPanel.Controls.Add(queryDateToLabel);
        queryFlowLayoutPanel.Controls.Add(queryDateToPicker);
        queryFlowLayoutPanel.Controls.Add(articlesByAuthorButton);
        queryFlowLayoutPanel.Controls.Add(coauthorsButton);
        queryFlowLayoutPanel.Controls.Add(queryFieldLabel);
        queryFlowLayoutPanel.Controls.Add(queryFieldTextBox);
        queryFlowLayoutPanel.Controls.Add(topNLabel);
        queryFlowLayoutPanel.Controls.Add(topNUpDown);
        queryFlowLayoutPanel.Controls.Add(topArticlesButton);
        queryFlowLayoutPanel.Controls.Add(queryJournalLabel);
        queryFlowLayoutPanel.Controls.Add(queryJournalTextBox);
        queryFlowLayoutPanel.Controls.Add(countArticlesButton);
        queryFlowLayoutPanel.Dock = DockStyle.Fill;
        queryFlowLayoutPanel.Location = new Point(3, 4);
        queryFlowLayoutPanel.Margin = new Padding(3, 4, 3, 4);
        queryFlowLayoutPanel.Name = "queryFlowLayoutPanel";
        queryFlowLayoutPanel.Padding = new Padding(9, 11, 9, 11);
        queryFlowLayoutPanel.Size = new Size(1447, 118);
        queryFlowLayoutPanel.TabIndex = 0;
        // 
        // queryAuthorLabel
        // 
        queryAuthorLabel.AutoSize = true;
        queryAuthorLabel.Location = new Point(12, 24);
        queryAuthorLabel.Margin = new Padding(3, 13, 3, 0);
        queryAuthorLabel.Name = "queryAuthorLabel";
        queryAuthorLabel.Size = new Size(51, 20);
        queryAuthorLabel.TabIndex = 0;
        queryAuthorLabel.Text = "Автор";
        // 
        // queryAuthorTextBox
        // 
        queryAuthorTextBox.Location = new Point(69, 15);
        queryAuthorTextBox.Margin = new Padding(3, 4, 3, 4);
        queryAuthorTextBox.Name = "queryAuthorTextBox";
        queryAuthorTextBox.Size = new Size(205, 27);
        queryAuthorTextBox.TabIndex = 1;
        // 
        // queryDateFromLabel
        // 
        queryDateFromLabel.AutoSize = true;
        queryDateFromLabel.Location = new Point(280, 24);
        queryDateFromLabel.Margin = new Padding(3, 13, 3, 0);
        queryDateFromLabel.Name = "queryDateFromLabel";
        queryDateFromLabel.Size = new Size(74, 20);
        queryDateFromLabel.TabIndex = 2;
        queryDateFromLabel.Text = "Период с";
        // 
        // queryDateFromPicker
        // 
        queryDateFromPicker.Location = new Point(360, 15);
        queryDateFromPicker.Margin = new Padding(3, 4, 3, 4);
        queryDateFromPicker.Name = "queryDateFromPicker";
        queryDateFromPicker.Size = new Size(159, 27);
        queryDateFromPicker.TabIndex = 3;
        // 
        // queryDateToLabel
        // 
        queryDateToLabel.AutoSize = true;
        queryDateToLabel.Location = new Point(525, 24);
        queryDateToLabel.Margin = new Padding(3, 13, 3, 0);
        queryDateToLabel.Name = "queryDateToLabel";
        queryDateToLabel.Size = new Size(27, 20);
        queryDateToLabel.TabIndex = 4;
        queryDateToLabel.Text = "по";
        // 
        // queryDateToPicker
        // 
        queryDateToPicker.Location = new Point(558, 15);
        queryDateToPicker.Margin = new Padding(3, 4, 3, 4);
        queryDateToPicker.Name = "queryDateToPicker";
        queryDateToPicker.Size = new Size(159, 27);
        queryDateToPicker.TabIndex = 5;
        // 
        // articlesByAuthorButton
        // 
        articlesByAuthorButton.AutoSize = true;
        articlesByAuthorButton.Location = new Point(723, 15);
        articlesByAuthorButton.Margin = new Padding(3, 4, 3, 4);
        articlesByAuthorButton.Name = "articlesByAuthorButton";
        articlesByAuthorButton.Size = new Size(151, 40);
        articlesByAuthorButton.TabIndex = 6;
        articlesByAuthorButton.Text = "1. Статьи автора";
        articlesByAuthorButton.UseVisualStyleBackColor = true;
        // 
        // coauthorsButton
        // 
        coauthorsButton.AutoSize = true;
        coauthorsButton.Location = new Point(880, 15);
        coauthorsButton.Margin = new Padding(3, 4, 3, 4);
        coauthorsButton.Name = "coauthorsButton";
        coauthorsButton.Size = new Size(177, 40);
        coauthorsButton.TabIndex = 7;
        coauthorsButton.Text = "2. Соавторы автора";
        coauthorsButton.UseVisualStyleBackColor = true;
        // 
        // queryFieldLabel
        // 
        queryFieldLabel.AutoSize = true;
        queryFieldLabel.Location = new Point(1063, 24);
        queryFieldLabel.Margin = new Padding(3, 13, 3, 0);
        queryFieldLabel.Name = "queryFieldLabel";
        queryFieldLabel.Size = new Size(127, 20);
        queryFieldLabel.TabIndex = 8;
        queryFieldLabel.Text = "Научная область";
        // 
        // queryFieldTextBox
        // 
        queryFieldTextBox.Location = new Point(1196, 15);
        queryFieldTextBox.Margin = new Padding(3, 4, 3, 4);
        queryFieldTextBox.Name = "queryFieldTextBox";
        queryFieldTextBox.Size = new Size(205, 27);
        queryFieldTextBox.TabIndex = 9;
        // 
        // topNLabel
        // 
        topNLabel.AutoSize = true;
        topNLabel.Location = new Point(12, 72);
        topNLabel.Margin = new Padding(3, 13, 3, 0);
        topNLabel.Name = "topNLabel";
        topNLabel.Size = new Size(51, 20);
        topNLabel.TabIndex = 10;
        topNLabel.Text = "Top-N";
        // 
        // topNUpDown
        // 
        topNUpDown.Location = new Point(69, 63);
        topNUpDown.Margin = new Padding(3, 4, 3, 4);
        topNUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        topNUpDown.Name = "topNUpDown";
        topNUpDown.Size = new Size(80, 27);
        topNUpDown.TabIndex = 11;
        topNUpDown.Value = new decimal(new int[] { 5, 0, 0, 0 });
        // 
        // topArticlesButton
        // 
        topArticlesButton.AutoSize = true;
        topArticlesButton.Location = new Point(155, 63);
        topArticlesButton.Margin = new Padding(3, 4, 3, 4);
        topArticlesButton.Name = "topArticlesButton";
        topArticlesButton.Size = new Size(123, 40);
        topArticlesButton.TabIndex = 12;
        topArticlesButton.Text = "3. Топ статей";
        topArticlesButton.UseVisualStyleBackColor = true;
        // 
        // queryJournalLabel
        // 
        queryJournalLabel.AutoSize = true;
        queryJournalLabel.Location = new Point(284, 72);
        queryJournalLabel.Margin = new Padding(3, 13, 3, 0);
        queryJournalLabel.Name = "queryJournalLabel";
        queryJournalLabel.Size = new Size(63, 20);
        queryJournalLabel.TabIndex = 13;
        queryJournalLabel.Text = "Журнал";
        // 
        // queryJournalTextBox
        // 
        queryJournalTextBox.Location = new Point(353, 63);
        queryJournalTextBox.Margin = new Padding(3, 4, 3, 4);
        queryJournalTextBox.Name = "queryJournalTextBox";
        queryJournalTextBox.Size = new Size(205, 27);
        queryJournalTextBox.TabIndex = 14;
        queryJournalTextBox.TextChanged += queryJournalTextBox_TextChanged;
        // 
        // countArticlesButton
        // 
        countArticlesButton.AutoSize = true;
        countArticlesButton.Location = new Point(564, 63);
        countArticlesButton.Margin = new Padding(3, 4, 3, 4);
        countArticlesButton.Name = "countArticlesButton";
        countArticlesButton.Size = new Size(150, 40);
        countArticlesButton.TabIndex = 15;
        countArticlesButton.Text = "4. Кол-во статей";
        countArticlesButton.UseVisualStyleBackColor = true;
        // 
        // queryGridView
        // 
        queryGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        queryGridView.Dock = DockStyle.Fill;
        queryGridView.Location = new Point(3, 130);
        queryGridView.Margin = new Padding(3, 4, 3, 4);
        queryGridView.Name = "queryGridView";
        queryGridView.RowHeadersWidth = 51;
        queryGridView.Size = new Size(1447, 840);
        queryGridView.TabIndex = 1;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1467, 1015);
        Controls.Add(tabControl);
        Margin = new Padding(3, 4, 3, 4);
        Name = "MainForm";
        Text = "MainForm";
        tabControl.ResumeLayout(false);
        dataTabPage.ResumeLayout(false);
        dataTableLayoutPanel.ResumeLayout(false);
        dataTableLayoutPanel.PerformLayout();
        topButtonsFlowLayoutPanel.ResumeLayout(false);
        topButtonsFlowLayoutPanel.PerformLayout();
        filterFlowLayoutPanel.ResumeLayout(false);
        filterFlowLayoutPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)filterMinRatingUpDown).EndInit();
        ((System.ComponentModel.ISupportInitialize)filterMaxRatingUpDown).EndInit();
        ((System.ComponentModel.ISupportInitialize)articlesGridView).EndInit();
        inputTabPage.ResumeLayout(false);
        inputTableLayoutPanel.ResumeLayout(false);
        inputTableLayoutPanel.PerformLayout();
        inputTopFlowLayoutPanel.ResumeLayout(false);
        inputTopFlowLayoutPanel.PerformLayout();
        queriesTabPage.ResumeLayout(false);
        queriesTableLayoutPanel.ResumeLayout(false);
        queriesTableLayoutPanel.PerformLayout();
        queryFlowLayoutPanel.ResumeLayout(false);
        queryFlowLayoutPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)topNUpDown).EndInit();
        ((System.ComponentModel.ISupportInitialize)queryGridView).EndInit();
        ResumeLayout(false);
    }

    private TabControl tabControl;
    private TabPage dataTabPage;
    private TableLayoutPanel dataTableLayoutPanel;
    private FlowLayoutPanel topButtonsFlowLayoutPanel;
    private Button createDbButton;
    private Button refreshButton;
    private FlowLayoutPanel filterFlowLayoutPanel;
    private Label filterAuthorLabel;
    private TextBox filterAuthorTextBox;
    private Label filterAcademicTitleLabel;
    private TextBox filterAcademicTitleTextBox;
    private Label filterRatingFromLabel;
    private NumericUpDown filterMinRatingUpDown;
    private Label filterRatingToLabel;
    private NumericUpDown filterMaxRatingUpDown;
    private Label filterJournalLabel;
    private TextBox filterJournalTextBox;
    private Button applyFiltersButton;
    private Button resetFiltersButton;
    private DataGridView articlesGridView;
    private TabPage inputTabPage;
    private TableLayoutPanel inputTableLayoutPanel;
    private FlowLayoutPanel inputTopFlowLayoutPanel;
    private Label entityLabel;
    private ComboBox entityComboBox;
    private Panel inputPanel;
    private TabPage queriesTabPage;
    private TableLayoutPanel queriesTableLayoutPanel;
    private FlowLayoutPanel queryFlowLayoutPanel;
    private Label queryAuthorLabel;
    private TextBox queryAuthorTextBox;
    private Label queryDateFromLabel;
    private DateTimePicker queryDateFromPicker;
    private Label queryDateToLabel;
    private DateTimePicker queryDateToPicker;
    private Button articlesByAuthorButton;
    private Button coauthorsButton;
    private Label queryFieldLabel;
    private TextBox queryFieldTextBox;
    private Label topNLabel;
    private NumericUpDown topNUpDown;
    private Button topArticlesButton;
    private Label queryJournalLabel;
    private TextBox queryJournalTextBox;
    private Button countArticlesButton;
    private DataGridView queryGridView;
}

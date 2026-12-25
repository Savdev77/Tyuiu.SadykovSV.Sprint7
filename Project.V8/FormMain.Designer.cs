namespace Tyuiu.SadykovSV.Sprint7.Project.V8;

partial class FormMain_SSV
{
    private System.ComponentModel.IContainer? components_SSV;
    private MenuStrip menuStripMain_SSV = null!;
    private ToolStrip toolStripMain_SSV = null!;
    private StatusStrip statusStripMain_SSV = null!;
    private ToolStripStatusLabel toolStripStatusLabelData_SSV = null!;
    private Panel panelMain_SSV = null!;
    private FlowLayoutPanel panelFilter_SSV = null!;
    private SplitContainer splitContainerMain_SSV = null!;
    private TableLayoutPanel panelAnalytics_SSV = null!;
    private GroupBox groupBoxStatistics_SSV = null!, groupBoxChart_SSV = null!;
    private ComboBox comboBoxSection_SSV = null!, comboBoxFilterField_SSV = null!, comboBoxMetric_SSV = null!;
    private TextBox textBoxSearch_SSV = null!, textBoxFilter_SSV = null!;
    private Button buttonReset_SSV = null!;
    private Label labelStatistics_SSV = null!;
    private DataGridView dataGridViewData_SSV = null!;
    private PictureBox pictureBoxChart_SSV = null!;
    private ToolTip toolTipMain_SSV = null!;
    private FolderBrowserDialog folderBrowserDialogData_SSV = null!;

    protected override void Dispose(bool disposing)
    { if (disposing) { components_SSV?.Dispose(); folderBrowserDialogData_SSV?.Dispose(); } base.Dispose(disposing); }

    private void InitializeComponent()
    {
        components_SSV = new System.ComponentModel.Container();
        SuspendLayout();
        Name = "FormMain_SSV";
        Text = "Спринт 7 | Project | Вариант 8 | Садыков С. В. — Автотранспортное предприятие";
        Font = new Font("Segoe UI", 10F);
        AutoScaleMode = AutoScaleMode.Dpi;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1250, 750);
        MinimumSize = new Size(920, 650);
        BackColor = Color.FromArgb(239, 243, 248);
        FormClosing += FormMain_SSV_FormClosing;
        toolTipMain_SSV = new ToolTip(components_SSV) { ShowAlways = true };
        folderBrowserDialogData_SSV = new FolderBrowserDialog { Description = "Выберите папку с CSV-файлами", UseDescriptionForTitle = true, ShowNewFolderButton = true };

        menuStripMain_SSV = new MenuStrip { Name = "menuStripMain_SSV", Dock = DockStyle.Top };
        var menuFile_SSV = new ToolStripMenuItem("Файл") { Name = "menuFile_SSV" };
        var menuEdit_SSV = new ToolStripMenuItem("Правка") { Name = "menuEdit_SSV" };
        var menuHelp_SSV = new ToolStripMenuItem("Справка") { Name = "menuHelp_SSV" };
        ToolStripMenuItem Menu(string name, string text, EventHandler handler, Keys shortcut = Keys.None)
        {
            var item = new ToolStripMenuItem(text) { Name = name, ShortcutKeys = shortcut };
            item.Click += handler; return item;
        }
        menuFile_SSV.DropDownItems.AddRange(new ToolStripItem[] {
            Menu("menuOpen_SSV", "Открыть папку...", buttonOpen_SSV_Click, Keys.Control | Keys.O),
            Menu("menuSave_SSV", "Сохранить", buttonSave_SSV_Click, Keys.Control | Keys.S),
            Menu("menuSaveAs_SSV", "Сохранить в папку...", buttonSaveAs_SSV_Click),
            Menu("menuReload_SSV", "Перечитать CSV", buttonReload_SSV_Click),
            new ToolStripSeparator { Name = "separatorFile_SSV" }, Menu("menuExit_SSV", "Выход", buttonExit_SSV_Click) });
        menuEdit_SSV.DropDownItems.AddRange(new ToolStripItem[] { Menu("menuAdd_SSV", "Добавить запись", buttonAdd_SSV_Click, Keys.Control | Keys.N), Menu("menuDelete_SSV", "Удалить запись", buttonDelete_SSV_Click), Menu("menuReset_SSV", "Сбросить фильтры", buttonReset_SSV_Click) });
        menuHelp_SSV.DropDownItems.AddRange(new ToolStripItem[] { Menu("menuGuide_SSV", "Руководство пользователя", buttonGuide_SSV_Click, Keys.F1), Menu("menuAbout_SSV", "О программе", buttonHelp_SSV_Click) });
        menuStripMain_SSV.Items.AddRange(new ToolStripItem[] { menuFile_SSV, menuEdit_SSV, menuHelp_SSV });
        MainMenuStrip = menuStripMain_SSV;

        toolStripMain_SSV = new ToolStrip { Name = "toolStripMain_SSV", Dock = DockStyle.Top, GripStyle = ToolStripGripStyle.Hidden, ShowItemToolTips = true, Cursor = Cursors.Hand, Padding = new Padding(6,3,6,3) };
        ToolStripButton Tool(string name, string text, string hint, EventHandler handler)
        {
            var button = new ToolStripButton(text) { Name = name, DisplayStyle = ToolStripItemDisplayStyle.Text, ToolTipText = hint, AutoToolTip = false, Margin = new Padding(3) };
            button.Click += handler; return button;
        }
        toolStripMain_SSV.Items.AddRange(new ToolStripItem[] {
            Tool("buttonOpen_SSV", "Открыть", "Выбрать папку с CSV", buttonOpen_SSV_Click),
            Tool("buttonSave_SSV", "Сохранить", "Проверить и сохранить все разделы", buttonSave_SSV_Click),
            new ToolStripSeparator { Name = "separatorTools_SSV" },
            Tool("buttonAdd_SSV", "+ Добавить", "Создать пустую запись", buttonAdd_SSV_Click),
            Tool("buttonDelete_SSV", "Удалить", "Удалить выбранные строки", buttonDelete_SSV_Click),
            Tool("buttonGuide_SSV", "Руководство", "Краткое руководство пользователя", buttonGuide_SSV_Click),
            Tool("buttonHelp_SSV", "О программе", "Сведения о разработчике", buttonHelp_SSV_Click) });

        statusStripMain_SSV = new StatusStrip { Name = "statusStripMain_SSV", Dock = DockStyle.Bottom, ShowItemToolTips = true };
        toolStripStatusLabelData_SSV = new ToolStripStatusLabel { Name = "toolStripStatusLabelData_SSV", Spring = true, TextAlign = ContentAlignment.MiddleLeft };
        statusStripMain_SSV.Items.Add(toolStripStatusLabelData_SSV);
        panelMain_SSV = new Panel { Name = "panelMain_SSV", Dock = DockStyle.Fill, Padding = new Padding(12) };
        panelFilter_SSV = new FlowLayoutPanel { Name = "panelFilter_SSV", Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Padding = new Padding(0,0,0,8) };
        Label LabelFor(string name, string text) => new Label { Name = name, Text = text, AutoSize = true, Margin = new Padding(7,9,3,3) };
        comboBoxSection_SSV = new ComboBox { Name = "comboBoxSection_SSV", DropDownStyle = ComboBoxStyle.DropDownList, Width = 155, Margin = new Padding(3,5,3,3) };
        textBoxSearch_SSV = new TextBox { Name = "textBoxSearch_SSV", Width = 165, PlaceholderText = "Любое поле", Margin = new Padding(3,5,3,3) };
        comboBoxFilterField_SSV = new ComboBox { Name = "comboBoxFilterField_SSV", DropDownStyle = ComboBoxStyle.DropDownList, Width = 175, Margin = new Padding(3,5,3,3) };
        textBoxFilter_SSV = new TextBox { Name = "textBoxFilter_SSV", Width = 140, PlaceholderText = "Значение", Margin = new Padding(3,5,3,3) };
        buttonReset_SSV = new Button { Name = "buttonReset_SSV", Text = "Сбросить", AutoSize = true, Cursor = Cursors.Hand, Margin = new Padding(7,3,3,3) };
        panelFilter_SSV.Controls.AddRange(new Control[] { LabelFor("labelSection_SSV", "Раздел:"), comboBoxSection_SSV, LabelFor("labelSearch_SSV", "Поиск:"), textBoxSearch_SSV, LabelFor("labelFilter_SSV", "Фильтр:"), comboBoxFilterField_SSV, textBoxFilter_SSV, buttonReset_SSV });
        comboBoxSection_SSV.SelectedIndexChanged += comboBoxSection_SSV_SelectedIndexChanged;
        textBoxSearch_SSV.TextChanged += filter_SSV_Changed; textBoxFilter_SSV.TextChanged += filter_SSV_Changed;
        comboBoxFilterField_SSV.SelectedIndexChanged += filter_SSV_Changed;
        buttonReset_SSV.Click += buttonReset_SSV_Click;
        toolTipMain_SSV.SetToolTip(comboBoxSection_SSV, "Выберите автомобили, водителей или рейсы");
        toolTipMain_SSV.SetToolTip(textBoxSearch_SSV, "Поиск части текста по всем полям");
        toolTipMain_SSV.SetToolTip(comboBoxFilterField_SSV, "Поле дополнительного фильтра");
        toolTipMain_SSV.SetToolTip(textBoxFilter_SSV, "Показывать записи, содержащие это значение в выбранном поле");
        toolTipMain_SSV.SetToolTip(buttonReset_SSV, "Очистить поиск и фильтр");

        splitContainerMain_SSV = new SplitContainer { Name = "splitContainerMain_SSV", Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, Size = new Size(1200,600), SplitterWidth = 7, SplitterDistance = 350, Panel1MinSize = 150, Panel2MinSize = 160 };
        splitContainerMain_SSV.Panel1.Name = "panelTable_SSV"; splitContainerMain_SSV.Panel2.Name = "panelBottom_SSV";
        dataGridViewData_SSV = new DataGridView { Name = "dataGridViewData_SSV", Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoGenerateColumns = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = true, EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2, EnableHeadersVisualStyles = false, ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize };
        dataGridViewData_SSV.RowTemplate.Height = 30;
        dataGridViewData_SSV.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(35,64,93);
        dataGridViewData_SSV.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dataGridViewData_SSV.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        dataGridViewData_SSV.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240,246,252);
        dataGridViewData_SSV.CellValueChanged += dataGridViewData_SSV_CellValueChanged;
        dataGridViewData_SSV.Sorted += dataGridViewData_SSV_Sorted;
        dataGridViewData_SSV.DataError += dataGridViewData_SSV_DataError;
        dataGridViewData_SSV.EditingControlShowing += dataGridViewData_SSV_EditingControlShowing;
        toolTipMain_SSV.SetToolTip(dataGridViewData_SSV, "Двойной щелчок — редактирование; заголовок столбца — сортировка");
        splitContainerMain_SSV.Panel1.Controls.Add(dataGridViewData_SSV);

        panelAnalytics_SSV = new TableLayoutPanel { Name = "panelAnalytics_SSV", Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0) };
        panelAnalytics_SSV.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 315));
        panelAnalytics_SSV.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        panelAnalytics_SSV.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        groupBoxStatistics_SSV = new GroupBox { Name = "groupBoxStatistics_SSV", Text = "Статистика по видимым записям", Dock = DockStyle.Fill, Padding = new Padding(10) };
        var panelStatistics_SSV = new Panel { Name = "panelStatistics_SSV", Dock = DockStyle.Fill, AutoScroll = true };
        comboBoxMetric_SSV = new ComboBox { Name = "comboBoxMetric_SSV", Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
        comboBoxMetric_SSV.SelectedIndexChanged += comboBoxMetric_SSV_SelectedIndexChanged;
        labelStatistics_SSV = new Label { Name = "labelStatistics_SSV", Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0,8,0,0), Text = "Нет данных" };
        panelStatistics_SSV.Controls.Add(labelStatistics_SSV); panelStatistics_SSV.Controls.Add(comboBoxMetric_SSV);
        groupBoxStatistics_SSV.Controls.Add(panelStatistics_SSV);
        groupBoxChart_SSV = new GroupBox { Name = "groupBoxChart_SSV", Text = "Гистограмма", Dock = DockStyle.Fill, Padding = new Padding(8) };
        pictureBoxChart_SSV = new PictureBox { Name = "pictureBoxChart_SSV", Dock = DockStyle.Fill, BackColor = Color.White };
        pictureBoxChart_SSV.Paint += pictureBoxChart_SSV_Paint;
        pictureBoxChart_SSV.Resize += (_, _) => pictureBoxChart_SSV.Invalidate();
        groupBoxChart_SSV.Controls.Add(pictureBoxChart_SSV);
        toolTipMain_SSV.SetToolTip(comboBoxMetric_SSV, "Числовой показатель для статистики и гистограммы");
        panelAnalytics_SSV.Controls.Add(groupBoxStatistics_SSV,0,0); panelAnalytics_SSV.Controls.Add(groupBoxChart_SSV,1,0);
        splitContainerMain_SSV.Panel2.Controls.Add(panelAnalytics_SSV);
        panelMain_SSV.Controls.Add(splitContainerMain_SSV); panelMain_SSV.Controls.Add(panelFilter_SSV);
        Controls.Add(panelMain_SSV); Controls.Add(statusStripMain_SSV); Controls.Add(toolStripMain_SSV); Controls.Add(menuStripMain_SSV);
        ResumeLayout(true);
    }
}

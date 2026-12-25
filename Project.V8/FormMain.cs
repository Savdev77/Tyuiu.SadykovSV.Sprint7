using System.Data;
using System.Globalization;
using System.Drawing.Drawing2D;
using Tyuiu.SadykovSV.Sprint7.Project.V8.Lib;

namespace Tyuiu.SadykovSV.Sprint7.Project.V8;

public partial class FormMain_SSV : Form
{
    private readonly DataService service = new();
    private Dictionary<Section, DataTable> tables = new();
    private string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Tyuiu.SadykovSV.Sprint7", "Data");
    private Section current = Section.Vehicles;
    private bool dirty, updating;
    private decimal[] chartValues = Array.Empty<decimal>();
    private string[] chartLabels = Array.Empty<string>();
    private string chartMetric = "";
    private TextBox? numericEditor;

    public FormMain_SSV()
    {
        InitializeComponent();
        comboBoxSection_SSV.Items.AddRange(new object[] { "Автомобили", "Водители", "Рейсы" });
        try { InstallTables(service.Load(folder)); }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось прочитать данные. Исходные файлы не изменены. Выберите другую папку перед сохранением.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            folder = Path.Combine(folder, "Recovery_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            InstallTables(Enum.GetValues<Section>().ToDictionary(s => s, s => service.CreateTable(s)));
        }
    }

    private void InstallTables(Dictionary<Section, DataTable> loaded)
    {
        updating = true;
        try
        {
            dataGridViewData_SSV.DataSource = null;
            foreach (var table in tables.Values) { table.RowChanged -= Table_RowChanged; table.RowDeleted -= Table_RowChanged; table.Dispose(); }
            tables = loaded;
            foreach (var table in tables.Values) { table.RowChanged += Table_RowChanged; table.RowDeleted += Table_RowChanged; }
            comboBoxSection_SSV.SelectedIndex = 0;
            current = Section.Vehicles;
            dirty = false;
        }
        finally { updating = false; }
        BindSection();
    }

    private DataView View => tables[current].DefaultView;
    private void Table_RowChanged(object? sender, DataRowChangeEventArgs e)
    {
        if (!updating) { dirty = true; UpdateStatus(); }
    }

    private void BindSection()
    {
        updating = true;
        try
        {
            textBoxSearch_SSV.Clear(); textBoxFilter_SSV.Clear();
            View.RowFilter = "";
            dataGridViewData_SSV.DataSource = View;
            comboBoxFilterField_SSV.Items.Clear(); comboBoxMetric_SSV.Items.Clear();
            var fields = DataService.Fields(current);
            foreach (var field in fields)
            {
                comboBoxFilterField_SSV.Items.Add(field.Name);
                if (field.Type == typeof(decimal) || field.Type == typeof(int)) comboBoxMetric_SSV.Items.Add(field.Name);
            }
            comboBoxFilterField_SSV.SelectedIndex = 0;
            comboBoxMetric_SSV.SelectedIndex = 0;
            for (int i = 0; i < dataGridViewData_SSV.Columns.Count; i++)
            {
                var col = dataGridViewData_SSV.Columns[i];
                col.Name = "columnData" + i + "_SSV";
                col.SortMode = DataGridViewColumnSortMode.Automatic;
                col.MinimumWidth = 105;
                col.DefaultCellStyle.NullValue = "";
                if (fields[i].Type == typeof(DateTime)) col.DefaultCellStyle.Format = "dd.MM.yyyy";
                if (fields[i].Type == typeof(decimal)) col.DefaultCellStyle.Format = "0.##";
            }
        }
        finally { updating = false; }
        RefreshStatistics();
    }

    private void Guard(Action action)
    {
        try { action(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private void CommitEdit()
    {
        if (!dataGridViewData_SSV.EndEdit()) throw new ArgumentException("Исправьте значение в текущей ячейке.");
        if (dataGridViewData_SSV.DataSource is not null) BindingContext[dataGridViewData_SSV.DataSource]?.EndCurrentEdit();
    }

    private void comboBoxSection_SSV_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (updating || comboBoxSection_SSV.SelectedIndex < 0) return;
        try { CommitEdit(); current = (Section)comboBoxSection_SSV.SelectedIndex; BindSection(); }
        catch (Exception ex)
        {
            updating = true; comboBoxSection_SSV.SelectedIndex = (int)current; updating = false;
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void buttonAdd_SSV_Click(object? sender, EventArgs e) => Guard(() =>
    {
        CommitEdit(); ClearFilter();
        var row = tables[current].NewRow();
        tables[current].Rows.Add(row);
        foreach (DataGridViewRow gridRow in dataGridViewData_SSV.Rows)
            if (gridRow.DataBoundItem is DataRowView drv && ReferenceEquals(drv.Row, row))
            { dataGridViewData_SSV.CurrentCell = gridRow.Cells[0]; dataGridViewData_SSV.BeginEdit(true); break; }
        RefreshStatistics();
    });

    private void buttonDelete_SSV_Click(object? sender, EventArgs e) => Guard(() =>
    {
        CommitEdit();
        var selected = dataGridViewData_SSV.SelectedRows.Cast<DataGridViewRow>()
            .Select(r => r.DataBoundItem).OfType<DataRowView>().Select(r => r.Row).Distinct().ToArray();
        if (selected.Length == 0 && dataGridViewData_SSV.CurrentRow?.DataBoundItem is DataRowView item) selected = new[] { item.Row };
        if (selected.Length == 0) return;
        if (MessageBox.Show($"Удалить записей: {selected.Length}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        foreach (var row in selected) row.Delete();
        RefreshStatistics();
    });

    private void ClearFilter()
    {
        updating = true;
        try { textBoxSearch_SSV.Clear(); textBoxFilter_SSV.Clear(); View.RowFilter = ""; }
        finally { updating = false; }
    }

    private void buttonReset_SSV_Click(object? sender, EventArgs e) => Guard(() => { CommitEdit(); ClearFilter(); RefreshStatistics(); });
    private void filter_SSV_Changed(object? sender, EventArgs e)
    {
        if (updating) return;
        Guard(() => { CommitEdit(); service.ApplyFilter(View, textBoxSearch_SSV.Text, comboBoxFilterField_SSV.SelectedItem as string, textBoxFilter_SSV.Text); RefreshStatistics(); });
    }

    private void comboBoxMetric_SSV_SelectedIndexChanged(object? sender, EventArgs e) { if (!updating) RefreshStatistics(); }
    private void dataGridViewData_SSV_CellValueChanged(object? sender, DataGridViewCellEventArgs e) { if (!updating && e.RowIndex >= 0) RefreshStatistics(); }
    private void dataGridViewData_SSV_Sorted(object? sender, EventArgs e) { if (!updating) RefreshStatistics(); }
    private void dataGridViewData_SSV_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        e.ThrowException = false; e.Cancel = true;
        MessageBox.Show("Некорректный формат. Даты вводите как ДД.ММ.ГГГГ, числа — с системным десятичным разделителем.", "Проверка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    private void dataGridViewData_SSV_EditingControlShowing(object? sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (numericEditor is not null) numericEditor.KeyPress -= Numeric_KeyPress;
        numericEditor = null;
        if (e.Control is TextBox editor && dataGridViewData_SSV.CurrentCell is DataGridViewCell cell &&
            (cell.ValueType == typeof(decimal) || cell.ValueType == typeof(int)))
        { numericEditor = editor; editor.KeyPress += Numeric_KeyPress; }
    }
    private void Numeric_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar)) return;
        string separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        if (dataGridViewData_SSV.CurrentCell?.ValueType == typeof(decimal) && sender is TextBox box &&
            e.KeyChar.ToString() == separator && !box.Text.Remove(box.SelectionStart, box.SelectionLength).Contains(separator)) return;
        e.Handled = true;
    }

    private bool SaveData()
    {
        try
        {
            CommitEdit(); service.Save(folder, tables); dirty = false; UpdateStatus();
            MessageBox.Show("Данные сохранены в CSV.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Сохранение не выполнено", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
    }
    private void buttonSave_SSV_Click(object? sender, EventArgs e) => SaveData();
    private bool ConfirmDiscard()
    {
        try { CommitEdit(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
        if (!dirty) return true;
        return MessageBox.Show("Сохранить изменения?", "Несохранённые данные", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question) switch
        { DialogResult.Yes => SaveData(), DialogResult.No => true, _ => false };
    }
    private void buttonOpen_SSV_Click(object? sender, EventArgs e) => Guard(() =>
    {
        if (!ConfirmDiscard()) return;
        if (Directory.Exists(folder)) folderBrowserDialogData_SSV.SelectedPath = folder;
        if (folderBrowserDialogData_SSV.ShowDialog(this) != DialogResult.OK) return;
        var loaded = service.Load(folderBrowserDialogData_SSV.SelectedPath);
        folder = folderBrowserDialogData_SSV.SelectedPath;
        InstallTables(loaded);
    });
    private void buttonSaveAs_SSV_Click(object? sender, EventArgs e) => Guard(() =>
    {
        if (Directory.Exists(folder)) folderBrowserDialogData_SSV.SelectedPath = folder;
        if (folderBrowserDialogData_SSV.ShowDialog(this) != DialogResult.OK) return;
        string old = folder; folder = folderBrowserDialogData_SSV.SelectedPath;
        if (!SaveData()) folder = old;
        UpdateStatus();
    });
    private void buttonReload_SSV_Click(object? sender, EventArgs e) => Guard(() => { if (ConfirmDiscard()) InstallTables(service.Load(folder)); });
    private void buttonExit_SSV_Click(object? sender, EventArgs e) => Close();
    private void FormMain_SSV_FormClosing(object? sender, FormClosingEventArgs e) { if (!ConfirmDiscard()) e.Cancel = true; }
    private void buttonHelp_SSV_Click(object? sender, EventArgs e) { using var form = new FormAbout_SSV(false); form.ShowDialog(this); }
    private void buttonGuide_SSV_Click(object? sender, EventArgs e) { using var form = new FormAbout_SSV(true); form.ShowDialog(this); }

    private void UpdateStatus()
    {
        toolStripStatusLabelData_SSV.Text = $"Записей: {View.Count} / {tables[current].Rows.Cast<DataRow>().Count(r => r.RowState != DataRowState.Deleted)} | {(dirty ? "Есть изменения" : "Без изменений")} | {folder}";
        toolStripStatusLabelData_SSV.ToolTipText = folder;
    }
    private void RefreshStatistics()
    {
        if (comboBoxMetric_SSV.SelectedItem is not string column || tables.Count == 0) return;
        try
        {
            var rows = View.Cast<DataRowView>().Where(row => row[column] != DBNull.Value).ToArray();
            var values = service.NumericValues(View, column);
            var stat = service.Calculate(values);
            labelStatistics_SSV.Text = $"Записей: {View.Count}    Значений: {stat.Count}\nСумма: {stat.Sum:N2}\nСреднее: {(stat.Count == 0 ? "—" : stat.Average.ToString("N2"))}\nМинимум: {stat.Min?.ToString("N2") ?? "—"}\nМаксимум: {stat.Max?.ToString("N2") ?? "—"}";
            chartValues = values.Take(20).ToArray(); chartLabels = rows.Take(20).Select(row => Convert.ToString(row[0]) ?? "").ToArray();
            chartMetric = column + (values.Length > 20 ? " (первые 20 записей)" : "");
            pictureBoxChart_SSV.Invalidate(); UpdateStatus();
        }
        catch (OverflowException) { labelStatistics_SSV.Text = "Слишком большие числа для вычисления статистики."; chartValues = Array.Empty<decimal>(); pictureBoxChart_SSV.Invalidate(); }
    }
    private void pictureBoxChart_SSV_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.White); int w = pictureBoxChart_SSV.ClientSize.Width, h = pictureBoxChart_SSV.ClientSize.Height;
        if (w < 160 || h < 100) return;
        using var ink = new SolidBrush(Color.FromArgb(35, 50, 70));
        using var bar = new SolidBrush(Color.FromArgb(43, 111, 172));
        using var axis = new Pen(Color.LightSlateGray);
        using var titleFont = new Font("Segoe UI", 10, FontStyle.Bold);
        using var smallFont = new Font("Segoe UI", 8);
        g.DrawString(chartMetric, titleFont, ink, 12, 8);
        if (chartValues.Length == 0) { g.DrawString("Нет данных для построения графика", Font, ink, 12, 40); return; }
        float left = 64, right = w - 15, top = 36, bottom = h - 40;
        if (bottom <= top || right <= left) return;
        double max = Math.Max(1d, chartValues.Max(v => (double)v));
        for (int i = 0; i <= 4; i++)
        {
            float y = bottom - (bottom-top)*i/4;
            g.DrawLine(axis,left,y,right,y);
            g.DrawString((max*i/4).ToString("0.##"), smallFont, ink, 2, y-8);
        }
        float slot = (right-left)/chartValues.Length;
        using var format = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
        for (int i=0; i<chartValues.Length; i++)
        {
            float height = (float)(Math.Max(0,(double)chartValues[i])/max)*(bottom-top);
            float x = left+slot*i+slot*0.15f;
            g.FillRectangle(bar,x,bottom-height,Math.Max(1,slot*0.7f),height);
            g.DrawString(chartLabels[i], smallFont, ink, new RectangleF(left+slot*i,bottom+4,slot,29),format);
        }
    }
}

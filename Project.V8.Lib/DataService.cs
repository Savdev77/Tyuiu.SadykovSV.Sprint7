using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;

namespace Tyuiu.SadykovSV.Sprint7.Project.V8.Lib;

public enum Section { Vehicles, Drivers, Trips }
public sealed record Field(string Name, Type Type);
public sealed record Statistics(int Count, decimal Sum, decimal Average, decimal? Min, decimal? Max);

public sealed class DataService
{
    private static readonly CultureInfo CsvCulture = CultureInfo.InvariantCulture;
    private static Field Text(string name) => new(name, typeof(string));
    private static Field Number(string name) => new(name, typeof(decimal));
    private static Field Date(string name) => new(name, typeof(DateTime));
    private static Field Integer(string name) => new(name, typeof(int));

    public static Field[] Fields(Section section) => section switch
    {
        Section.Vehicles => new[] { Text("Госномер"), Text("Марка"), Text("Состояние"), Text("Местонахождение"), Number("Средняя скорость, км/ч"), Number("Грузоподъёмность, т"), Number("Расход, л/100 км") },
        Section.Drivers => new[] { Text("Табельный номер"), Text("Фамилия"), Text("Имя"), Text("Отчество"), Date("Дата рождения"), Integer("Стаж, лет"), Number("Оклад, руб.") },
        Section.Trips => new[] { Text("Номер рейса"), Text("Госномер"), Text("Табельный номер"), Date("Дата выезда"), Date("Дата прибытия"), Text("Пункт назначения"), Number("Расстояние, км"), Number("Расход горючего, л"), Number("Масса груза, т") },
        _ => throw new ArgumentOutOfRangeException(nameof(section))
    };

    public DataTable CreateTable(Section section)
    {
        var table = new DataTable(section.ToString()) { Locale = CultureInfo.CurrentCulture, CaseSensitive = false };
        foreach (var field in Fields(section)) table.Columns.Add(field.Name, field.Type);
        return table;
    }

    public static string FileName(Section section) => section + ".csv";

    public Dictionary<Section, DataTable> Load(string folder)
    {
        var result = new Dictionary<Section, DataTable>();
        foreach (var section in Enum.GetValues<Section>())
        {
            string path = Path.Combine(folder, FileName(section));
            result.Add(section, File.Exists(path) ? ReadCsv(path, section) : CreateTable(section));
        }
        ValidateAll(result);
        return result;
    }

    public DataTable ReadCsv(string path, Section section)
    {
        var table = CreateTable(section);
        using var parser = new TextFieldParser(path, Encoding.UTF8, true)
        {
            TextFieldType = FieldType.Delimited, HasFieldsEnclosedInQuotes = true, TrimWhiteSpace = false
        };
        parser.SetDelimiters(";");
        var header = parser.ReadFields();
        var fields = Fields(section);
        if (header is null || !header.SequenceEqual(fields.Select(f => f.Name)))
            throw new InvalidDataException($"Неверный заголовок файла {Path.GetFileName(path)}.");
        int rowNumber = 1;
        while (!parser.EndOfData)
        {
            rowNumber++;
            var cells = parser.ReadFields();
            if (cells is null || cells.Length != fields.Length)
                throw new InvalidDataException($"{Path.GetFileName(path)}: неверное число полей, запись {rowNumber}.");
            var values = new object[fields.Length];
            for (int i = 0; i < fields.Length; i++)
            {
                string cell = cells[i];
                try
                {
                    values[i] = fields[i].Type == typeof(string) ? (object)cell :
                        fields[i].Type == typeof(decimal) ? (object)decimal.Parse(cell, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CsvCulture) :
                        fields[i].Type == typeof(int) ? (object)int.Parse(cell, CsvCulture) :
                        (object)DateTime.ParseExact(cell, "yyyy-MM-dd", CsvCulture);
                }
                catch (Exception ex) when (ex is FormatException or OverflowException)
                { throw new InvalidDataException($"{Path.GetFileName(path)}, запись {rowNumber}, поле {fields[i].Name}: неверный формат.", ex); }
            }
            table.Rows.Add(values);
        }
        Validate(section, table);
        return table;
    }

    private static string Escape(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
    private static string Serialize(object value) => value switch
    {
        DateTime date => date.ToString("yyyy-MM-dd", CsvCulture),
        IFormattable number => number.ToString(null, CsvCulture),
        _ => value.ToString() ?? ""
    };

    public void WriteCsv(string path, Section section, DataTable table)
    {
        Validate(section, table);
        using var writer = new StreamWriter(path, false, new UTF8Encoding(true));
        writer.WriteLine(string.Join(";", Fields(section).Select(f => Escape(f.Name))));
        foreach (DataRow row in table.Rows)
            if (row.RowState != DataRowState.Deleted)
                writer.WriteLine(string.Join(";", row.ItemArray.Select(v => Escape(Serialize(v!)))));
    }

    public void Save(string folder, IReadOnlyDictionary<Section, DataTable> tables)
    {
        ValidateAll(tables);
        Directory.CreateDirectory(folder);
        var staged = new List<(string Temp, string Target)>();
        try
        {
            foreach (var section in Enum.GetValues<Section>())
            {
                string target = Path.Combine(folder, FileName(section));
                string temp = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
                staged.Add((temp, target));
                WriteCsv(temp, section, tables[section]);
            }
            foreach (var file in staged) File.Move(file.Temp, file.Target, true);
        }
        finally
        {
            foreach (var file in staged) if (File.Exists(file.Temp)) File.Delete(file.Temp);
        }
    }

    private static IEnumerable<DataRow> Active(DataTable table) => table.Rows.Cast<DataRow>().Where(r => r.RowState != DataRowState.Deleted);
    private static string Key(DataRow row, int index) => ((string)row[index]).Trim();

    public void Validate(Section section, DataTable table)
    {
        var fields = Fields(section);
        if (table.Columns.Count != fields.Length || fields.Where((f,i) => table.Columns[i].ColumnName != f.Name || table.Columns[i].DataType != f.Type).Any())
            throw new ArgumentException("Структура таблицы не соответствует разделу.");
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int number = 0;
        foreach (var row in Active(table))
        {
            number++;
            string prefix = $"{section}, строка {number}: ";
            for (int i = 0; i < fields.Length; i++)
            {
                if (row.IsNull(i) || (row[i] is string s && string.IsNullOrWhiteSpace(s)))
                    throw new ArgumentException(prefix + $"заполните поле «{fields[i].Name}».");
                if ((row[i] is decimal d && d < 0) || (row[i] is int n && n < 0))
                    throw new ArgumentException(prefix + $"поле «{fields[i].Name}» не может быть отрицательным.");
            }
            if (!keys.Add(Key(row,0))) throw new ArgumentException(prefix + "повторяющийся идентификатор.");
            if (section == Section.Drivers && (DateTime)row[4] > DateTime.Today)
                throw new ArgumentException(prefix + "дата рождения не может быть в будущем.");
            if (section == Section.Trips && (DateTime)row[4] < (DateTime)row[3])
                throw new ArgumentException(prefix + "прибытие раньше выезда.");
        }
    }

    public void ValidateAll(IReadOnlyDictionary<Section, DataTable> tables)
    {
        foreach (var section in Enum.GetValues<Section>()) Validate(section, tables[section]);
        var vehicles = Active(tables[Section.Vehicles]).ToDictionary(r => Key(r,0), StringComparer.OrdinalIgnoreCase);
        var drivers = Active(tables[Section.Drivers]).Select(r => Key(r,0)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var trip in Active(tables[Section.Trips]))
        {
            if (!vehicles.TryGetValue(Key(trip,1), out var vehicle)) throw new ArgumentException($"Рейс {Key(trip,0)}: автомобиль не найден.");
            if (!drivers.Contains(Key(trip,2))) throw new ArgumentException($"Рейс {Key(trip,0)}: водитель не найден.");
            if ((decimal)trip[8] > (decimal)vehicle[5]) throw new ArgumentException($"Рейс {Key(trip,0)}: масса груза превышает грузоподъёмность.");
        }
    }

    // Экранирование синтаксиса выражений DataView.RowFilter.
    private static string LikeLiteral(string value)
    {
        var b = new StringBuilder();
        foreach (char c in value) b.Append(c switch { '\'' => "''", '[' => "[[]", ']' => "[]]", '%' => "[%]", '*' => "[*]", _ => c.ToString() });
        return b.ToString();
    }

    public void ApplyFilter(DataView view, string search, string? column, string filter)
    {
        var names = view.Table!.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
        string Like(string name, string text) => $"Convert([{name}], 'System.String') LIKE '%{LikeLiteral(text)}%'";
        var clauses = new List<string>();
        if (!string.IsNullOrWhiteSpace(search)) clauses.Add("(" + string.Join(" OR ", names.Select(n => Like(n, search.Trim()))) + ")");
        if (!string.IsNullOrWhiteSpace(filter) && column is not null)
        {
            if (!names.Contains(column)) throw new ArgumentException("Неизвестное поле фильтра.");
            clauses.Add(Like(column, filter.Trim()));
        }
        view.RowFilter = string.Join(" AND ", clauses);
    }

    public Statistics Calculate(IEnumerable<decimal> values)
    {
        var a = values.ToArray();
        return a.Length == 0 ? new Statistics(0,0,0,null,null) : new Statistics(a.Length, a.Sum(), a.Average(), a.Min(), a.Max());
    }

    public decimal[] NumericValues(DataView view, string column) => view.Cast<DataRowView>()
        .Where(row => row[column] != DBNull.Value).Select(row => Convert.ToDecimal(row[column], CsvCulture)).ToArray();
}

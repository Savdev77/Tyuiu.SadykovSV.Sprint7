using System.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SadykovSV.Sprint7.Project.V8.Lib;

namespace Tyuiu.SadykovSV.Sprint7.Project.V8.Test;

[TestClass]
public sealed class DataServiceTest
{
    private readonly DataService service = new();
    private DataTable Vehicles()
    {
        var t = service.CreateTable(Section.Vehicles);
        t.Rows.Add("А123АА72", "КАМАЗ", "Исправен", "Тюмень", 60m, 15m, 30m);
        t.Rows.Add("В456ВВ72", "ГАЗель", "Исправен", "Тобольск", 75m, 1.5m, 12m);
        t.Rows.Add("С789СС72", "МАЗ", "Ремонт", "Тюмень", 65m, 20m, 32m);
        t.Rows.Add("Е321ЕЕ72", "Volvo", "Исправен", "Тюмень", 80m, 25m, 28m);
        t.Rows.Add("К654КК72", "Урал", "Исправен", "Ишим", 55m, 10m, 35m);
        return t;
    }
    private Dictionary<Section, DataTable> All()
    {
        var drivers = service.CreateTable(Section.Drivers);
        drivers.Rows.Add("001", "Иванов", "Иван", "Иванович", new DateTime(1988, 5, 12), 15, 65000m);
        var trips = service.CreateTable(Section.Trips);
        trips.Rows.Add("R001", "А123АА72", "001", new DateTime(2026, 11, 25), new DateTime(2026, 11, 26), "Тобольск", 250m, 75m, 12m);
        return new() { [Section.Vehicles] = Vehicles(), [Section.Drivers] = drivers, [Section.Trips] = trips };
    }

    [TestMethod]
    public void Calculate_ValidNumbers_ReturnsAllStatistics()
    {
        var result = service.Calculate(new decimal[] { 15m, 1.5m, 20m, 25m, 10m });
        Assert.AreEqual(5, result.Count);
        Assert.AreEqual(71.5m, result.Sum);
        Assert.AreEqual(14.3m, result.Average);
        Assert.AreEqual(1.5m, result.Min!.Value);
        Assert.AreEqual(25m, result.Max!.Value);
    }

    [TestMethod]
    public void Calculate_Empty_ReturnsZeroAndNull()
    {
        var result = service.Calculate(Array.Empty<decimal>());
        Assert.AreEqual(0, result.Count); Assert.AreEqual(0m, result.Sum);
        Assert.AreEqual(0m, result.Average); Assert.IsNull(result.Min); Assert.IsNull(result.Max);
    }

    [TestMethod]
    public void Calculate_SingleZero_IsValid()
    {
        var result = service.Calculate(new[] { 0m });
        Assert.AreEqual(1, result.Count); Assert.AreEqual(0m, result.Average);
        Assert.AreEqual(0m, result.Min!.Value); Assert.AreEqual(0m, result.Max!.Value);
    }

    [TestMethod]
    public void ApplyFilter_SearchAndColumn_CombinesConditions()
    {
        var view = Vehicles().DefaultView;
        service.ApplyFilter(view, "тюмень", "Состояние", "Исправен");
        Assert.AreEqual(2, view.Count);
        Assert.AreEqual(40m, service.Calculate(service.NumericValues(view, "Грузоподъёмность, т")).Sum);
        service.ApplyFilter(view, "", null, ""); Assert.AreEqual(5, view.Count);
    }

    [TestMethod]
    public void ApplyFilter_WildcardsAndQuote_AreLiteral()
    {
        var table = Vehicles(); table.Rows[0][1] = "A%*['B]";
        service.ApplyFilter(table.DefaultView, "%*['", null, "");
        Assert.AreEqual(1, table.DefaultView.Count);
    }

    [TestMethod]
    public void DataView_SortNumbers_IsNumeric()
    {
        var view = Vehicles().DefaultView; view.Sort = "[Грузоподъёмность, т] ASC";
        Assert.AreEqual(1.5m, (decimal)view[0][5]); Assert.AreEqual(25m, (decimal)view[4][5]);
    }

    [TestMethod]
    public void Validate_DuplicateId_Throws()
    {
        var table = Vehicles(); table.Rows[1][0] = " а123аа72 ";
        Assert.ThrowsException<ArgumentException>(() => service.Validate(Section.Vehicles, table));
    }

    [TestMethod]
    public void Validate_NegativeOrEmpty_Throws()
    {
        var table = Vehicles(); table.Rows[0][4] = -1m;
        Assert.ThrowsException<ArgumentException>(() => service.Validate(Section.Vehicles, table));
        table.Rows[0][4] = 60m; table.Rows[0][1] = " ";
        Assert.ThrowsException<ArgumentException>(() => service.Validate(Section.Vehicles, table));
    }

    [TestMethod]
    public void Validate_TripArrivalBeforeDeparture_Throws()
    {
        var tables = All(); tables[Section.Trips].Rows[0][4] = new DateTime(2026,11,24);
        Assert.ThrowsException<ArgumentException>(() => service.ValidateAll(tables));
    }

    [TestMethod]
    public void ValidateAll_MissingVehicleOrDriver_Throws()
    {
        var tables = All(); tables[Section.Trips].Rows[0][1] = "UNKNOWN";
        Assert.ThrowsException<ArgumentException>(() => service.ValidateAll(tables));
        tables[Section.Trips].Rows[0][1] = "А123АА72"; tables[Section.Trips].Rows[0][2] = "UNKNOWN";
        Assert.ThrowsException<ArgumentException>(() => service.ValidateAll(tables));
    }

    [TestMethod]
    public void ValidateAll_Overload_Throws()
    {
        var tables = All(); tables[Section.Trips].Rows[0][8] = 16m;
        Assert.ThrowsException<ArgumentException>(() => service.ValidateAll(tables));
    }

    [TestMethod]
    public void SaveLoad_Csv_PreservesTypesQuotesAndSeparators()
    {
        var folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try
        {
            var tables = All(); tables[Section.Vehicles].Rows[0][1] = "КАМАЗ; \"Мастер\"";
            service.Save(folder, tables);
            var loaded = service.Load(folder);
            Assert.AreEqual(5, loaded[Section.Vehicles].Rows.Count);
            Assert.AreEqual("КАМАЗ; \"Мастер\"", (string)loaded[Section.Vehicles].Rows[0][1]);
            Assert.AreEqual(1.5m, (decimal)loaded[Section.Vehicles].Rows[1][5]);
            Assert.AreEqual("001", (string)loaded[Section.Drivers].Rows[0][0]);
            Assert.AreEqual(15, (int)loaded[Section.Drivers].Rows[0][5]);
            Assert.AreEqual(new DateTime(2026,11,25), (DateTime)loaded[Section.Trips].Rows[0][3]);
            Assert.AreEqual(12m, (decimal)loaded[Section.Trips].Rows[0][8]);
        }
        finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
    }

    [TestMethod]
    public void ReadCsv_WrongHeader_Throws()
    {
        string file = Path.GetTempFileName();
        try { File.WriteAllText(file, "Wrong;Header\n"); Assert.ThrowsException<InvalidDataException>(() => service.ReadCsv(file, Section.Vehicles)); }
        finally { File.Delete(file); }
    }

    [TestMethod]
    public void ValidateAll_DeletedReferencedVehicle_Throws()
    {
        var tables = All(); tables[Section.Vehicles].Rows[0].Delete();
        Assert.ThrowsException<ArgumentException>(() => service.ValidateAll(tables));
    }
}

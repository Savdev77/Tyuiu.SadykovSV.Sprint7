namespace Tyuiu.SadykovSV.Sprint7.Project.V8;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        var culture = System.Globalization.CultureInfo.GetCultureInfo("ru-RU");
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = culture;
        System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = culture;
        System.Globalization.CultureInfo.CurrentCulture = culture;
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain_SSV());
    }
}

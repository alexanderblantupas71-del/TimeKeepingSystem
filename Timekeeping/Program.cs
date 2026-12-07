using Timekeeping.BLL;
using Timekeeping.DAL;
using Timekeeping.Models;
using Timekeeping.UI;
namespace Timekeeping;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Connect the layers: files -> rules -> screens
        string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");
        var service = new TimekeepingService(
            new JsonStore<Employee>(Path.Combine(dataFolder, "employees.json")),
            new JsonStore<TimeEntry>(Path.Combine(dataFolder, "timeentries.json")),
            new JsonStore<Setting>(Path.Combine(dataFolder, "settings.json")));

        Application.Run(new MainForm(service));
    }
}

using System.Security.Cryptography;
using System.Text;
using Timekeeping.DAL;
using Timekeeping.Models;
namespace Timekeeping.BLL;

// Simple rows for showing in the grids
public record EntryRow(string Employee, string ClockIn, string ClockOut, double Hours);
public record ReportRow(string Employee, double Hours, decimal Pay);
public record StatusRow(string Employee, string Status, string Time);

// All the rules live here. The screens only call these methods.
// When a rule is broken, we throw an Exception with a message the screen can show.
public class TimekeepingService
{
    private readonly JsonStore<Employee> _employees;
    private readonly JsonStore<TimeEntry> _entries;
    private readonly JsonStore<Setting> _settings;

    public TimekeepingService(JsonStore<Employee> employees, JsonStore<TimeEntry> entries, JsonStore<Setting> settings)
    {
        _employees = employees;
        _entries = entries;
        _settings = settings;
    }

    // ---------- Employees ----------
    public List<Employee> GetEmployees() => _employees.Load().OrderBy(e => e.Name).ToList();

    public List<Employee> GetActiveEmployees() => GetEmployees().Where(e => e.Active).ToList();

    public void SaveEmployee(Employee emp)
    {
        emp.Name = emp.Name.Trim();
        if (emp.Name == "") throw new Exception("Name is required.");

        var list = _employees.Load();
        if (list.Any(e => e.Id != emp.Id && e.Name.ToLower() == emp.Name.ToLower()))
            throw new Exception("That employee already exists.");

        if (emp.Id == 0)                                   // new employee
        {
            emp.Id = list.Count == 0 ? 1 : list.Max(e => e.Id) + 1;
            list.Add(emp);
        }
        else                                               // existing employee
        {
            list[list.FindIndex(e => e.Id == emp.Id)] = emp;
        }
        _employees.Save(list);
    }

    // ---------- Clock in / out ----------
    public void ClockIn(int employeeId)
    {
        var list = _entries.Load();
        if (list.Any(t => t.EmployeeId == employeeId && t.ClockOut == null))
            throw new Exception("Already clocked in.");

        int newId = list.Count == 0 ? 1 : list.Max(t => t.Id) + 1;
        list.Add(new TimeEntry { Id = newId, EmployeeId = employeeId, ClockIn = DateTime.Now });
        _entries.Save(list);
    }

    public void ClockOut(int employeeId)
    {
        var list = _entries.Load();
        var open = list.FirstOrDefault(t => t.EmployeeId == employeeId && t.ClockOut == null);
        if (open == null) throw new Exception("Not clocked in.");

        open.ClockOut = DateTime.Now;
        _entries.Save(list);
    }

    // ---------- Showing data ----------
    public List<EntryRow> GetDay(DateTime day)
    {
        var names = _employees.Load().ToDictionary(e => e.Id, e => e.Name);
        return _entries.Load()
            .Where(t => t.ClockIn.Date == day.Date)
            .OrderByDescending(t => t.ClockIn)
            .Select(t => new EntryRow(
                names.GetValueOrDefault(t.EmployeeId, "(deleted)"),
                t.ClockIn.ToString("hh:mm tt"),
                t.ClockOut?.ToString("hh:mm tt") ?? "working...",
                t.Hours))
            .ToList();
    }

    // Total hours and pay for each employee between two dates
    public List<ReportRow> GetReport(DateTime from, DateTime to)
    {
        if (to.Date < from.Date) throw new Exception("'To' must be after 'From'.");

        var emps = _employees.Load().ToDictionary(e => e.Id);
        return _entries.Load()
            .Where(t => t.ClockOut != null && t.ClockIn.Date >= from.Date && t.ClockIn.Date <= to.Date)
            .GroupBy(t => t.EmployeeId)
            .Select(g =>
            {
                emps.TryGetValue(g.Key, out var emp);
                double hours = Math.Round(g.Sum(t => t.Hours), 2);
                decimal pay = Math.Round((decimal)hours * (emp?.HourlyRate ?? 0), 2);
                return new ReportRow(emp?.Name ?? "(deleted)", hours, pay);
            })
            .OrderBy(r => r.Employee)
            .ToList();
    }

    // ---------- Boss mode ----------
    private const string PasswordKey = "BossPassword";
    private const string DefaultPassword = "boss123";    // used until the boss changes it

    // We never save the real password, only a scrambled version (hash) of it.
    private static string Hash(string password) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));

    public bool CheckBossPassword(string password)
    {
        var saved = _settings.Load().FirstOrDefault(s => s.Key == PasswordKey);
        return Hash(password) == (saved?.Value ?? Hash(DefaultPassword));
    }

    public void ChangeBossPassword(string newPassword)
    {
        if (newPassword.Length < 4) throw new Exception("Password must be at least 4 characters.");

        var list = _settings.Load();
        var saved = list.FirstOrDefault(s => s.Key == PasswordKey);
        if (saved == null) list.Add(new Setting { Key = PasswordKey, Value = Hash(newPassword) });
        else saved.Value = Hash(newPassword);
        _settings.Save(list);
    }

    // For each active employee: are they IN, OUT (finished today), or not in yet?
    public List<StatusRow> GetWhoIsIn()
    {
        var entries = _entries.Load();
        return GetActiveEmployees().Select(emp =>
        {
            var open = entries.FirstOrDefault(t => t.EmployeeId == emp.Id && t.ClockOut == null);
            if (open != null)
            {
                string when = open.ClockIn.Date == DateTime.Today
                    ? open.ClockIn.ToString("hh:mm tt")
                    : open.ClockIn.ToString("MMM d, hh:mm tt");   // forgot to clock out earlier
                return new StatusRow(emp.Name, "IN", "since " + when);
            }

            var last = entries.Where(t => t.EmployeeId == emp.Id && t.ClockIn.Date == DateTime.Today)
                              .OrderByDescending(t => t.ClockIn).FirstOrDefault();
            if (last != null)
                return new StatusRow(emp.Name, "OUT", "left " + last.ClockOut!.Value.ToString("hh:mm tt"));

            return new StatusRow(emp.Name, "Not in yet", "");
        }).ToList();
    }
}

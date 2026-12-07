using System.Text.Json.Serialization;
namespace Timekeeping.Models;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Department { get; set; } = "";
    public decimal HourlyRate { get; set; }
    public bool Active { get; set; } = true;
}

public class TimeEntry
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime ClockIn { get; set; }
    public DateTime? ClockOut { get; set; }

    [JsonIgnore]   // calculated, so it is not saved in the JSON file
    public double Hours => ClockOut == null ? 0 : Math.Round((ClockOut.Value - ClockIn).TotalHours, 2);
}

// One saved setting, e.g. Key = "BossPassword". Saved in settings.json
public class Setting
{
    public string Key { get; set; } = "";
    public string Value { get; set; } = "";
}

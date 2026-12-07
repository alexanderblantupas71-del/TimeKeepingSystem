using Timekeeping.BLL;
using Timekeeping.Models;
namespace Timekeeping.UI;

// Employee screen: pick your name, then click Clock In or Clock Out.
// The boss clicks "Boss Login..." to get more.
public partial class MainForm : Form
{
    private readonly TimekeepingService _service;

    public MainForm(TimekeepingService service)
    {
        InitializeComponent();          // builds the screen from MainForm.Designer.cs
        _service = service;
        ShowClock();
        LoadEmployees();
        ShowToday();
    }

    private void btnIn_Click(object? sender, EventArgs e) => Do(id => _service.ClockIn(id), "clocked in");
    private void btnOut_Click(object? sender, EventArgs e) => Do(id => _service.ClockOut(id), "clocked out");
    private void tick_Tick(object? sender, EventArgs e) => ShowClock();

    private void btnBoss_Click(object? sender, EventArgs e)
    {
        using var login = new LoginForm("Enter boss password:", hideText: true);
        if (login.ShowDialog(this) != DialogResult.OK) return;

        if (!_service.CheckBossPassword(login.Password))
        {
            MessageBox.Show(this, "Wrong password.", "Boss Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var boss = new BossForm(_service);   // the password was right, open boss mode
        boss.ShowDialog(this);
        LoadEmployees();
        ShowToday();
    }

    private void ShowClock() => lblClock.Text = DateTime.Now.ToString("hh:mm:ss tt");
    private void LoadEmployees() => cboEmp.DataSource = _service.GetActiveEmployees();
    private void ShowToday() => grid.DataSource = _service.GetDay(DateTime.Today);

    // Runs a clock action for the selected employee and shows the result
    private void Do(Action<int> action, string what)
    {
        if (cboEmp.SelectedItem is not Employee emp)
        {
            lblStatus.Text = "No employee selected. Ask the boss to add you.";
            return;
        }
        try
        {
            action(emp.Id);
            lblStatus.Text = $"{emp.Name} {what} at {DateTime.Now:hh:mm tt}.";
        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
        }
        ShowToday();
    }
}

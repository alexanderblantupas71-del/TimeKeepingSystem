using Timekeeping.BLL;
namespace Timekeeping.UI;

// Boss mode: see who is IN right now, manage employees, run reports, change the password.
public partial class BossForm : Form
{
    private readonly TimekeepingService _service;

    public BossForm(TimekeepingService service)
    {
        InitializeComponent();
        _service = service;
        ShowStatus();
    }

    private void ShowStatus() => grid.DataSource = _service.GetWhoIsIn();

    private void timer_Tick(object? sender, EventArgs e) => ShowStatus();      // refreshes every 10 seconds
    private void btnRefresh_Click(object? sender, EventArgs e) => ShowStatus();

    private void btnEmp_Click(object? sender, EventArgs e)
    {
        using var form = new EmployeeForm(_service);
        form.ShowDialog(this);
        ShowStatus();
    }

    private void btnRpt_Click(object? sender, EventArgs e)
    {
        using var form = new ReportForm(_service);
        form.ShowDialog(this);
    }

    private void btnPass_Click(object? sender, EventArgs e)
    {
        using var form = new LoginForm("Type a new password (4+ characters):", hideText: false);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            _service.ChangeBossPassword(form.Password);
            MessageBox.Show(this, "Password changed.", "Boss Mode");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Boss Mode", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // Colors the Status column: IN = green, OUT = gray, Not in yet = red
    private void grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "colStatus") return;
        e.CellStyle.ForeColor = e.Value?.ToString() switch
        {
            "IN" => Color.Green,
            "OUT" => Color.Gray,
            _ => Color.Firebrick
        };
        e.CellStyle.Font = new Font(grid.Font, FontStyle.Bold);
    }
}

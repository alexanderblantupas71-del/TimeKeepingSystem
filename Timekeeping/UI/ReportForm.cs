using Timekeeping.BLL;
namespace Timekeeping.UI;

// Shows total hours and pay per employee between two dates.
public partial class ReportForm : Form
{
    private readonly TimekeepingService _service;

    public ReportForm(TimekeepingService service)
    {
        InitializeComponent();
        _service = service;
        dtFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);   // 1st of this month
        dtTo.Value = DateTime.Today;
        ShowReport();
    }

    private void btnRun_Click(object? sender, EventArgs e) => ShowReport();

    private void ShowReport()
    {
        try
        {
            var rows = _service.GetReport(dtFrom.Value, dtTo.Value);
            grid.DataSource = rows;
            lblTotal.Text = $"Total: {rows.Sum(r => r.Hours):0.00} hrs   |   Pay: {rows.Sum(r => r.Pay):N2}";
        }
        catch (Exception ex)
        {
            lblTotal.Text = ex.Message;
        }
    }
}

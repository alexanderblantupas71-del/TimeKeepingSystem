using Timekeeping.BLL;
using Timekeeping.Models;
namespace Timekeeping.UI;

// Add and edit employees. Click a row to edit it, or click New.
public partial class EmployeeForm : Form
{
    private readonly TimekeepingService _service;
    private Employee _current = new();     // the employee shown in the boxes
    private bool _loading;

    public EmployeeForm(TimekeepingService service)
    {
        InitializeComponent();
        _service = service;
        ShowEmployees();
    }

    private void ShowEmployees()
    {
        _loading = true;
        grid.DataSource = _service.GetEmployees();
        grid.ClearSelection();
        _loading = false;
    }

    // Put the current employee into the text boxes
    private void ShowCurrent()
    {
        txtName.Text = _current.Name;
        txtDept.Text = _current.Department;
        numRate.Value = _current.HourlyRate;
        chkActive.Checked = _current.Active;
        lblMsg.Text = "";
    }

    private void grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_loading) return;
        if (grid.CurrentRow?.DataBoundItem is Employee emp)
        {
            _current = emp;
            ShowCurrent();
        }
    }

    private void btnNew_Click(object? sender, EventArgs e)
    {
        _current = new Employee();
        ShowCurrent();
        grid.ClearSelection();
        txtName.Focus();
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        _current.Name = txtName.Text;
        _current.Department = txtDept.Text.Trim();
        _current.HourlyRate = numRate.Value;
        _current.Active = chkActive.Checked;
        try
        {
            _service.SaveEmployee(_current);
            _current = new Employee();
            ShowCurrent();
            ShowEmployees();
        }
        catch (Exception ex)
        {
            lblMsg.Text = ex.Message;
        }
    }
}

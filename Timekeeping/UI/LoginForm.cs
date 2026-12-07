namespace Timekeeping.UI;

// A small box that asks for a password (or a new password).
// It only collects the text. The caller decides if it is right.
public partial class LoginForm : Form
{
    public string Password => txtPassword.Text;

    public LoginForm(string prompt, bool hideText)
    {
        InitializeComponent();
        lblPrompt.Text = prompt;
        txtPassword.UseSystemPasswordChar = hideText;   // dots for login, plain text for a new password
    }

    private void btnOk_Click(object? sender, EventArgs e)
    {
        if (txtPassword.Text == "")
        {
            lblMsg.Text = "Please type something.";
            return;
        }
        DialogResult = DialogResult.OK;
    }
}

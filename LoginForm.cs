using System.ComponentModel;
using System.Globalization;

namespace Tooded_EFCore;

public partial class LoginForm : Form
{
    private bool _keelLaetud = false;

    public LoginForm()
    {
        InitializeComponent();

        Load += LoginForm_Load;
        comboLanguage.SelectedIndexChanged += comboLanguage_SelectedIndexChanged;
    }

    private void LoginForm_Load(object? sender, EventArgs e)
    {
        _keelLaetud = false;

        comboLanguage.Items.Clear();
        comboLanguage.Items.Add("Eesti");
        comboLanguage.Items.Add("English");

        string lang = Properties.Settings.Default.UserLanguage;
        comboLanguage.SelectedItem = lang == "en-US" ? "English" : "Eesti";

        ApplyLanguageResources();

        _keelLaetud = true;
    }

    private void ApplyResourcesToControl(
        Control ctrl,
        ComponentResourceManager res)
    {
        res.ApplyResources(ctrl, ctrl.Name);

        foreach (Control child in ctrl.Controls)
        {
            ApplyResourcesToControl(child, res);
        }
    }

    private void ApplyLanguageResources()
    {
        var res = new ComponentResourceManager(typeof(LoginForm));

        ApplyResourcesToControl(this, res);
        res.ApplyResources(this, "$this");
    }

    private void ChangeLanguage(string lang)
    {
        Properties.Settings.Default.UserLanguage = lang;
        Properties.Settings.Default.Save();

        Thread.CurrentThread.CurrentUICulture = new CultureInfo(lang);
        Thread.CurrentThread.CurrentCulture = new CultureInfo(lang);

        ApplyLanguageResources();
    }

    private void comboLanguage_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_keelLaetud || comboLanguage.SelectedItem is not string selected)
            return;

        if (selected == "English")
            ChangeLanguage("en-US");
        else
            ChangeLanguage("et-EE");
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            using var db = new ToodedContext();

            string email = txtEmail.Text.Trim();

            var kasutaja = db.Kasutajad
                .FirstOrDefault(k => k.Email == email);

            if (kasutaja == null ||
                !PasswordHelper.Verify(
                    txtParool.Text, kasutaja.ParoolHash))
            {
                lblVeateade.Text = "Vale e-post või parool!";
                return;
            }

            AktiivneKasutaja.Roll = kasutaja.Roll;
            AktiivneKasutaja.Nimi = kasutaja.Nimi;
            AktiivneKasutaja.Email = kasutaja.Email;

            Hide();

            try
            {
                using var peamenuu = new Form1();
                peamenuu.ShowDialog();
            }
            finally
            {
                AktiivneKasutaja.Logout();
                Close();
            }
        }
        catch (Exception)
        {
            MessageBox.Show(
                lblVeateade.Text = "Vale e-post või parool!");
            return;
        }
    }
}
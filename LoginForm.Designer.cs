#nullable disable

using System.Drawing;
using System.Windows.Forms;

namespace Tooded_EFCore
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            paneel = new FlowLayoutPanel();
            lblPealkiri = new Label();
            lblJuhis = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblParool = new Label();
            txtParool = new TextBox();
            btnLogin = new Button();
            lblVeateade = new Label();
            comboLanguage = new ComboBox();
            paneel.SuspendLayout();
            SuspendLayout();
            // 
            // paneel
            // 
            resources.ApplyResources(paneel, "paneel");
            paneel.Controls.Add(lblPealkiri);
            paneel.Controls.Add(lblJuhis);
            paneel.Controls.Add(lblEmail);
            paneel.Controls.Add(txtEmail);
            paneel.Controls.Add(lblParool);
            paneel.Controls.Add(txtParool);
            paneel.Controls.Add(btnLogin);
            paneel.Controls.Add(lblVeateade);
            paneel.Name = "paneel";
            // 
            // lblPealkiri
            // 
            resources.ApplyResources(lblPealkiri, "lblPealkiri");
            lblPealkiri.BackColor = Color.Transparent;
            lblPealkiri.Name = "lblPealkiri";
            // 
            // lblJuhis
            // 
            resources.ApplyResources(lblJuhis, "lblJuhis");
            lblJuhis.BackColor = Color.Transparent;
            lblJuhis.Name = "lblJuhis";
            // 
            // lblEmail
            // 
            resources.ApplyResources(lblEmail, "lblEmail");
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Name = "lblEmail";
            // 
            // txtEmail
            // 
            resources.ApplyResources(txtEmail, "txtEmail");
            txtEmail.BackColor = Color.FromArgb(29, 35, 47);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.ForeColor = Color.FromArgb(235, 239, 247);
            txtEmail.Name = "txtEmail";
            // 
            // lblParool
            // 
            resources.ApplyResources(lblParool, "lblParool");
            lblParool.BackColor = Color.Transparent;
            lblParool.Name = "lblParool";
            // 
            // txtParool
            // 
            resources.ApplyResources(txtParool, "txtParool");
            txtParool.BackColor = Color.FromArgb(29, 35, 47);
            txtParool.BorderStyle = BorderStyle.FixedSingle;
            txtParool.ForeColor = Color.FromArgb(235, 239, 247);
            txtParool.Name = "txtParool";
            txtParool.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            resources.ApplyResources(btnLogin, "btnLogin");
            btnLogin.BackColor = Color.FromArgb(77, 130, 245);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnLogin.ForeColor = Color.FromArgb(235, 239, 247);
            btnLogin.Name = "btnLogin";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblVeateade
            // 
            resources.ApplyResources(lblVeateade, "lblVeateade");
            lblVeateade.BackColor = Color.Transparent;
            lblVeateade.ForeColor = Color.Salmon;
            lblVeateade.Name = "lblVeateade";
            // 
            // comboLanguage
            // 
            resources.ApplyResources(comboLanguage, "comboLanguage");
            comboLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            comboLanguage.FormattingEnabled = true;
            comboLanguage.Name = "comboLanguage";
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 22, 30);
            Controls.Add(comboLanguage);
            Controls.Add(paneel);
            ForeColor = Color.FromArgb(235, 239, 247);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            paneel.ResumeLayout(false);
            paneel.PerformLayout();
            ResumeLayout(false);
        }

        private FlowLayoutPanel paneel;
        private Label lblPealkiri;
        private Label lblJuhis;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblParool;
        private TextBox txtParool;
        private Button btnLogin;
        private Label lblVeateade;
        private ComboBox comboLanguage;
    }
}
#nullable disable

using System.Drawing;
using System.Windows.Forms;

namespace Tooded_EFCore
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            paneel = new FlowLayoutPanel();
            lblPealkiri = new Label();
            lblKasutaja = new Label();
            btnPood = new Button();
            btnArve = new Button();
            btnTooted = new Button();
            paneel.SuspendLayout();
            SuspendLayout();
            // 
            // paneel
            // 
            resources.ApplyResources(paneel, "paneel");
            paneel.Controls.Add(lblPealkiri);
            paneel.Controls.Add(lblKasutaja);
            paneel.Controls.Add(btnPood);
            paneel.Controls.Add(btnArve);
            paneel.Controls.Add(btnTooted);
            paneel.Name = "paneel";
            // 
            // lblPealkiri
            // 
            resources.ApplyResources(lblPealkiri, "lblPealkiri");
            lblPealkiri.BackColor = Color.Transparent;
            lblPealkiri.Name = "lblPealkiri";
            // 
            // lblKasutaja
            // 
            resources.ApplyResources(lblKasutaja, "lblKasutaja");
            lblKasutaja.BackColor = Color.Transparent;
            lblKasutaja.Name = "lblKasutaja";
            // 
            // btnPood
            // 
            resources.ApplyResources(btnPood, "btnPood");
            btnPood.BackColor = Color.FromArgb(77, 130, 245);
            btnPood.Cursor = Cursors.Hand;
            btnPood.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnPood.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnPood.ForeColor = Color.FromArgb(235, 239, 247);
            btnPood.Name = "btnPood";
            btnPood.UseVisualStyleBackColor = false;
            btnPood.Click += btnPood_Click;
            // 
            // btnArve
            // 
            resources.ApplyResources(btnArve, "btnArve");
            btnArve.BackColor = Color.FromArgb(29, 35, 47);
            btnArve.Cursor = Cursors.Hand;
            btnArve.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnArve.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnArve.ForeColor = Color.FromArgb(235, 239, 247);
            btnArve.Name = "btnArve";
            btnArve.UseVisualStyleBackColor = false;
            btnArve.Click += btnArve_Click;
            // 
            // btnTooted
            // 
            resources.ApplyResources(btnTooted, "btnTooted");
            btnTooted.BackColor = Color.FromArgb(29, 35, 47);
            btnTooted.Cursor = Cursors.Hand;
            btnTooted.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnTooted.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnTooted.ForeColor = Color.FromArgb(235, 239, 247);
            btnTooted.Name = "btnTooted";
            btnTooted.UseVisualStyleBackColor = false;
            btnTooted.Click += btnTooted_Click;
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 22, 30);
            Controls.Add(paneel);
            ForeColor = Color.FromArgb(235, 239, 247);
            Name = "Form1";
            paneel.ResumeLayout(false);
            paneel.PerformLayout();
            ResumeLayout(false);
        }

        private FlowLayoutPanel paneel;
        private Label lblPealkiri;
        private Label lblKasutaja;
        private Button btnPood;
        private Button btnArve;
        private Button btnTooted;
    }
}
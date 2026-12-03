#nullable disable

using System.Drawing;
using System.Windows.Forms;

namespace Tooded_EFCore
{
    partial class ArveForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ArveForm));
            paigutus = new TableLayoutPanel();
            lblPealkiri = new Label();
            valik = new FlowLayoutPanel();
            lblToode = new Label();
            btnLisaKorvi = new Button();
            listOstukorv = new ListBox();
            lblKokku = new Label();
            nupud = new FlowLayoutPanel();
            btnMiinus = new Button();
            btnPluss = new Button();
            btnEemalda = new Button();
            btnGenPDF = new Button();
            btnAvaPdf = new Button();
            btnSaadaEmail = new Button();
            paigutus.SuspendLayout();
            valik.SuspendLayout();
            nupud.SuspendLayout();
            SuspendLayout();
            // 
            // paigutus
            // 
            resources.ApplyResources(paigutus, "paigutus");
            paigutus.Controls.Add(lblPealkiri, 0, 0);
            paigutus.Controls.Add(valik, 0, 1);
            paigutus.Controls.Add(listOstukorv, 0, 2);
            paigutus.Controls.Add(lblKokku, 0, 3);
            paigutus.Controls.Add(nupud, 0, 4);
            paigutus.Name = "paigutus";
            // 
            // lblPealkiri
            // 
            resources.ApplyResources(lblPealkiri, "lblPealkiri");
            lblPealkiri.BackColor = Color.Transparent;
            lblPealkiri.Name = "lblPealkiri";
            // 
            // valik
            // 
            resources.ApplyResources(valik, "valik");
            valik.Controls.Add(lblToode);
            valik.Controls.Add(btnLisaKorvi);
            valik.Name = "valik";
            // 
            // lblToode
            // 
            resources.ApplyResources(lblToode, "lblToode");
            lblToode.BackColor = Color.Transparent;
            lblToode.Name = "lblToode";
            // 
            // btnLisaKorvi
            // 
            resources.ApplyResources(btnLisaKorvi, "btnLisaKorvi");
            btnLisaKorvi.BackColor = Color.FromArgb(77, 130, 245);
            btnLisaKorvi.Cursor = Cursors.Hand;
            btnLisaKorvi.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnLisaKorvi.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnLisaKorvi.ForeColor = Color.FromArgb(235, 239, 247);
            btnLisaKorvi.Name = "btnLisaKorvi";
            btnLisaKorvi.UseVisualStyleBackColor = false;
            btnLisaKorvi.Click += btnLisaKorvi_Click;
            // 
            // listOstukorv
            // 
            resources.ApplyResources(listOstukorv, "listOstukorv");
            listOstukorv.BackColor = Color.FromArgb(29, 35, 47);
            listOstukorv.BorderStyle = BorderStyle.FixedSingle;
            listOstukorv.ForeColor = Color.FromArgb(235, 239, 247);
            listOstukorv.Name = "listOstukorv";
            // 
            // lblKokku
            // 
            resources.ApplyResources(lblKokku, "lblKokku");
            lblKokku.BackColor = Color.Transparent;
            lblKokku.Name = "lblKokku";
            // 
            // nupud
            // 
            resources.ApplyResources(nupud, "nupud");
            nupud.Controls.Add(btnMiinus);
            nupud.Controls.Add(btnPluss);
            nupud.Controls.Add(btnEemalda);
            nupud.Controls.Add(btnGenPDF);
            nupud.Controls.Add(btnAvaPdf);
            nupud.Controls.Add(btnSaadaEmail);
            nupud.Name = "nupud";
            // 
            // btnMiinus
            // 
            resources.ApplyResources(btnMiinus, "btnMiinus");
            btnMiinus.BackColor = Color.FromArgb(29, 35, 47);
            btnMiinus.Cursor = Cursors.Hand;
            btnMiinus.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnMiinus.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnMiinus.ForeColor = Color.FromArgb(235, 239, 247);
            btnMiinus.Name = "btnMiinus";
            btnMiinus.UseVisualStyleBackColor = false;
            btnMiinus.Click += btnMiinus_Click;
            // 
            // btnPluss
            // 
            resources.ApplyResources(btnPluss, "btnPluss");
            btnPluss.BackColor = Color.FromArgb(29, 35, 47);
            btnPluss.Cursor = Cursors.Hand;
            btnPluss.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnPluss.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnPluss.ForeColor = Color.FromArgb(235, 239, 247);
            btnPluss.Name = "btnPluss";
            btnPluss.UseVisualStyleBackColor = false;
            btnPluss.Click += btnPluss_Click;
            // 
            // btnEemalda
            // 
            resources.ApplyResources(btnEemalda, "btnEemalda");
            btnEemalda.BackColor = Color.FromArgb(29, 35, 47);
            btnEemalda.Cursor = Cursors.Hand;
            btnEemalda.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnEemalda.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnEemalda.ForeColor = Color.Salmon;
            btnEemalda.Name = "btnEemalda";
            btnEemalda.UseVisualStyleBackColor = false;
            btnEemalda.Click += btnEemalda_Click;
            // 
            // btnGenPDF
            // 
            resources.ApplyResources(btnGenPDF, "btnGenPDF");
            btnGenPDF.BackColor = Color.FromArgb(77, 130, 245);
            btnGenPDF.Cursor = Cursors.Hand;
            btnGenPDF.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnGenPDF.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnGenPDF.ForeColor = Color.FromArgb(235, 239, 247);
            btnGenPDF.Name = "btnGenPDF";
            btnGenPDF.UseVisualStyleBackColor = false;
            btnGenPDF.Click += btnGenPDF_Click;
            // 
            // btnAvaPdf
            // 
            resources.ApplyResources(btnAvaPdf, "btnAvaPdf");
            btnAvaPdf.BackColor = Color.FromArgb(29, 35, 47);
            btnAvaPdf.Cursor = Cursors.Hand;
            btnAvaPdf.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnAvaPdf.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnAvaPdf.ForeColor = Color.FromArgb(235, 239, 247);
            btnAvaPdf.Name = "btnAvaPdf";
            btnAvaPdf.UseVisualStyleBackColor = false;
            btnAvaPdf.Click += btnAvaPdf_Click;
            // 
            // btnSaadaEmail
            // 
            resources.ApplyResources(btnSaadaEmail, "btnSaadaEmail");
            btnSaadaEmail.BackColor = Color.FromArgb(29, 35, 47);
            btnSaadaEmail.Cursor = Cursors.Hand;
            btnSaadaEmail.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnSaadaEmail.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnSaadaEmail.ForeColor = Color.FromArgb(235, 239, 247);
            btnSaadaEmail.Name = "btnSaadaEmail";
            btnSaadaEmail.UseVisualStyleBackColor = false;
            btnSaadaEmail.Click += btnSaadaEmail_Click;
            // 
            // ArveForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 22, 30);
            Controls.Add(paigutus);
            ForeColor = Color.FromArgb(235, 239, 247);
            MinimizeBox = false;
            Name = "ArveForm";
            FormClosing += ArveForm_FormClosing;
            Load += ArveForm_Load;
            paigutus.ResumeLayout(false);
            paigutus.PerformLayout();
            valik.ResumeLayout(false);
            valik.PerformLayout();
            nupud.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel paigutus;
        private Label lblPealkiri;
        private FlowLayoutPanel valik;
        private Label lblToode;
        private Button btnLisaKorvi;
        private ListBox listOstukorv;
        private Label lblKokku;
        private FlowLayoutPanel nupud;
        private Button btnMiinus;
        private Button btnPluss;
        private Button btnEemalda;
        private Button btnGenPDF;
        private Button btnAvaPdf;
        private Button btnSaadaEmail;
    }
}
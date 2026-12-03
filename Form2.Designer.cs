#nullable disable

using System.Drawing;
using System.Windows.Forms;

namespace Tooded_EFCore
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            paigutus = new TableLayoutPanel();
            lblPealkiri = new Label();
            dataGridViewTooted = new DataGridView();
            valjad = new FlowLayoutPanel();
            lblNimetus = new Label();
            txtNimetus = new TextBox();
            lblKogus = new Label();
            txtKogus = new TextBox();
            lblHind = new Label();
            txtHind = new TextBox();
            lblKategooria = new Label();
            comboKategooria = new ComboBox();
            picturePilt = new PictureBox();
            btnValiPilt = new Button();
            btnLisa = new Button();
            btnUuenda = new Button();
            btnKustuta = new Button();
            button1 = new Button();
            btnArve = new Button();
            paigutus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTooted).BeginInit();
            valjad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picturePilt).BeginInit();
            SuspendLayout();
            // 
            // paigutus
            // 
            resources.ApplyResources(paigutus, "paigutus");
            paigutus.Controls.Add(lblPealkiri, 0, 0);
            paigutus.Controls.Add(dataGridViewTooted, 0, 1);
            paigutus.Controls.Add(valjad, 1, 1);
            paigutus.Name = "paigutus";
            // 
            // lblPealkiri
            // 
            resources.ApplyResources(lblPealkiri, "lblPealkiri");
            lblPealkiri.BackColor = Color.Transparent;
            paigutus.SetColumnSpan(lblPealkiri, 2);
            lblPealkiri.Name = "lblPealkiri";
            lblPealkiri.Click += lblPealkiri_Click;
            // 
            // dataGridViewTooted
            // 
            resources.ApplyResources(dataGridViewTooted, "dataGridViewTooted");
            dataGridViewTooted.AllowUserToAddRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(24, 30, 41);
            dataGridViewTooted.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewTooted.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewTooted.BackgroundColor = Color.FromArgb(29, 35, 47);
            dataGridViewTooted.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(52, 63, 82);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(235, 239, 247);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(52, 63, 82);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(235, 239, 247);
            dataGridViewTooted.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(29, 35, 47);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(235, 239, 247);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(44, 72, 117);
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dataGridViewTooted.DefaultCellStyle = dataGridViewCellStyle6;
            dataGridViewTooted.EnableHeadersVisualStyles = false;
            dataGridViewTooted.GridColor = Color.FromArgb(52, 63, 82);
            dataGridViewTooted.MultiSelect = false;
            dataGridViewTooted.Name = "dataGridViewTooted";
            dataGridViewTooted.ReadOnly = true;
            dataGridViewTooted.RowHeadersVisible = false;
            dataGridViewTooted.RowTemplate.Height = 35;
            dataGridViewTooted.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTooted.CellClick += dataGridViewTooted_CellClick;
            // 
            // valjad
            // 
            resources.ApplyResources(valjad, "valjad");
            valjad.Controls.Add(lblNimetus);
            valjad.Controls.Add(txtNimetus);
            valjad.Controls.Add(lblKogus);
            valjad.Controls.Add(txtKogus);
            valjad.Controls.Add(lblHind);
            valjad.Controls.Add(txtHind);
            valjad.Controls.Add(lblKategooria);
            valjad.Controls.Add(comboKategooria);
            valjad.Controls.Add(picturePilt);
            valjad.Controls.Add(btnValiPilt);
            valjad.Controls.Add(btnLisa);
            valjad.Controls.Add(btnUuenda);
            valjad.Controls.Add(btnKustuta);
            valjad.Controls.Add(button1);
            valjad.Controls.Add(btnArve);
            valjad.Name = "valjad";
            // 
            // lblNimetus
            // 
            resources.ApplyResources(lblNimetus, "lblNimetus");
            lblNimetus.BackColor = Color.Transparent;
            lblNimetus.Name = "lblNimetus";
            // 
            // txtNimetus
            // 
            resources.ApplyResources(txtNimetus, "txtNimetus");
            txtNimetus.BackColor = Color.FromArgb(29, 35, 47);
            txtNimetus.BorderStyle = BorderStyle.FixedSingle;
            txtNimetus.ForeColor = Color.FromArgb(235, 239, 247);
            txtNimetus.Name = "txtNimetus";
            // 
            // lblKogus
            // 
            resources.ApplyResources(lblKogus, "lblKogus");
            lblKogus.BackColor = Color.Transparent;
            lblKogus.Name = "lblKogus";
            // 
            // txtKogus
            // 
            resources.ApplyResources(txtKogus, "txtKogus");
            txtKogus.BackColor = Color.FromArgb(29, 35, 47);
            txtKogus.BorderStyle = BorderStyle.FixedSingle;
            txtKogus.ForeColor = Color.FromArgb(235, 239, 247);
            txtKogus.Name = "txtKogus";
            // 
            // lblHind
            // 
            resources.ApplyResources(lblHind, "lblHind");
            lblHind.BackColor = Color.Transparent;
            lblHind.Name = "lblHind";
            // 
            // txtHind
            // 
            resources.ApplyResources(txtHind, "txtHind");
            txtHind.BackColor = Color.FromArgb(29, 35, 47);
            txtHind.BorderStyle = BorderStyle.FixedSingle;
            txtHind.ForeColor = Color.FromArgb(235, 239, 247);
            txtHind.Name = "txtHind";
            // 
            // lblKategooria
            // 
            resources.ApplyResources(lblKategooria, "lblKategooria");
            lblKategooria.BackColor = Color.Transparent;
            lblKategooria.Name = "lblKategooria";
            // 
            // comboKategooria
            // 
            resources.ApplyResources(comboKategooria, "comboKategooria");
            comboKategooria.BackColor = Color.FromArgb(29, 35, 47);
            comboKategooria.DropDownStyle = ComboBoxStyle.DropDownList;
            comboKategooria.ForeColor = Color.FromArgb(235, 239, 247);
            comboKategooria.Name = "comboKategooria";
            // 
            // picturePilt
            // 
            resources.ApplyResources(picturePilt, "picturePilt");
            picturePilt.BackColor = Color.FromArgb(29, 35, 47);
            picturePilt.BorderStyle = BorderStyle.FixedSingle;
            picturePilt.Name = "picturePilt";
            picturePilt.TabStop = false;
            // 
            // btnValiPilt
            // 
            resources.ApplyResources(btnValiPilt, "btnValiPilt");
            btnValiPilt.BackColor = Color.FromArgb(29, 35, 47);
            btnValiPilt.Cursor = Cursors.Hand;
            btnValiPilt.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnValiPilt.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnValiPilt.ForeColor = Color.FromArgb(235, 239, 247);
            btnValiPilt.Name = "btnValiPilt";
            btnValiPilt.UseVisualStyleBackColor = false;
            btnValiPilt.Click += btnValiPilt_Click;
            // 
            // btnLisa
            // 
            resources.ApplyResources(btnLisa, "btnLisa");
            btnLisa.BackColor = Color.FromArgb(77, 130, 245);
            btnLisa.Cursor = Cursors.Hand;
            btnLisa.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnLisa.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnLisa.ForeColor = Color.FromArgb(235, 239, 247);
            btnLisa.Name = "btnLisa";
            btnLisa.UseVisualStyleBackColor = false;
            btnLisa.Click += btnLisa_Click;
            // 
            // btnUuenda
            // 
            resources.ApplyResources(btnUuenda, "btnUuenda");
            btnUuenda.BackColor = Color.FromArgb(29, 35, 47);
            btnUuenda.Cursor = Cursors.Hand;
            btnUuenda.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnUuenda.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnUuenda.ForeColor = Color.FromArgb(235, 239, 247);
            btnUuenda.Name = "btnUuenda";
            btnUuenda.UseVisualStyleBackColor = false;
            btnUuenda.Click += btnUuenda_Click;
            // 
            // btnKustuta
            // 
            resources.ApplyResources(btnKustuta, "btnKustuta");
            btnKustuta.BackColor = Color.FromArgb(29, 35, 47);
            btnKustuta.Cursor = Cursors.Hand;
            btnKustuta.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            btnKustuta.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            btnKustuta.ForeColor = Color.Salmon;
            btnKustuta.Name = "btnKustuta";
            btnKustuta.UseVisualStyleBackColor = false;
            btnKustuta.Click += btnKustuta_Click;
            // 
            // button1
            // 
            resources.ApplyResources(button1, "button1");
            button1.BackColor = Color.FromArgb(29, 35, 47);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = Color.FromArgb(52, 63, 82);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 65, 94);
            button1.ForeColor = Color.FromArgb(235, 239, 247);
            button1.Name = "button1";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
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
            // Form2
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 22, 30);
            Controls.Add(paigutus);
            ForeColor = Color.FromArgb(235, 239, 247);
            Name = "Form2";
            Load += Form2_Load;
            paigutus.ResumeLayout(false);
            paigutus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTooted).EndInit();
            valjad.ResumeLayout(false);
            valjad.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picturePilt).EndInit();
            ResumeLayout(false);
        }

        private TableLayoutPanel paigutus;
        private Label lblPealkiri;
        private DataGridView dataGridViewTooted;
        private FlowLayoutPanel valjad;
        private Label lblNimetus;
        private TextBox txtNimetus;
        private Label lblKogus;
        private TextBox txtKogus;
        private Label lblHind;
        private TextBox txtHind;
        private Label lblKategooria;
        private ComboBox comboKategooria;
        private PictureBox picturePilt;
        private Button btnValiPilt;
        private Button btnLisa;
        private Button btnUuenda;
        private Button btnKustuta;
        private Button button1;
        private Button btnArve;
    }
}
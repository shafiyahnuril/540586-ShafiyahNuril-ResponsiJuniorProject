using System.Drawing.Printing;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace responsi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pbLogo = new PictureBox();
            lblJudul = new Label();
            gbDeveloper = new GroupBox();
            lblNama = new Label();
            txtNama = new TextBox();
            lblProyek = new Label();
            cbProyek = new ComboBox();
            lblStatus = new Label();
            cbStatus = new ComboBox();
            gbKinerja = new GroupBox();
            lblFitur = new Label();
            txtFitur = new TextBox();
            lblBug = new Label();
            txtBug = new TextBox();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            lblDaftar = new Label();
            dgvData = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            gbDeveloper.SuspendLayout();
            gbKinerja.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // pbLogo
            // 
            pbLogo.BackColor = Color.LightGray;
            pbLogo.Location = new Point(23, 20);
            pbLogo.Margin = new Padding(3, 4, 3, 4);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(69, 80);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 0;
            pbLogo.TabStop = false;
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Font = new System.Drawing.Font("Segoe UI", 16F, FontStyle.Bold);
            lblJudul.Location = new Point(109, 37);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(499, 37);
            lblJudul.TabIndex = 1;
            lblJudul.Text = "Developer Team Performance Tracker";
            // 
            // gbDeveloper
            // 
            gbDeveloper.Controls.Add(lblNama);
            gbDeveloper.Controls.Add(txtNama);
            gbDeveloper.Controls.Add(lblProyek);
            gbDeveloper.Controls.Add(cbProyek);
            gbDeveloper.Controls.Add(lblStatus);
            gbDeveloper.Controls.Add(cbStatus);
            gbDeveloper.Location = new Point(23, 120);
            gbDeveloper.Margin = new Padding(3, 4, 3, 4);
            gbDeveloper.Name = "gbDeveloper";
            gbDeveloper.Padding = new Padding(3, 4, 3, 4);
            gbDeveloper.Size = new Size(434, 187);
            gbDeveloper.TabIndex = 2;
            gbDeveloper.TabStop = false;
            gbDeveloper.Text = "Data Developer";
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Location = new Point(17, 40);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(122, 20);
            lblNama.TabIndex = 0;
            lblNama.Text = "Nama Developer";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(149, 36);
            txtNama.Margin = new Padding(3, 4, 3, 4);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(262, 27);
            txtNama.TabIndex = 1;
            // 
            // lblProyek
            // 
            lblProyek.AutoSize = true;
            lblProyek.Location = new Point(17, 87);
            lblProyek.Name = "lblProyek";
            lblProyek.Size = new Size(85, 20);
            lblProyek.TabIndex = 2;
            lblProyek.Text = "Pilih Proyek";
            // 
            // cbProyek
            // 
            cbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProyek.FormattingEnabled = true;
            cbProyek.Location = new Point(149, 83);
            cbProyek.Margin = new Padding(3, 4, 3, 4);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(262, 28);
            cbProyek.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(17, 133);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(104, 20);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status Kontrak";
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(149, 129);
            cbStatus.Margin = new Padding(3, 4, 3, 4);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(262, 28);
            cbStatus.TabIndex = 5;
            // 
            // gbKinerja
            // 
            gbKinerja.Controls.Add(lblFitur);
            gbKinerja.Controls.Add(txtFitur);
            gbKinerja.Controls.Add(lblBug);
            gbKinerja.Controls.Add(txtBug);
            gbKinerja.Location = new Point(480, 120);
            gbKinerja.Margin = new Padding(3, 4, 3, 4);
            gbKinerja.Name = "gbKinerja";
            gbKinerja.Padding = new Padding(3, 4, 3, 4);
            gbKinerja.Size = new Size(434, 187);
            gbKinerja.TabIndex = 3;
            gbKinerja.TabStop = false;
            gbKinerja.Text = "Data Kinerja";
            // 
            // lblFitur
            // 
            lblFitur.AutoSize = true;
            lblFitur.Location = new Point(17, 40);
            lblFitur.Name = "lblFitur";
            lblFitur.Size = new Size(88, 20);
            lblFitur.TabIndex = 0;
            lblFitur.Text = "Fitur Selesai";
            // 
            // txtFitur
            // 
            txtFitur.Location = new Point(149, 36);
            txtFitur.Margin = new Padding(3, 4, 3, 4);
            txtFitur.Name = "txtFitur";
            txtFitur.Size = new Size(262, 27);
            txtFitur.TabIndex = 1;
            // 
            // lblBug
            // 
            lblBug.AutoSize = true;
            lblBug.Location = new Point(17, 87);
            lblBug.Name = "lblBug";
            lblBug.Size = new Size(85, 20);
            lblBug.TabIndex = 2;
            lblBug.Text = "Jumlah Bug";
            // 
            // txtBug
            // 
            txtBug.Location = new Point(149, 83);
            txtBug.Margin = new Padding(3, 4, 3, 4);
            txtBug.Name = "txtBug";
            txtBug.Size = new Size(262, 27);
            txtBug.TabIndex = 3;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(23, 327);
            btnInsert.Margin = new Padding(3, 4, 3, 4);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(137, 47);
            btnInsert.TabIndex = 4;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(171, 327);
            btnUpdate.Margin = new Padding(3, 4, 3, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(137, 47);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(320, 327);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(137, 47);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // lblDaftar
            // 
            lblDaftar.AutoSize = true;
            lblDaftar.Location = new Point(23, 393);
            lblDaftar.Name = "lblDaftar";
            lblDaftar.Size = new Size(144, 20);
            lblDaftar.TabIndex = 7;
            lblDaftar.Text = "Daftar Performa Tim";
            // 
            // dgvData
            // 
            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.ColumnHeadersHeight = 29;
            dgvData.Location = new Point(23, 427);
            dgvData.Margin = new Padding(3, 4, 3, 4);
            dgvData.MultiSelect = false;
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersWidth = 51;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(891, 293);
            dgvData.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(937, 747);
            Controls.Add(pbLogo);
            Controls.Add(lblJudul);
            Controls.Add(gbDeveloper);
            Controls.Add(gbKinerja);
            Controls.Add(btnInsert);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(lblDaftar);
            Controls.Add(dgvData);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Developer Team Performance Tracker";
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            gbDeveloper.ResumeLayout(false);
            gbDeveloper.PerformLayout();
            gbKinerja.ResumeLayout(false);
            gbKinerja.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbLogo;
        private Label lblJudul;
        private GroupBox gbDeveloper;
        private Label lblNama;
        private TextBox txtNama;
        private Label lblProyek;
        private ComboBox cbProyek;
        private Label lblStatus;
        private ComboBox cbStatus;
        private GroupBox gbKinerja;
        private Label lblFitur;
        private TextBox txtFitur;
        private Label lblBug;
        private TextBox txtBug;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private Label lblDaftar;
        private DataGridView dgvData;
    }
}
using Npgsql;
using responsi;
using System.Data;

namespace responsi
{
    public partial class Form1 : Form
    {
        NpgsqlConnection conn;
        string connstring = "Host=localhost;Port=5432;Username=postgres;Password=informatika;Database=responsi";
        int selectedId = -1;

        public Form1()
        {
            InitializeComponent();
            conn = new NpgsqlConnection(connstring);
            Load += Form1_Load;
            btnInsert.Click += btnInsert_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            dgvData.CellClick += dgvData_CellClick;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            cbStatus.Items.Add("Full-Time");
            cbStatus.Items.Add("Freelance");
            IsiProyek();
            LoadData();
        }

        private void IsiProyek()
        {
            try
            {
                conn.Open();
                var cmd = new NpgsqlCommand("select id_proyek, nama_proyek from proyek order by id_proyek", conn);
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
                cbProyek.DisplayMember = "nama_proyek";
                cbProyek.ValueMember = "id_proyek";
                cbProyek.DataSource = dt;
                cbProyek.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private Developer BuatDeveloperObj(string nama, string proyek, string status, int fitur, int bug)
        {
            if (status == "Full-Time") return new FullTime(nama, proyek, status, fitur, bug);
            return new Freelance(nama, proyek, status, fitur, bug);
        }

        private void LoadData()
        {
            try
            {
                conn.Open();
                var cmd = new NpgsqlCommand("select * from dev_select()", conn);
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
                dt.Columns.Add("skor", typeof(int));
                dt.Columns.Add("gaji", typeof(int));
                foreach (DataRow r in dt.Rows)
                {
                    Developer d = BuatDeveloperObj(r["nama_dev"].ToString()!, r["id_proyek"].ToString()!,
                        r["status_kontrak"].ToString()!, Convert.ToInt32(r["fitur_selesai"]),
                        Convert.ToInt32(r["jumlah_bug"]));
                    r["skor"] = d.HitungSkor();
                    r["gaji"] = d.HitungGaji();
                }
                dgvData.DataSource = dt;
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Kosongkan()
        {
            txtNama.Clear();
            txtFitur.Clear();
            txtBug.Clear();
            cbProyek.SelectedIndex = -1;
            cbStatus.SelectedIndex = -1;
            selectedId = -1;
        }

        private Developer? BuatDeveloper()
        {
            if (cbProyek.SelectedValue == null || cbStatus.SelectedItem == null)
            {
                MessageBox.Show("Pilih proyek dan status kontrak!");
                return null;
            }
            int fitur, bug;
            if (!int.TryParse(txtFitur.Text, out fitur) || !int.TryParse(txtBug.Text, out bug))
            {
                MessageBox.Show("Fitur dan bug harus berupa angka!");
                return null;
            }
            try
            {
                return BuatDeveloperObj(txtNama.Text, cbProyek.SelectedValue.ToString()!,
                                        cbStatus.SelectedItem.ToString()!, fitur, bug);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        private void dgvData_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvData.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["id_dev"].Value);
            txtNama.Text = Convert.ToString(row.Cells["nama_dev"].Value);
            txtFitur.Text = Convert.ToString(row.Cells["fitur_selesai"].Value);
            txtBug.Text = Convert.ToString(row.Cells["jumlah_bug"].Value);
            cbProyek.SelectedValue = Convert.ToString(row.Cells["id_proyek"].Value) ?? "";
            cbStatus.SelectedItem = Convert.ToString(row.Cells["status_kontrak"].Value);
        }

        private void btnInsert_Click(object? sender, EventArgs e)
        {
            var dev = BuatDeveloper();
            if (dev == null) return;
            try
            {
                conn.Open();
                var cmd = new NpgsqlCommand("select dev_insert(@nama,@proyek,@status,@fitur,@bug)", conn);
                cmd.Parameters.AddWithValue("@nama", dev.Nama);
                cmd.Parameters.AddWithValue("@proyek", dev.IdProyek);
                cmd.Parameters.AddWithValue("@status", dev.StatusKontrak);
                cmd.Parameters.AddWithValue("@fitur", dev.FiturSelesai);
                cmd.Parameters.AddWithValue("@bug", dev.JumlahBug);
                int hasil = (int)cmd.ExecuteScalar()!;
                conn.Close();
                if (hasil == 1)
                {
                    MessageBox.Show("INSERT SUCCESS!");
                    Kosongkan();
                    LoadData();
                }
                else MessageBox.Show("INSERT FAIL!!");
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Pilih baris di tabel dulu!");
                return;
            }
            var dev = BuatDeveloper();
            if (dev == null) return;
            try
            {
                conn.Open();
                var cmd = new NpgsqlCommand("select dev_update(@id,@nama,@proyek,@status,@fitur,@bug)", conn);
                cmd.Parameters.AddWithValue("@id", selectedId);
                cmd.Parameters.AddWithValue("@nama", dev.Nama);
                cmd.Parameters.AddWithValue("@proyek", dev.IdProyek);
                cmd.Parameters.AddWithValue("@status", dev.StatusKontrak);
                cmd.Parameters.AddWithValue("@fitur", dev.FiturSelesai);
                cmd.Parameters.AddWithValue("@bug", dev.JumlahBug);
                int hasil = (int)cmd.ExecuteScalar()!;
                conn.Close();
                if (hasil == 1)
                {
                    MessageBox.Show("UPDATE SUCCESS!");
                    Kosongkan();
                    LoadData();
                }
                else MessageBox.Show("UPDATE FAIL!!");
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Pilih baris di tabel dulu!");
                return;
            }
            var jawab = MessageBox.Show("Yakin hapus data ini?", "Konfirmasi",
                                        MessageBoxButtons.YesNo);
            if (jawab != DialogResult.Yes) return;
            try
            {
                conn.Open();
                var cmd = new NpgsqlCommand("select dev_delete(@id)", conn);
                cmd.Parameters.AddWithValue("@id", selectedId);
                int hasil = (int)cmd.ExecuteScalar()!;
                conn.Close();
                if (hasil == 1)
                {
                    MessageBox.Show("DELETE SUCCESS!");
                    Kosongkan();
                    LoadData();
                }
                else MessageBox.Show("DELETE FAIL!!");
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
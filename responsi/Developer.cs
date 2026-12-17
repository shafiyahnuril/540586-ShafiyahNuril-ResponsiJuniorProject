using responsi;

namespace responsi
{
    public abstract class Developer : Person
    {
        private int _fiturSelesai;
        private int _jumlahBug;

        public int IdDev { get; set; }
        public string IdProyek { get; set; } = "";
        public string StatusKontrak { get; set; } = "";

        public int FiturSelesai
        {
            get { return _fiturSelesai; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Fitur tidak boleh negatif");
                _fiturSelesai = value;
            }
        }

        public int JumlahBug
        {
            get { return _jumlahBug; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Bug tidak boleh negatif");
                _jumlahBug = value;
            }
        }

        public Developer(string nama, string idProyek, string status,
                         int fitur, int bug) : base(nama)
        {
            IdProyek = idProyek;
            StatusKontrak = status;
            FiturSelesai = fitur;
            JumlahBug = bug;
        }

        public abstract int HitungSkor();
        public abstract int HitungGaji();
    }
}
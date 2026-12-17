namespace responsi
{
    public class FullTime : Developer
    {
        public FullTime(string nama, string idProyek, string status, int fitur, int bug)
            : base(nama, idProyek, status, fitur, bug) { }

        public override int HitungSkor()
        {
            return Math.Max(0, FiturSelesai * 10 - JumlahBug * 5);
        }

        public override int HitungGaji()
        {
            int skor = HitungSkor();
            int bonus = 0;
            if (skor >= 100) bonus = 8000000 * 20 / 100;
            else if (skor >= 50) bonus = 8000000 * 10 / 100;
            return 8000000 + bonus;
        }
    }

    public class Freelance : Developer
    {
        public Freelance(string nama, string idProyek, string status, int fitur, int bug)
            : base(nama, idProyek, status, fitur, bug) { }

        public override int HitungSkor()
        {
            return Math.Max(0, FiturSelesai * 10 - JumlahBug * 8);
        }

        public override int HitungGaji()
        {
            return Math.Max(0, FiturSelesai * 500000 - JumlahBug * 100000);
        }
    }
}
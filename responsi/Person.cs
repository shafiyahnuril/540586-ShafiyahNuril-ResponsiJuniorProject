namespace responsi
{
    public class Person
    {
        private string _nama = "";

        public string Nama
        {
            get { return _nama; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama tidak boleh kosong");
                _nama = value;
            }
        }

        public Person(string nama)
        {
            Nama = nama;
        }
    }
}
siswa siswaobj = new siswa("Jeefta", "jeefta@gmail.com", "12345", "siswa", "XPG2");
guru guruobj = new guru("kuyang", "kuyang@gmail.com", "12345", "guru", "coding");

class user
{
    public string Nama;
    public string Email;
    public string Password;
    public string Role;

    public user(string nama, string email, string password, string role)
    {
        Nama = nama;
        Email = email;
        Password = password;
        Role = role;
    }

    public void TampilanInfo()
    {
        Console.WriteLine("menampilkan info user....");
        Console.WriteLine($"Nama: {Nama}");
        Console.WriteLine($"Role: {Role}");
    }
}

class siswa : user
{
    public string ClassName;

    public siswa(string nama, string email, string password, string role, string classname) : base(nama, email, password, role)
    {
        ClassName = classname;
    }

    public void SubmitTugas()
    {
        Console.WriteLine($"Siswa {Nama} sudah mengumpulkan tugas");
    }
}

class guru : user
{
    public string Mapel;

    public guru(string nama, string email, string password, string role, string mapel) : base(nama, email, password, role)
    {
        Mapel = mapel;
    }

    public void Nilai()
    {
        Console.WriteLine($"Guru {Nama} sudah memberi nilai");
    }
}
using System;
using System.Collections.Generic;

namespace TugasPBO
{
    class Karyawan
    {
        public string Nama { get; set; }
        public double Gaji { get; set; }

        public Karyawan(string nama, double gaji)
        {
            Nama = nama;
            Gaji = gaji;
        }

        public virtual void Kerja()
        {
            Console.WriteLine($"{Nama} sedang bekerja.");
        }

        public virtual void InfoKaryawan()
        {
            Console.WriteLine($"Nama : {Nama}");
            Console.WriteLine($"Gaji : Rp {Gaji}");
        }
    }

    class Tetap : Karyawan
    {
        public double Tunjangan { get; set; }

        public Tetap(string nama, double gaji, double tunjangan)
            : base(nama, gaji)
        {
            Tunjangan = tunjangan;
        }

        public double HitungGajiTotal()
        {
            return Gaji + Tunjangan;
        }

        public override void InfoKaryawan()
        {
            Console.WriteLine($"Nama : {Nama}");
            Console.WriteLine($"Gaji : Rp {Gaji}");
            Console.WriteLine($"Tunjangan : Rp {Tunjangan}");
        }

        public override void Kerja()
        {
            Console.WriteLine($"{Nama} bekerja sebagai karyawan tetap.");
        }
    }

    class Manager : Tetap
    {
        public Manager(string nama, double gaji, double tunjangan)
            : base(nama, gaji, tunjangan)
        {
        }

        public void Memimpin()
        {
            Console.WriteLine($"{Nama} sedang memimpin tim.");
        }

        public override void Kerja()
        {
            Console.WriteLine($"{Nama} bekerja sebagai manager.");
        }
    }

    class Staff : Tetap
    {
        public Staff(string nama, double gaji, double tunjangan)
            : base(nama, gaji, tunjangan)
        {
        }

        public void KerjakanTugas()
        {
            Console.WriteLine($"{Nama} sedang mengerjakan tugas.");
        }

        public override void Kerja()
        {
            Console.WriteLine($"{Nama} bekerja sebagai staff.");
        }
    }

    class Kontrak : Karyawan
    {
        public int Durasi { get; set; }

        public Kontrak(string nama, double gaji, int durasi)
            : base(nama, gaji)
        {
            Durasi = durasi;
        }

        public void CekKontrak()
        {
            Console.WriteLine($"{Nama} memiliki kontrak selama {Durasi} bulan.");
        }

        public override void Kerja()
        {
            Console.WriteLine($"{Nama} bekerja sebagai karyawan kontrak.");
        }
    }

    class Magang : Kontrak
    {
        public Magang(string nama, double gaji, int durasi)
            : base(nama, gaji, durasi)
        {
        }

        public void Belajar()
        {
            Console.WriteLine($"{Nama} sedang belajar.");
        }

        public override void Kerja()
        {
            Console.WriteLine($"{Nama} bekerja sebagai peserta magang.");
        }
    }

    class Freelancer : Kontrak
    {
        public Freelancer(string nama, double gaji, int durasi)
            : base(nama, gaji, durasi)
        {
        }

        public void AmbilProyek()
        {
            Console.WriteLine($"{Nama} sedang mengambil proyek.");
        }

        public override void Kerja()
        {
            Console.WriteLine($"{Nama} bekerja sebagai freelancer.");
        }
    }

    class Perusahaan
    {
        private List<Karyawan> daftarKaryawan = new List<Karyawan>();

        public void TambahKaryawan(Karyawan karyawan)
        {
            daftarKaryawan.Add(karyawan);
        }

        public void DaftarKaryawan()
        {
            foreach (Karyawan k in daftarKaryawan)
            {
                k.InfoKaryawan();
                k.Kerja();
                Console.WriteLine("------------------------");
            }
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            // Membuat objek perusahaan
            Perusahaan perusahaan = new Perusahaan();

            // Membuat objek karyawan
            Manager manager = new Manager("Marlon", 8000000, 4000000);
            Staff staff = new Staff("Tom", 6000000, 2000000);
            Magang magang = new Magang("Henry", 3000000, 6);
            Freelancer freelancer = new Freelancer("Theo", 5000000, 3);

            // Menambahkan ke perusahaan
            perusahaan.TambahKaryawan(manager);
            perusahaan.TambahKaryawan(staff);
            perusahaan.TambahKaryawan(magang);
            perusahaan.TambahKaryawan(freelancer);

            // Menampilkan semua data
            Console.WriteLine("=== DAFTAR KARYAWAN ===");
            perusahaan.DaftarKaryawan();

            Console.WriteLine();

            // Method khusus
            Console.WriteLine("=== METHOD KHUSUS ===");
            manager.Memimpin();
            staff.KerjakanTugas();
            magang.Belajar();
            freelancer.AmbilProyek();
        }
    }
}
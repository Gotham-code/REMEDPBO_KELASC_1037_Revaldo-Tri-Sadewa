using System;
using System.Collections.Generic;

namespace PBOREMED
{
    public abstract class PesananTransportasi
    {
        //1. ENCAPSULATION: Atribut Private
        private string namaPenumpang;
        private string idPesanan;
        private string lokasiTujuan;

       
        private List<RiwayatPerjalanan> daftarRiwayat = new List<RiwayatPerjalanan>();


        public string NamaPenumpang
        {
            get { return namaPenumpang; }
            set { namaPenumpang = value; }
        }

        public string IdPesanan
        {
            get { return idPesanan; }
            set { idPesanan = value; }
        }

        public string LokasiTujuan
        {
            get { return lokasiTujuan; }
            set { lokasiTujuan = value; }
        }

        
        public PesananTransportasi(string namaPenumpang, string idPesanan, string lokasiTujuan)
        {
            this.namaPenumpang = namaPenumpang;
            this.idPesanan = idPesanan;
            this.lokasiTujuan = lokasiTujuan;
        }

        //3. POLYMORPHISM: Metode Abstrak yang wajib di-override di kelas turunan
        public abstract double HitungTarif(double jarakKm);

        // Metode Tambahan untuk Composition (Poin 5)
        public void TambahPerjalanan(string jenisLayanan, double jarakKm, string tanggalPesan)
        {
            RiwayatPerjalanan riwayat = new RiwayatPerjalanan(jenisLayanan, jarakKm, tanggalPesan);
            daftarRiwayat.Add(riwayat);
        }

        // Metode Umum untuk menampilkan info utama dan riwayatnya
        public void TampilInfo(double jarakKm)
        {
            Console.WriteLine($"Nama: {namaPenumpang} | ID: {idPesanan} | Tujuan: {lokasiTujuan}");
            Console.WriteLine($"Total: Rp {HitungTarif(jarakKm)}");
            CetakRiwayat();
        }

        private void CetakRiwayat()
        {
            int no = 1;
            foreach (var riwayat in daftarRiwayat)
            {
                Console.WriteLine($"{no}. {riwayat.JenisLayanan} | {riwayat.JarakKm} km | {riwayat.TanggalPesan}");
                no++;
            }
        }
    }


    // 2. INHERITANCE: Kelas Turunan LayananMotor

    public class LayananMotor : PesananTransportasi
    {
        private double tarifPerKm;

        public LayananMotor(string namaPenumpang, string idPesanan, string lokasiTujuan, double tarifPerKm)
            : base(namaPenumpang, idPesanan, lokasiTujuan) 
        {
            this.tarifPerKm = tarifPerKm;
        }

        // 3. POLYMORPHISM: Override rumus tarif Motor
        public override double HitungTarif(double jarakKm)
        {
            return jarakKm * tarifPerKm;
        }
    }

    
    // 2. INHERITANCE: Kelas Turunan LayananMobil
    
    public class LayananMobil : PesananTransportasi
    {
        private double tarifPerKm;
        private double biayaTol;

        public LayananMobil(string namaPenumpang, string idPesanan, string lokasiTujuan, double tarifPerKm, double biayaTol)
            : base(namaPenumpang, idPesanan, lokasiTujuan) // Memanggil constructor induk
        {
            this.tarifPerKm = tarifPerKm;
            this.biayaTol = biayaTol;
        }

        // 3. POLYMORPHISM: Override rumus tarif Mobil + Tol
        public override double HitungTarif(double jarakKm)
        {
            return (jarakKm * tarifPerKm) + biayaTol;
        }
    }

    // 5. COMPOSITION: Kelas RiwayatPerjalanan
    public class RiwayatPerjalanan
    {
        public string JenisLayanan { get; set; }
        public double JarakKm { get; set; }
        public string TanggalPesan { get; set; }

        public RiwayatPerjalanan(string jenisLayanan, double jarakKm, string tanggalPesan)
        {
            JenisLayanan = jenisLayanan;
            JarakKm = jarakKm;
            TanggalPesan = tanggalPesan;
        }
    }

   
    class Program
    {
        static void Main(string[] args)
        {
            
            double jarakPerjalanan = 10;

            LayananMobil pesananUser = new LayananMobil("Revaldo Tri Sadewa", "TRX01", "Stasiun", 5000, 15000);

            
            pesananUser.TambahPerjalanan("Mobil", jarakPerjalanan, "10-10-2025");

            
            pesananUser.TampilInfo(jarakPerjalanan);
        }
    }
}
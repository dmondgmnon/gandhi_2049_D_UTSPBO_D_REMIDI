using System;
using System.Collections.Generic;

namespace OOPFood
{
    abstract class PesananMakanan
    {
        private string namaPemesan;
        private string nomorMeja;
        private string menuUtama;

        public int jumlahPorsi;
        public decimal total;
        public string tanggalPesan;
        public string kategoriPaket;
        public int nomor;

        public string NamaPemesan
        {
            get { return namaPemesan; }
            set { namaPemesan = value; }
        }

        public string NomorMeja
        {
            get { return nomorMeja; }
            set { nomorMeja = value; }
        }

        public string MenuUtama
        {
            get { return menuUtama; }
            set { menuUtama = value; }
        }

        public PesananMakanan(string namaPemesan, string nomorMeja, string menuUtama)
        {
            NamaPemesan = namaPemesan;
            NomorMeja = nomorMeja;
            MenuUtama = menuUtama;
        }

        public void tampilInfo()
        {
            Console.WriteLine($"Pemesan: {NamaPemesan} | Meja: {NomorMeja} | Menu: {MenuUtama}");
        }

        public abstract void hitungTotalBill();
    }

    class PaketHemat : PesananMakanan
    {
        private decimal hargaPerPorsi;

        public decimal HargaPerPorsi
        {
            get { return hargaPerPorsi; }
            set { hargaPerPorsi = value; }
        }

        public PaketHemat(string namaPemesan, string nomorMeja, string menuUtama,
                          string kategoriPaket, int nomor)
            : base(namaPemesan, nomorMeja, menuUtama)
        {
            this.kategoriPaket = kategoriPaket;
            this.nomor = nomor;
        }

        public override void hitungTotalBill()
        {
            this.total = this.jumlahPorsi * this.HargaPerPorsi;
            Console.WriteLine($"Total Bill: Rp {(int)this.total}");
        }
    }

    class PaketPrasmanan : PesananMakanan
    {
        private decimal hargaPerPorsi;
        private decimal biayaService;

        public decimal HargaPerPorsi
        {
            get { return hargaPerPorsi; }
            set { hargaPerPorsi = value; }
        }

        public decimal BiayaService
        {
            get { return biayaService; }
            set { biayaService = value; }
        }

        public PaketPrasmanan(string namaPemesan, string nomorMeja, string menuUtama,
                               string kategoriPaket, int nomor)
            : base(namaPemesan, nomorMeja, menuUtama)
        {
            this.kategoriPaket = kategoriPaket;
            this.nomor = nomor;
        }

        public override void hitungTotalBill()
        {
            this.total = (this.jumlahPorsi * this.HargaPerPorsi) + this.BiayaService;
            Console.WriteLine($"Total Bill: Rp {(int)this.total}");
        }
    }

    class RiwayatPesanan
    {
        private List<PesananMakanan> listPesanan = new List<PesananMakanan>();

        public void tambahPesanan(PesananMakanan pesanan)
        {
            listPesanan.Add(pesanan);
        }

        public void cetakRiwayat()
        {
            foreach (var p in listPesanan)
            {
                Console.WriteLine($"{p.nomor}. {p.kategoriPaket} | {p.jumlahPorsi} porsi | {p.tanggalPesan}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            PaketPrasmanan pesanan1 = new PaketPrasmanan("Rini", "M05", "Ayam Bakar", "Prasmanan", 1);
            pesanan1.jumlahPorsi = 5;
            pesanan1.HargaPerPorsi = 28000m;
            pesanan1.BiayaService = 50000m;
            pesanan1.tanggalPesan = "13-10-2025";

            PaketHemat pesanan2 = new PaketHemat("Budi", "M03", "Nasi Goreng", "Hemat", 2);
            pesanan2.jumlahPorsi = 2;
            pesanan2.HargaPerPorsi = 25000m;
            pesanan2.tanggalPesan = "13-10-2025";

            pesanan1.tampilInfo();
            pesanan1.hitungTotalBill();

            Console.WriteLine();

            pesanan2.tampilInfo();
            pesanan2.hitungTotalBill();

            Console.WriteLine();

            RiwayatPesanan riwayat = new RiwayatPesanan();
            riwayat.tambahPesanan(pesanan1);
            riwayat.tambahPesanan(pesanan2);
            riwayat.cetakRiwayat();
        }
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace TatilSitesi
{
    public class MekanYonetici
    {
        private List<Mekan> mekanlar = new List<Mekan>();

        private readonly string dosyaYolu = Path.Combine(Application.StartupPath, "Mekan.txt");

        public void Ekle(Mekan yeniMekan)
        {
            mekanlar.Add(yeniMekan);
        }

        public void Sil(int id)
        {
            mekanlar.RemoveAll(m => m.Id == id);
        }

        public List<Mekan> Listele()
        {
            return mekanlar;
        }

        public void Kaydet()
        {
            List<string> satirlar = new List<string>();

            foreach (var mekan in mekanlar)
            {
                if (mekan is Daire d)
                    satirlar.Add($"{d.Id};Daire;{d.Ad};{d.Konum};{d.KatNo};{d.KapiNo}");
                else if (mekan is Havuz h)
                    satirlar.Add($"{h.Id};Havuz;{h.Ad};{h.Konum};{h.Derinlik};{h.Uzunluk}");
                else if (mekan is Fitness f)
                    satirlar.Add($"{f.Id};Fitness;{f.Ad};{f.Konum};{f.AletSayisi};{f.KlimaVarMi}");
            }

            DosyaIslemleri.VeriYaz(dosyaYolu, satirlar);
        }

        public void Yukle()
        {
            mekanlar.Clear();

            var satirlar = DosyaIslemleri.VeriOku(dosyaYolu);

            foreach (var satir in satirlar)
            {
                try
                {
                    var parca = satir.Split(';');
                    int id = int.Parse(parca[0]);
                    string tip = parca[1];
                    string ad = parca[2];
                    string konum = parca[3];

                    if (tip == "Daire")
                    {
                        int kat = int.Parse(parca[4]);
                        int kapi = int.Parse(parca[5]);
                        mekanlar.Add(new Daire(id, ad, konum, kat, kapi));
                    }
                    else if (tip == "Havuz")
                    {
                        double derinlik = double.Parse(parca[4]);
                        double uzunluk = double.Parse(parca[5]);
                        mekanlar.Add(new Havuz(id, ad, konum, derinlik, uzunluk));
                    }
                    else if (tip == "Fitness")
                    {
                        int alet = int.Parse(parca[4]);
                        bool klima = bool.Parse(parca[5]);
                        mekanlar.Add(new Fitness(id, ad, konum, alet, klima));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Satır hatası:\n" + satir + "\n\n" + ex.Message);
                }
            }
        }
    }
}


using System;
using System.Collections.Generic;

namespace TatilSitesi
{
    public class OturanYonetici
    {
        private List<Oturan> oturanlar = new List<Oturan>();
        private const string dosyaYolu = "Data.txt";

        public void Ekle(Oturan yeni)
        {
            oturanlar.Add(yeni);
        }

        public void Sil(int id)
        {
            oturanlar.RemoveAll(o => o.Id == id);
        }

        public List<Oturan> Listele()
        {
            return oturanlar;
        }

        public void Kaydet()
        {
            List<string> satirlar = new List<string>();

            foreach (var oturan in oturanlar)
            {
                if (oturan is AileReisi a)
                    satirlar.Add($"{a.Id};AileReisi;{a.AdSoyad};{a.KimlikNo};{a.DaireId};{a.AidatOdenmisMi}");
                else if (oturan is Misafir m)
                    satirlar.Add($"{m.Id};Misafir;{m.AdSoyad};{m.KimlikNo};{m.DavetEden}");
            }

            DosyaIslemleri.VeriYaz(dosyaYolu, satirlar);
        }

        public void Yukle()
        {
            oturanlar.Clear();

            var satirlar = DosyaIslemleri.VeriOku(dosyaYolu);

            foreach (var satir in satirlar)
            {
                var parca = satir.Split(';');
                int id = int.Parse(parca[0]);
                string tip = parca[1];
                string adSoyad = parca[2];
                string kimlik = parca[3];

                if (tip == "AileReisi")
                {
                    int daireId = int.Parse(parca[4]);
                    bool odendi = bool.Parse(parca[5]);
                    oturanlar.Add(new AileReisi(id, adSoyad, kimlik, daireId, odendi));
                }
                else if (tip == "Misafir")
                {
                    string davetEden = parca[4];
                    oturanlar.Add(new Misafir(id, adSoyad, kimlik, davetEden));
                }
            }
        }
    }
}
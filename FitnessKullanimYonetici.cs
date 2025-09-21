
using System;

namespace TatilSitesi
{
    public class FitnessKullanimYonetici
    {
        private const string dosyaYolu = "Fitness.txt";
        private OdemeYonetici odemeYonetici;

        public FitnessKullanimYonetici(OdemeYonetici odemeYonetici)
        {
            this.odemeYonetici = odemeYonetici;
        }

        public void FitnessKullan(Oturan kisi)
        {
            string durum;
            string tip = kisi is AileReisi ? "AileReisi" : "Misafir";

            if (kisi is AileReisi a)
            {
                if (!odemeYonetici.BorcuVarMi(a.DaireId))
                    durum = "Kullandırıldı";
                else
                    durum = "Kullandırılmadı";
            }
            else
            {
                durum = "Kullandırıldı";
            }

            string satir = $"{kisi.AdSoyad};{tip};{durum}";

            DosyaIslemleri.VeriEkle(dosyaYolu, satir);
        }
    }
}
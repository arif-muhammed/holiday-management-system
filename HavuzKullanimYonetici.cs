
using System;

namespace TatilSitesi
{
    public class HavuzKullanimYonetici
    {
        private const string dosyaYolu = "HavuzKul.txt";
        private OdemeYonetici odemeYonetici;

        public HavuzKullanimYonetici(OdemeYonetici odemeYonetici)
        {
            this.odemeYonetici = odemeYonetici;
        }

        public void HavuzKullan(Oturan kisi)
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
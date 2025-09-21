using System;
using System.Collections.Generic;

namespace TatilSitesi
{
    public class OdemeYonetici
    {
        private List<Odeme> odemeler = new List<Odeme>();
        private const string dosyaYolu = "Odeme.txt";

        public void Ekle(Odeme odeme)
        {
            odemeler.Add(odeme);
        }

        public void Sil(int daireId, string ay)
        {
            odemeler.RemoveAll(o => o.DaireId == daireId && o.Ay == ay);
        }

        public List<Odeme> Listele()
        {
            return odemeler;
        }

        public void Kaydet()
        {
            List<string> satirlar = new List<string>();

            foreach (var o in odemeler)
            {
                satirlar.Add($"{o.DaireId};{o.Ay};{o.Tutar};{o.OdenmeDurumu}");
            }

            DosyaIslemleri.VeriYaz(dosyaYolu, satirlar);
        }

        public void Yukle()
        {
            odemeler.Clear();

            var satirlar = DosyaIslemleri.VeriOku(dosyaYolu);

            foreach (var satir in satirlar)
            {
                if (string.IsNullOrWhiteSpace(satir))
                    continue;

                var parca = satir.Split(';');

                if (parca.Length != 4)
                    continue;

                if (!int.TryParse(parca[0], out int daireId))
                    continue;

                string ay = parca[1];

                if (!decimal.TryParse(parca[2], out decimal tutar))
                    continue;

                if (!bool.TryParse(parca[3], out bool durum))
                    continue;

                odemeler.Add(new Odeme(daireId, ay, tutar, durum));
            }
        }

        public bool BorcuVarMi(int daireId)
        {
            foreach (var o in odemeler)
            {
                if (o.DaireId == daireId && !o.OdenmeDurumu)
                    return true;
            }
            return false;
        }
    }
}

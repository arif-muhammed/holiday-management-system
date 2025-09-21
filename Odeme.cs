using System;

namespace TatilSitesi
{
    public class Odeme
    {
        public int DaireId { get; set; }
        public string Ay { get; set; }
        public decimal Tutar { get; set; }
        public bool OdenmeDurumu { get; set; }

        public Odeme(int daireId, string ay, decimal tutar, bool odenmeDurumu)
        {
            DaireId = daireId;
            Ay = ay;
            Tutar = tutar;
            OdenmeDurumu = odenmeDurumu;
        }

        public string BilgiGoster()
        {
            string durum = OdenmeDurumu ? "Ödendi" : "Ödenmedi";
            return $"Daire: {DaireId}, Ay: {Ay}, Tutar: {Tutar}, Durum: {durum}";
        }
    }
}

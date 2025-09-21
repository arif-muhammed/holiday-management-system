using System;

namespace TatilSitesi
{
    public class AileReisi : Oturan
    {
        public int DaireId { get; set; }
        public bool AidatOdenmisMi { get; set; }

        public AileReisi(int id, string adSoyad, string kimlikNo, int daireId, bool aidatOdenmisMi)
            : base(id, adSoyad, kimlikNo)
        {
            DaireId = daireId;
            AidatOdenmisMi = aidatOdenmisMi;
        }

        public override string BilgiGoster()
        {
            string aidat = AidatOdenmisMi ? "Ödendi" : "Ödenmedi";
            return $"[AİLE REİSİ] {AdSoyad} - Kimlik: {KimlikNo}, Daire: {DaireId}, Aidat: {aidat}";
        }
    }
}

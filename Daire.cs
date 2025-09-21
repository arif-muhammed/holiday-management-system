using System;

namespace TatilSitesi
{
    public class Daire : Mekan
    {
        public int KatNo { get; set; }
        public int KapiNo { get; set; }

        public Daire(int id, string ad, string konum, int katNo, int kapiNo)
            : base(id, ad, konum)
        {
            KatNo = katNo;
            KapiNo = kapiNo;
        }

        public override string BilgiGoster()
        {
            return $"[DAIRE] {Ad} - Kat: {KatNo}, Kapı: {KapiNo}, Konum: {Konum}";
        }
    }
}

using System;

namespace TatilSitesi
{
    public class Fitness : Mekan
    {
        public int AletSayisi { get; set; }
        public bool KlimaVarMi { get; set; }

        public Fitness(int id, string ad, string konum, int aletSayisi, bool klimaVarMi)
            : base(id, ad, konum)
        {
            AletSayisi = aletSayisi;
            KlimaVarMi = klimaVarMi;
        }

        public override string BilgiGoster()
        {
            string klimaDurum = KlimaVarMi ? "Var" : "Yok";
            return $"[FITNESS] {Ad} - Alet: {AletSayisi}, Klima: {klimaDurum}, Konum: {Konum}";
        }
    }
}

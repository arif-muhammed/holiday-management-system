using System;

namespace TatilSitesi
{
    public class Havuz : Mekan
    {
        public double Derinlik { get; set; }
        public double Uzunluk { get; set; }

        public Havuz(int id, string ad, string konum, double derinlik, double uzunluk)
            : base(id, ad, konum)
        {
            Derinlik = derinlik;
            Uzunluk = uzunluk;
        }

        public override string BilgiGoster()
        {
            return $"[HAVUZ] {Ad} - Derinlik: {Derinlik}m, Uzunluk: {Uzunluk}m, Konum: {Konum}";
        }
    }
}

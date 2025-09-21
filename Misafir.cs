using System;

namespace TatilSitesi
{
    public class Misafir : Oturan
    {
        public string DavetEden { get; set; }

        public Misafir(int id, string adSoyad, string kimlikNo, string davetEden)
            : base(id, adSoyad, kimlikNo)
        {
            DavetEden = davetEden;
        }

        public override string BilgiGoster()
        {
            return $"[MİSAFİR] {AdSoyad} - Kimlik: {KimlikNo}, Davet Eden: {DavetEden}";
        }
    }
}

using System;

namespace TatilSitesi
{
    public abstract class Mekan
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Konum { get; set; }

        public Mekan(int id, string ad, string konum)
        {
            Id = id;
            Ad = ad;
            Konum = konum;
        }

        public abstract string BilgiGoster();
    }
}

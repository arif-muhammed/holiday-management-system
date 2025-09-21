using System;

namespace TatilSitesi
{
    public abstract class Oturan
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string KimlikNo { get; set; }

        public Oturan(int id, string adSoyad, string kimlikNo)
        {
            Id = id;
            AdSoyad = adSoyad;
            KimlikNo = kimlikNo;
        }

        public abstract string BilgiGoster();
    }
}

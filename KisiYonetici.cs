using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TatilSitesi
{
    public class KisiYonetici
    {
        private string dosyaYolu = "kisiler.txt";
        private List<Kisi> kisiler = new List<Kisi>();

        public void Yukle()
        {
            kisiler.Clear();
            if (File.Exists(dosyaYolu))
            {
                var satirlar = File.ReadAllLines(dosyaYolu);
                foreach (var satir in satirlar)
                {
                    var parca = satir.Split(';');
                    if (parca.Length == 5)
                    {
                        kisiler.Add(new Kisi
                        {
                            Id = int.Parse(parca[0]),
                            Ad = parca[1],
                            Soyad = parca[2],
                            Yas = int.Parse(parca[3]),
                            MekanId = int.Parse(parca[4])
                        });
                    }
                }
            }
        }

        public void Kaydet()
        {
            List<string> satirlar = new List<string>();
            foreach (var k in kisiler)
            {
                satirlar.Add($"{k.Id};{k.Ad};{k.Soyad};{k.Yas};{k.MekanId}");
            }

            File.WriteAllLines(dosyaYolu, satirlar);
        }

        public void Ekle(Kisi k)
        {
            kisiler.Add(k);
        }

        public void Sil(int id)
        {
            kisiler.RemoveAll(k => k.Id == id);
        }

        public List<Kisi> Listele()
        {
            return kisiler;
        }
    }
}

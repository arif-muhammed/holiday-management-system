
using System;
using System.Collections.Generic;
using System.IO;

namespace TatilSitesi
{
    public static class DosyaIslemleri
    {
        public static void VeriYaz(string dosyaYolu, List<string> satirlar)
        {
            try
            {
                File.WriteAllLines(dosyaYolu, satirlar);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Dosyaya yazarken hata oluştu: " + ex.Message);
            }
        }

        public static List<string> VeriOku(string dosyaYolu)
        {
            try
            {
                if (File.Exists(dosyaYolu))
                {
                    return new List<string>(File.ReadAllLines(dosyaYolu));
                }
                else
                {
                    Console.WriteLine("Dosya bulunamadı: " + dosyaYolu);
                    return new List<string>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Dosyadan okuma hatası: " + ex.Message);
                return new List<string>();
            }
        }

        public static void VeriEkle(string dosyaYolu, string satir)
        {
            try
            {
                File.AppendAllText(dosyaYolu, satir + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Dosyaya ekleme hatası: " + ex.Message);
            }
        }
    }
}
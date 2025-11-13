using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int pilihanUtama, pilihanSub;

            do
            {
                Console.Clear();
                Console.WriteLine("===== MENU UTAMA =====");
                Console.WriteLine("1. Menu A");
                Console.WriteLine("2. Menu B");
                Console.WriteLine("3. Menu C");
                Console.WriteLine("4. Menu D");
                Console.WriteLine("5. Menu E");
                Console.WriteLine("0. Keluar");
                Console.Write("Pilih menu (0-5): ");
                pilihanUtama = int.Parse(Console.ReadLine());

                Console.Clear();

                switch (pilihanUtama)
                {
                    case 1:
                        TampilkanSubMenu("Menu A");
                        break;
                    case 2:
                        TampilkanSubMenu("Menu B");
                        break;
                    case 3:
                        TampilkanSubMenu("Menu C");
                        break;
                    case 4:
                        TampilkanSubMenu("Menu D");
                        break;
                    case 5:
                        TampilkanSubMenu("Menu E");
                        break;
                    case 0:
                        Console.WriteLine("Terima kasih telah menggunakan program ini!");
                        break;
                    default:
                        Console.WriteLine("Pilihan tidak valid!");
                        break;
                }

                if (pilihanUtama != 0)
                {
                    Console.WriteLine("\nTekan Enter untuk kembali ke menu utama...");
                    Console.ReadLine();
                }

            } while (pilihanUtama != 0);
        }

        static void TampilkanSubMenu(string namaMenu)
        {
            Console.WriteLine($"===== {namaMenu} =====");
            Console.WriteLine("1. Submenu 1");
            Console.WriteLine("2. Submenu 2");
            Console.WriteLine("3. Submenu 3");
            Console.WriteLine("4. Submenu 4");
            Console.WriteLine("5. Submenu 5");
            Console.Write("Pilih submenu (1-5): ");

            int pilihanSub = int.Parse(Console.ReadLine());
            Console.Clear();

            switch (pilihanSub)
            {
                case 1:
                    Console.WriteLine($"Kamu memilih {namaMenu} - Submenu 1");
                    break;
                case 2:
                    Console.WriteLine($"Kamu memilih {namaMenu} - Submenu 2");
                    break;
                case 3:
                    Console.WriteLine($"Kamu memilih {namaMenu} - Submenu 3");
                    break;
                case 4:
                    Console.WriteLine($"Kamu memilih {namaMenu} - Submenu 4");
                    break;
                case 5:
                    Console.WriteLine($"Kamu memilih {namaMenu} - Submenu 5");
                    break;
                default:
                    Console.WriteLine("Pilihan submenu tidak valid!");
                    break;
            }
        }
    }
}

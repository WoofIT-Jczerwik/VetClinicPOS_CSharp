using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VetClinicPOS
{
    public class PosSystem
    {
        private readonly List<(string ServiceName, decimal Price)> _cart = new List<(string, decimal)>();
        private readonly Animal _patient;

        public PosSystem(Animal patient)
        {
            _patient = patient ?? throw new ArgumentNullException(nameof(patient));
        }

        // Dodawanie usługi do rachunku
        public void AddService(string serviceName, decimal price)
        {
            if (price < 0) return;
            _cart.Add((serviceName, price));
            Console.WriteLine($"Dodano usługę: {serviceName} ({price:C2})");
        }

        // Obliczanie sumy końcowej
        public decimal CalculateTotal()
        {
            decimal total = 0;
            foreach (var item in _cart)
            {
                total += item.Price;
            }
            return total;
        }

        // Drukowanie paragonu na ekranie
        public void PrintReceipt()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("       PARAGON - KLINIKA WETERYNARYJNA  ");
            Console.WriteLine("========================================");
            Console.WriteLine($" Data: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($" Pacjent: {_patient.Name} ({_patient.Species})");
            Console.WriteLine($" Właściciel: {_patient.OwnerName}");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine(" Wykonane usługi:");

            if (_cart.Count == 0)
            {
                Console.WriteLine("   Brak zarejestrowanych usług.");
            }
            else
            {
                foreach (var item in _cart)
                {
                    // Formatowanie wyrównane do prawej dla cen
                    Console.WriteLine($" - {item.ServiceName,-25} {item.Price,10:C2}");
                }
            }

            Console.WriteLine("----------------------------------------");
            decimal total = CalculateTotal();
            Console.WriteLine($" SUMA DO ZAPŁATY: {total,21:C2}");
            Console.WriteLine("========================================");
            Console.WriteLine("        Dziękujemy za wizytę!           ");
            Console.WriteLine("========================================");
            Console.WriteLine("\nNaciśnij dowolny klawisz, aby wrócić do menu...");
            Console.ReadKey();
        }
    }
}

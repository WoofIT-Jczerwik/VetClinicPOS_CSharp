namespace VetClinicPOS
{
    internal class Program
    {
        private static readonly List<Animal> Patients = new List<Animal>();
        static void Main(string[] args)
        {
            // Przykładowe dane na start
            Patients.Add(new Dog("Burek", 5, "Jan Kowalski", "Owczarek"));
            Patients.Add(new Cat("Mizia", 3, "Anna Nowak", true));

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== SYSTEM POS KLINIKI WETERYNARYJNEJ ===");
                Console.WriteLine("1. Wyświetl listę pacjentów");
                Console.WriteLine("2. Dodaj nowego pacjenta");
                Console.WriteLine("3. Rozpocznij wizytę i wystaw paragon");
                Console.WriteLine("4. Wyjście");
                Console.Write("Wybierz opcję: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        ShowPatients();
                        break;
                    case "2":
                        AddNewPatient();
                        break;
                    case "3":
                        StartVisit();
                        break;
                    case "4":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Niepoprawny wybór. Naciśnij enter...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private static void ShowPatients()
        {
            Console.Clear();
            Console.WriteLine("=== LISTA PACJENTÓW ===");
            if (Patients.Count == 0)
            {
                Console.WriteLine("Brak pacjentów w bazie.");
            }
            else
            {
                for (int i = 0; i < Patients.Count; i++)
                {
                    Console.Write($"{i + 1}. ");
                    Patients[i].DisplayInfo();
                }
            }
            Console.WriteLine("\nNaciśnij dowolny klawisz, aby wrócić...");
            Console.ReadKey();
        }

        private static void AddNewPatient()
        {
            Console.Clear();
            Console.WriteLine("=== DODAWANIE NOWEGO PACJENTA ===");
            Console.WriteLine("Wybierz gatunek:");
            Console.WriteLine("1. Pies\n2. Kot\n3. Ptak");
            Console.Write("Wybór: ");
            string type = Console.ReadLine();

            Console.Write("Imię zwierzęcia: ");
            string name = Console.ReadLine();

            Console.Write("Wiek: ");
            int.TryParse(Console.ReadLine(), out int age);

            Console.Write("Imię i nazwisko właściciela: ");
            string owner = Console.ReadLine();

            switch (type)
            {
                case "1":
                    Console.Write("Rasa psa: ");
                    string breed = Console.ReadLine();
                    Patients.Add(new Dog(name, age, owner, breed));
                    break;
                case "2":
                    Console.Write("Czy kot jest niewychodzący? (t/n): ");
                    bool isIndoor = Console.ReadLine()?.ToLower() == "t";
                    Patients.Add(new Cat(name, age, owner, isIndoor));
                    break;
                case "3":
                    Console.Write("Kolor piór: ");
                    string color = Console.ReadLine();
                    Patients.Add(new Bird(name, age, owner, color));
                    break;
                default:
                    Console.WriteLine("Nieznany gatunek. Anulowano.");
                    Console.ReadKey();
                    return;
            }

            Console.WriteLine("Pomyślnie dodano pacjenta! Naciśnij enter...");
            Console.ReadKey();
        }

        private static void StartVisit()
        {
            Console.Clear();
            Console.WriteLine("=== ROZPOCZĘCIE WIZYTY ===");
            if (Patients.Count == 0)
            {
                Console.WriteLine("Brak pacjentów w bazie. Dodaj pacjenta przed wizytą.");
                Console.ReadKey();
                return;
            }

            // Wybór pacjenta
            for (int i = 0; i < Patients.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Patients[i].Name} ({Patients[i].Species}) - {Patients[i].OwnerName}");
            }
            Console.Write("Wybierz numer pacjenta: ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > Patients.Count)
            {
                Console.WriteLine("Nieprawidłowy numer.");
                Console.ReadKey();
                return;
            }

            Animal selectedPatient = Patients[index - 1];
            PosSystem pos = new PosSystem(selectedPatient);

            // Menu dodawania usług
            bool billing = true;
            while (billing)
            {
                Console.Clear();
                Console.WriteLine($"=== KOSZYK USŁUG DLA: {selectedPatient.Name} ===");
                Console.WriteLine("1. Konsultacja weterynaryjna (100,00 zł)");
                Console.WriteLine("2. Szczepienie (60,00 zł)");
                Console.WriteLine("3. Operacja/Zabieg chirurgiczny (450,00 zł)");
                Console.WriteLine("4. Wpisz własną usługę");
                Console.WriteLine("5. Zakończ i drukuj paragon");
                Console.Write("Wybierz opcję: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        pos.AddService("Konsultacja lekarska", 100.00m);
                        break;
                    case "2":
                        pos.AddService("Szczepienie", 60.00m);
                        break;
                    case "3":
                        pos.AddService("Zabieg chirurgiczny", 450.00m);
                        break;
                    case "4":
                        Console.Write("Nazwa usługi: ");
                        string name = Console.ReadLine();
                        Console.Write("Cena usługi (zł): ");
                        decimal.TryParse(Console.ReadLine(), out decimal price);
                        pos.AddService(name, price);
                        break;
                    case "5":
                        billing = false;
                        pos.PrintReceipt();
                        break;
                }

                if (billing)
                {
                    Console.WriteLine("\nNaciśnij enter aby kontynuować...");
                    Console.ReadKey();
                }
            }
        }
    }
}

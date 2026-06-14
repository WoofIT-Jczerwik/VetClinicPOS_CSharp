using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VetClinicPOS
{
    public class Dog : Animal
    {
        public string Breed { get; set; }
        public override string Species => "Pies";

        public Dog(string name, int age, string ownerName, string breed)
            : base(name, age, ownerName)
        {
            Breed = breed;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[{Species}] Imię: {Name}, Rasa: {Breed}, Wiek: {Age} lat(a), Właściciel: {OwnerName}");
        }
    }
}

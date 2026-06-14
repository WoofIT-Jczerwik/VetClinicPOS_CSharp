using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VetClinicPOS
{
    public abstract class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string OwnerName { get; set; }
        public abstract string Species { get; }

        protected Animal(string name, int age, string ownerName)
        {
            Name = name;
            Age = age;
            OwnerName = ownerName;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"[{Species}] Imię: {Name}, Wiek: {Age} lat(a), Właściciel: {OwnerName}");
        }
    }
}

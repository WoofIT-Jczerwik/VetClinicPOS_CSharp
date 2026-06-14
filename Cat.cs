using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VetClinicPOS
{
    public class Cat : Animal
    {
        public bool IsIndoor { get; set; }
        public override string Species => "Kot";

        public Cat(string name, int age, string ownerName, bool isIndoor)
            : base(name, age, ownerName)
        {
            IsIndoor = isIndoor;
        }

        public override void DisplayInfo()
        {
            string type = IsIndoor ? "Niewychodzący" : "Wychodzący";
            Console.WriteLine($"[{Species}] Imię: {Name}, Typ: {type}, Wiek: {Age} lat(a), Właściciel: {OwnerName}");
        }
    }
}

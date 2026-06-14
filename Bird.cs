using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VetClinicPOS
{
    public class Bird : Animal
    {
        public string FeatherColor { get; set; }
        public override string Species => "Ptak";

        public Bird(string name, int age, string ownerName, string featherColor)
            : base(name, age, ownerName)
        {
            FeatherColor = featherColor;
        }
    }
}

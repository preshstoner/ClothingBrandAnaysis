using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClothingClassWork;

namespace ClothingClassWork
{
    class ClimateControl : Clothing
    {
        public override void Sales()
        {
            Console.WriteLine("\nSales Category (Climate Control): ");
            Console.WriteLine("A: Canada, Norway, Iceland");
            Console.WriteLine("B: Germany, UK");
            Console.WriteLine("C: Spain, Italy"); 
        }

        public override void Materials()
        {
            Console.WriteLine("\nMaterials for Climate Control Garments: ");
            Console.WriteLine("Heated Clothing, Wind Resistance Upper Clothing, Wool (different thickness)"); 
        }

        public override void CommonWear()
        {
            Console.WriteLine("\nCommon Wear for Climate Control Garments: ");
            Console.WriteLine("Winter Jackets, Thermal Underwear, Woolen Sweaters");
        }
    }
}

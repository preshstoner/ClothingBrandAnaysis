using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClothingClassWork;

namespace ClothingClassWork
{
    class TrendSetting : Clothing
    {
        public override void Sales()
        {
            Console.WriteLine("/nSale Category (Trend Settings Garments: ");
            Console.WriteLine("A: Lagos, Abuja, Delta");
            Console.WriteLine("B: Ibadan, Kaduna");
            Console.WriteLine("C: Ilorin, Edo");
        }

        public override void Materials()
        {
            Console.WriteLine("\nMaterials for Trend Settings Garments: ");
            Console.WriteLine("Cotton Polyester, Rayon, Linen, Satin, Georgette, Moss Crepe, Net, Lace, Jacquard Velvet"); 
        }

        public override void CommonWear()
        {
            Console.WriteLine("\nCommon Wear for Trend Settings Garments: ");
            Console.WriteLine("Skirts, Dresses, Tops, Shirts, Jackets, Blouses");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClothingClassWork;

namespace ClothingClassWork
{
    class Sports : Clothing
    {
        public override void Sales()
        {
            Console.WriteLine("\nSales Category (Sports Wear):");
            Console.WriteLine("A: USA, UK");
            Console.WriteLine("B: South African, India");
            Console.WriteLine("C: Kenya, Nigeria"); 
        }

        public override void Materials()
        {
            Console.WriteLine("\nMaterials for Sports Wear Garments:");
            Console.WriteLine("Viscose Cotton, Flax, Wool, Hemp, Ramie, Silk, Lyocell");
        }

        public override void CommonWear()
        {
            Console.WriteLine("\nCommon Wears:");
            Console.WriteLine("Sports Shorts, Sweatshirts, Tracksuits, Jerseys"); 
        }
    }
}

using System; 
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClothingClassWork
{
    class Program
    {
        static void Main(string[] args)
        {
            Clothing trend = new TrendSetting();
            Clothing climate = new ClimateControl();
            Clothing sports = new Sports();

            Console.WriteLine("====================== BLUEPRINT GARMENT REPORT ======================");

            Console.WriteLine("TREND SETTINGS GARMENTS");
            trend.Sales();
            trend.Materials();
            trend.CommonWear();

            Console.WriteLine("\n-----------------------------------------------------");

            Console.WriteLine("\nCLIMATE CONTROL GARMENTS");
            climate.Sales();
            climate.Materials(); 
            climate.CommonWear();

            Console.WriteLine("\n--------------------------------------------------------");

            Console.WriteLine("\nSPORTS GARMENTS");
            sports.Sales();
            sports.Materials(); 
            sports.CommonWear();    

            Console.WriteLine("\n===============================================================");
        }
    }
}

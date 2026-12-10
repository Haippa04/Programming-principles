namespace Hoofdstuk_7
{
    internal class Program
    {
        static int Kwadraat(int getal)
        {
            double wortel = Math.Sqrt((double)getal);
            int kwadraat = (int)wortel;
            return kwadraat;
        }

        static double BerekenStraal(double diameter)
        {
            double straal = diameter / 2;
            return straal;
        }

        static double BerekenOmtrek(double diameter)
        {
            double omtrek = diameter * Math.PI;
            return omtrek;
        }

        static double BerekenOppervlakte(double diameter)
        {
            double oppervlakte = Math.PI * Math.Pow(diameter, 2);
            return oppervlakte;
        }

        static int Grootste(int getal1, int getal2)
        {
            int grootsteGetal = Math.Max(getal1, getal2);
            return grootsteGetal;
        }

        static bool IsEven(int getal)
        {
            int deelbaarDoor2 = getal % 2;
            if (deelbaarDoor2 == 0)
            {
                return true;
            }
            else return false;
        }

        static void ToonOnevenNummers(int tot)
        {
            int getal = 1;
            while (getal <= tot)
            {
                Console.WriteLine(getal);
                getal += 2;
            }
        }


        static void Main(string[] args)
        {
            //Console.WriteLine("geef een getal in: ");
            //int getal = int.Parse(Console.ReadLine());
            //Console.WriteLine($"straal is: {BerekenStraal(getal)}\nOmtrek is: {BerekenOmtrek(getal)}\nOppervlakte is: {BerekenOppervlakte(getal)}");
            //Console.WriteLine("geef een getal in: ");
            int tot = int.Parse(Console.ReadLine());
            ToonOnevenNummers(tot);
        }
    }
}

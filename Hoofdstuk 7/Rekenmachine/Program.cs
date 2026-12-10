namespace Rekenmachine
{
    internal class Program
    {
        static double TelOp(double getal1, double getal2)
        {
            double optel = getal1 + getal2;
            return optel;
        }

        static double TrekAf(double getal1, double getal2)
        {
            double aftrek = getal1 - getal2;
            return aftrek;
        }


        static double Vermenigvuldig(double getal1, double getal2)
        {
            double Vermenigvuldiging = getal1 * getal2;
            return Vermenigvuldiging;
        }


        static double Deel(double getal1, double getal2)
        {
            double Deel = getal1 / getal2;
            return Deel;
        }

        static void Main(string[] args)
        {
            string keuzen = "";
            do
            {
                Console.WriteLine("Kies een bewerking (+, -, *, / of q om te stoppen):");
                keuzen = Console.ReadLine();
                Console.WriteLine("Eerste getal");
                int getal1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Tweede getal");
                int getal2 = int.Parse(Console.ReadLine());

                if ( keuzen == "+")
                {
                    Console.WriteLine(TelOp(getal1, getal2));
                }

                else if (keuzen == "-")
                {
                    Console.WriteLine(TrekAf(getal1, getal2));
                }

                else if (keuzen == "*")
                {
                    Console.WriteLine(Vermenigvuldig(getal1, getal2));
                }

                else if (keuzen == "/")
                {
                    Console.WriteLine(Deel(getal1, getal2));
                }

                else
                {
                    Console.WriteLine("onbekende syntax");
                }

            }
            while ((keuzen != "q"));
        }
    }
}

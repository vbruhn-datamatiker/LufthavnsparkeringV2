namespace LufthavnsparkeringV2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Lufthavnsparkering");
            Console.WriteLine("Har du en gyldig parkeringslicens? Angiv ja/nej eller om du er medarbejder");

            bool parkLicense = false;

            string userInput = Console.ReadLine();

            if (userInput == "ja")
            {
                Console.WriteLine("Er din tilladelse aktiv?");
                Console.WriteLine("Angiv tidspunkt i heltime (0-24: ");
                int time = int.Parse(Console.ReadLine());

                if (time > 8 && time < 18) 
                {
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.WriteLine("Parkering tilladt");
                    Console.ResetColor();
                } else
                    {
                        Console.BackgroundColor = ConsoleColor.Red;
                        Console.WriteLine("Klokken er ikke inden for det gyldige parkeringsrum. Parkering ikke tilladt");
                        Console.ResetColor();
                    }
            
            } else if (userInput == "medarbejder")
                {
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.WriteLine("Du er medarbejder og har derfor altid P-tilladelse");
                    Console.ResetColor();
                }

            else if (userInput == "nej")
            {
                parkLicense = false;
                Console.BackgroundColor = ConsoleColor.Red;
                Console.WriteLine("Parkering ikke tilladt");
                Console.ResetColor();
            }
        }
    }
}

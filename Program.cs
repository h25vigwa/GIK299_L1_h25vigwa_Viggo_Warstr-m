namespace GIK299_L1_h25vigwa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Deklaration av variabler.
            double T;
            double V;
            double WCT = 0;

            // Booleansk loop för att kontrollera körningen av programmet.
            bool running = true;

            while (running)
            {
                // Snygg huvudmeny med inledande titel.
                Console.WriteLine("===== WINDCHILL-KALKYLATOR =====");
                Console.WriteLine("1. Beräkna windchill-temperatur");
                Console.WriteLine("2. Avsluta");
                Console.WriteLine("Välj ett alternativ (1 eller 2): ");

                string menuChoice = Console.ReadLine() ?? "";

                // Kör koden om använder skrev in 1.
                switch (menuChoice)
                {
                    case "1":
                        {
                            Console.WriteLine("--- WINDCHILL-BERÄKNING ---");

                            // Ge 2 alternativ för enheter.
                            Console.WriteLine("Välj enhet för vindhastighet:");
                            Console.WriteLine("1. km/h");
                            Console.WriteLine("2. m/s");

                            string unitChoice;

                            // Upprepa tills giltig enhet väljs.
                            do
                            {
                                Console.Write("Välj enhet (1 eller 2): ");
                                unitChoice = Console.ReadLine() ?? "";

                                if (unitChoice != "1" && unitChoice != "2")
                                {
                                    Console.WriteLine("Ogiltigt val. Försök igen.");
                                }

                            } while (unitChoice != "1" && unitChoice != "2");

                            // Läser av vindhastigheten och ser till att den är giltig.
                            do
                            {
                                if (unitChoice == "1")
                                {
                                    V = ReadNumber("\nAnge vindhastighet i km/h: ");
                                }
                                else
                                {
                                    V = ReadNumber("\nAnge vindhastighet i m/s: ");
                                }

                                if (V < 0)
                                {
                                    Console.WriteLine("Vindhastigheten får inte vara negativ.");
                                }

                            } while (V < 0);

                            // Eventuellt konvertera enheter.
                            if (unitChoice == "2")
                            {
                                V = V * 3.6;
                            }

                            // Tar in temperatur i Celsius.
                            T = ReadNumber("\nAnge temperatur i Celsius: ");

                            // Beräknar windchill-temperaturen.
                            WCT = 13.12 + 0.6215 * T
                                  - 11.37 * Math.Pow(V, 0.16)
                                  + 0.3965 * T * Math.Pow(V, 0.16);

                            // Ger resultatet av beräkningen med en decimal.
                            Console.WriteLine("\n===== RESULTAT =====");
                            Console.WriteLine("Windchill-temperaturen är "
                                              + WCT.ToString("F1") + " grader Celsius.");

                            // Ger kategorier till diverse windchill-temperaturer.
                            if (WCT > -25)
                            {
                                Console.WriteLine("Det är kallt");
                            }
                            else if (WCT >= -35)
                            {
                                Console.WriteLine("Det är mycket kallt");
                            }
                            else if (WCT >= -60)
                            {
                                Console.WriteLine("Risk för frostskada");
                            }
                            else
                            {
                                Console.WriteLine("Stor risk för frostskada.");
                            }

                            Console.WriteLine("\nBeräkning avklarad.");
                            break;
                        }

                    case "2":
                        {
                            // Sätt running till false för att avsluta loopen.
                            Console.WriteLine("\nAvslutar windchill-kalkylator.");
                            running = false;
                            break;
                        }

                    default:
                        {
                            // Ifall användaren väljer ogiltigt i menyn.
                            Console.WriteLine("\nOgiltigt menyalternativ. Försök igen.");
                            break;
                        }
                }
            }
        }

        // Läser ett decimalnummer och upprepar tills man ger ett giltigt nummer.
        // Tar emot både komman och punkter.
        static double ReadNumber(string message)
        {
            double number;

            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine() ?? "";

                // Normaliserar decimaltecknen för att undvika onödiga errors.
                input = input.Trim().Replace(',', '.');

                // TryParse konverterar string-input till en double, och till skillnad från
                // Convert.ToDouble är det mindre sannolikt att programmet avslutas på en
                //exception som t.ex "Hej".
                if (double.TryParse(input,
                    out number)
                    && !double.IsNaN(number)
                    && !double.IsInfinity(number))
                {
                    return number;
                }

                Console.WriteLine("Ogiltig siffra. Ange ett giltigt siffervärde.");
            }
        }
    }
}
using System.Text.RegularExpressions;

namespace ELIZA
{
    internal class Program
    {

        class Eliza
        {
            // Dictionary som innehåller regler:
            // Nyckel = vad användaren skriver
            // Värde = lista med möjliga svar
            static Dictionary<string, string[]> rules = new Dictionary<string, string[]>()
    {
        // Om användaren skriver "jag känner ..."
        { "jag känner (.*)", new string[] {
            "Varför känner du {0}?",
            "Tror du det är normalt att känna {0}?",
            "Hur länge har du känt {0}?"
        }},

        // Om användaren skriver "jag är ..."
        { "jag är (.*)", new string[] {
            "Hur länge har du varit {0}?",
            "Varför är du {0}?",
            "Hur känns det att vara {0}?"
        }},

        // Om användaren skriver "jag vill ..."
        { "jag vill (.*)", new string[] {
            "Varför vill du {0}?",
            "Vad skulle det betyda om du fick {0}?",
            "Vad hindrar dig från att få {0}?"
        }},

        // Enkel hälsning
        { "hej", new string[] {
            "Hej! Hur mår du idag?",
            "Hej där! Vad vill du prata om?"
        }},

        // Matchar ALLT som inte fångas ovan.
        { ".*", new string[] {
            "Berätta mer.",
            "Jag förstår. Fortsätt.",
            "Varför säger du så?",
            "Hur får det dig att känna?"
        }}
    };

            static void Main()
            {
                // Start
                Console.WriteLine("ELIZA: Hej! Jag är din terapeut. Skriv 'hejdå' för att avsluta.");

                // Oändlig loop för konversation
                while (true)
                {
                    Console.Write("Du: ");

                    // Läs användarens input och gör den till gemener för lättare matchning
                    string input = Console.ReadLine().ToLower();

                    // Avsluta programmet om användaren skriver "hejdå"
                    if (input == "hejdå")
                        break;

                    // Generera och skriv ut svar
                    Console.WriteLine("ELIZA: " + GetResponse(input));
                }
            }

            static string GetResponse(string input)
            {
                // Gå igenom alla regler i ordning
                foreach (var rule in rules)
                {
                    // Försök matcha användarens input mot regex-mönstret
                    Match match = Regex.Match(input, rule.Key);

                    // Om vi får en träff
                    if (match.Success)
                    {
                        string[] responses = rule.Value;

                        // Skapa slumpgenerator
                        Random rand = new Random();

                        // Välj ett slumpmässigt svar
                        string response = responses[rand.Next(responses.Length)];

                        // Om regex fångade en grupp (t.ex. text efter "jag känner")
                        if (match.Groups.Count > 1)
                        {
                            // Sätt in den fångade texten i svaret ({0})
                            return string.Format(response, match.Groups[1].Value);
                        }

                        // Om ingen grupp fångades, returnera svaret direkt
                        return response;
                    }
                }

                // Om inget matchar 
                return "Jag är inte säker på att jag förstår vad du menar.";
            }
        }

    }
}

using System.Text;

namespace ClashOfProdigies
{
public class RandomStringGenerator
    {
        private static Random random = new Random();

        public static string GenerateRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            StringBuilder stringBuilder = new StringBuilder(length);

            for (int i = 0; i < length; i++)
            {
                int index = random.Next(chars.Length);
                stringBuilder.Append(chars[index]);
            }

            return stringBuilder.ToString();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Admin odin = new Admin("Odin");
            odin.CreateCompetition("Clash of Prodigies", "Short decription", 1.0);
            Manager loki = new Manager("Loki"); Manager thor = new Manager("Thor");
            Captain me = new Captain("Ben", "Chelsea");
            loki.CreateEvent("House of Odin", "Event managed by Loki", "league");
            thor.CreateEvent("House of Thor", "Event managed by Thor", "tournament");
            me.JoinEvent(loki, "House of Odin");
            me.JoinEvent(thor, "House of Thor");
            for (int i = 1; i <= 19; i++)
            {
                Captain tempCaptain = new Captain();
                for (int j = 1; j < 5; j++)
                {
                    Player tempPlayer = new Player();
                    tempCaptain.BuyPlayer(tempPlayer);
                }
                tempCaptain.JoinEvent(loki, "House of Odin");
            }
            for (int i = 1; i <= 7; i++)
            {
                Captain tempCaptain = new Captain();
                for (int j = 1; j < 5; j++)
                {
                    Player tempPlayer = new Player();
                    tempCaptain.BuyPlayer(tempPlayer);
                }
                tempCaptain.JoinEvent(thor, "House of Thor");
            }
            odin.AddEvent("Clash of Prodigies", 1.0, loki, "House of Odin");
            odin.AddEvent("Clash of Prodigies", 1.0, thor, "House of Thor");
            odin.StartCompetition("Clash of Prodigies", 1.0);
            loki.PlayRoundOfEvent("House of Odin"); loki.DisplayEventInformation("House of Odin", "round 1");
            loki.PlayRoundOfEvent("House of Odin"); loki.DisplayEventInformation("House of Odin", "round 2");
            thor.PlayRoundOfEvent("House of Thor"); thor.DisplayEventInformation("House of Thor", "round 1");
            thor.PlayRoundOfEvent("House of Thor"); thor.DisplayEventInformation("House of Thor", "round 2");
            loki.DisplayEventInformation("House of Odin", "top-performers");
            loki.DisplayEventInformation("House of Odin", "standings");
            thor.DisplayEventInformation("House of Thor", "top-performers");
            thor.DisplayEventInformation("House of Thor", "standings");
            odin.EndCompetition("Clash of Prodigies", 1.0);
            odin.DisplayCompetitionInfo("Clash of Prodigies", 1.0, "summary");
        }
    }
}

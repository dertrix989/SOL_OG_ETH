namespace CREATION_BOTS;

using OG_ETH;
internal class Program
{

        static void Main(string[] args)
        {
            Console.WriteLine("BOT DEMARRE");

            GESTION_RESEAU.Initialisation();

            Random generateur = new Random();
            List<JOUEUR_DTO> bots = new List<JOUEUR_DTO>();

            for (int i = 0; i < 10; i++)
            {
                bots.Add(new JOUEUR_DTO
                {
                    Id = (ulong)generateur.NextInt64(),
                    x = generateur.Next(-15, 16),
                    y = generateur.Next(-15, 16)
                });
            }

            while (true)
            {
                foreach (var bot in bots)
                {

                    GESTION_RESEAU.Send(bot);
                    Console.WriteLine($"envoyé {bot.Id}");
                }

                Thread.Sleep(100);
            }
        }
    
}

namespace CREATION_BOTS;

using OG_ETH;
internal class Program
{

        static void Main(string[] args)
        {
            Console.WriteLine("BOT DEMARRE");

            GESTION_RESEAU.Initialisation();

            Random generateur = new Random();
            List<JOUEUR_DISTANT> bots = new List<JOUEUR_DISTANT>();

            for (int i = 0; i < 10; i++)
            {
            bots.Add(new JOUEUR_DISTANT
            {
                Id = (ulong)generateur.NextInt64(),
                x = generateur.Next(-15, 16),
                y = generateur.Next(-10, 10),
                R = generateur.NextDouble() % 1,
                G = generateur.NextDouble() % 1,
                B = generateur.NextDouble() % 1,

            });

            }

            var vx = generateur.NextDouble();
            var vy = generateur.NextDouble();
        
            while (true)
            {
                foreach (var bot in bots)
                {
                    bot.To_DTO(out JOUEUR_DTO Joueur_Dto);

                    GESTION_RESEAU.Send(Joueur_Dto);
           

                Console.WriteLine($"envoyé {bot.Id}");
                }

            }
        }
    
}

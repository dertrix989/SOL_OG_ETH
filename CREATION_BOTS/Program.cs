namespace CREATION_BOTS;

using OG_ETH;

internal class Program
{
    static double[] Vx = new double[10];
    static double[] Vy = new double[10];

    static List<JOUEUR_DISTANT> Bots = new List<JOUEUR_DISTANT>();

    public static void Deplace_Toi(int index)
    {
        Bots[index].x += Vx[index];
        Bots[index].y += Vy[index];


        if (Bots[index].x > 15)
        {
            Vx[index] = -Vx[index];
        }

        if (Bots[index].x < -15)
        {
            Vx[index] = -Vx[index];
        }

        if (Bots[index].y > 10)
        {
            Vy[index] = -Vy[index];
        }

        if (Bots[index].y < -10)
        {
            Vy[index] = -Vy[index];
        }

    }


    static void Main(string[] args)
    {
        GESTION_RESEAU.Initialisation();

        Random Generateur = new Random();

        for(int index = 0; index < 10; index++)
        {
            Bots.Add(
                new JOUEUR_DISTANT()
                {

                    Id = (ulong)Generateur.NextInt64(),

                    x = Generateur.Next(-15, 16),
                    y = Generateur.Next(-10, 11),
                    R = Generateur.NextDouble(),
                    G = Generateur.NextDouble(),
                    B = Generateur.NextDouble()

                }
                );
        }

        for (int index = 0; index < 10; index++)
        {
            Vx[index] = (Generateur.NextDouble() * 0.3) + 0.05;
            Vy[index] = (Generateur.NextDouble() * 0.3) + 0.05;
        }


        while (true)
        {
            for (int index = 0; index < Bots.Count; index++)
            {
                Deplace_Toi(index);

                Bots[index].To_DTO(out JOUEUR_DTO Bot_Dto);

                GESTION_RESEAU.Send(Bot_Dto);
            }
        }

    }






}

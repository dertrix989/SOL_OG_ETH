using JLV.LibNet.Core;
using OpenGLDotNet;
using SharpPcap;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;



namespace OG_ETH;

public static class GESTION_RESEAU
{
    static ILiveDevice Ma_Carte;
    static public ulong Adresse_Mac;
    static TRAME_ETHERNET Trame_Emission;


    public static void Initialisation()
    {
        var Les_Cartes = CaptureDeviceList.New();
        Ma_Carte = Les_Cartes[3];

        var Mon_Adresse = Ma_Carte.MacAddress.GetAddressBytes();


       Adresse_Mac =
        ((ulong)Mon_Adresse[5]) |
        ((ulong)Mon_Adresse[4] << 8) |
        ((ulong)Mon_Adresse[3] << 16) |
        ((ulong)Mon_Adresse[2] << 24) |
        ((ulong)Mon_Adresse[1] << 32) |
        ((ulong)Mon_Adresse[0] << 40);

        Trame_Emission.Header.Destination_Address = ADRESSE_MAC.Broadcast;
        Trame_Emission.Header.Source_Address = ADRESSE_MAC.Create(Mon_Adresse[0], Mon_Adresse[1], Mon_Adresse[2], 
        Mon_Adresse[3], Mon_Adresse[4], Mon_Adresse[5]);

        Trame_Emission.Header.Protocol_Code = 0x9090;

        Ma_Carte.Open(DeviceModes.MaxResponsiveness);

        Ma_Carte.OnPacketArrival += On_Reception;

        Ma_Carte.StartCapture();



    }

    private static void On_Reception(object sender, PacketCapture P_paquet)
    {   
        if (P_paquet.Data[12] == 0x90 && P_paquet.Data[13] == 0x90)
        {
            Console.WriteLine("Reception");

            JOUEUR_DTO Le_Dto_Recu;

            JLV.LibNet.Core.OUTILS.Copier_Array_Vers_Objet(P_paquet.Data, 14, out Le_Dto_Recu);

            if (Le_Dto_Recu.Id != JOUEUR_PRINCIPAL.Id)
            {
                STOCKAGE_JOUEURS.Mise_A_Jour(Le_Dto_Recu);

            }

        }
    }

    public static void Send(JOUEUR_DTO P_Joueur)
    {
        Trame_Emission.Data.FromStruct(in P_Joueur, 0);

        Ma_Carte.SendPacket(Trame_Emission.ToArray(), Trame_Emission.Taille);

        JLV.LibNet.Core.OUTILS.Afficher_Dump(Trame_Emission.ToArray());

    }
}
public static class STOCKAGE_JOUEURS
{
    static ConcurrentDictionary<ulong ,JOUEUR_DISTANT> Stock_Joueurs = new ConcurrentDictionary<ulong, JOUEUR_DISTANT>();

    static public void Affiche_Toi()
    {
        foreach (var element in Stock_Joueurs)
        {
            element.Value.Affiche_Toi();
            
        }
    }

    static public void Mise_A_Jour(in JOUEUR_DTO P_Dto)
    {
        JOUEUR_DISTANT Le_Joueur;
        bool Joueur_Trouve = Stock_Joueurs.TryGetValue(P_Dto.Id, out Le_Joueur);

        if (Joueur_Trouve)
        {
            Le_Joueur.From_Dto(in P_Dto);

        } else
        {
            Le_Joueur = new JOUEUR_DISTANT();
            Le_Joueur.From_Dto(in P_Dto);
            Stock_Joueurs[P_Dto.Id] = Le_Joueur;
            
        }
    }

    static public void Collision()
    {

        

        double x_principal = JOUEUR_PRINCIPAL.x;
        double y_principal = JOUEUR_PRINCIPAL.y;



        double rayon_boules = 1;


        foreach (var element in Stock_Joueurs)
        {
            Random Generateur = new Random();

            double x_bot = element.Value.x;
            double y_bot = element.Value.y;

            double distance_x = x_bot - x_principal;
            double distance_y = y_bot - y_principal;

            double distance_boules = Math.Sqrt(distance_x * distance_x + distance_y * distance_y);

            double distance_Max_Avant_Contact = rayon_boules + rayon_boules;

            if (distance_boules <= distance_Max_Avant_Contact)
            {
                element.Value.x = Generateur.Next(-15, 16);

                Console.WriteLine("collision");
                element.Value.y = Generateur.Next(-10, 11);
            }
        }

    }
}

partial class Program
{


    static bool Vers_Le_Haut = false;
    static bool Vers_Le_Bas = false;
    static bool Vers_La_Droite = false;
    static bool Vers_La_Gauche = false;

    static JOUEUR_DTO Joueur_Dto;

    // Vous pouvez mettre vos variables globales ici
    // Vous pouvez mettre vos fonctions (méthodes statiques) ici


    static uint Id_Texture_1; // Exemple : cet id contiendra l'identificateur d'une texture

    static double Angle_Sprite = 0; // Exemple : Cette variable contiendra l'angle de rotation d'un sprite

    //==========================================================
    // Cette fonction est invoquée qu'une seule fois avant que le moteur OpenGl travaille.
    // Elle est utile pour initialiser des éléments globaux à l'application.
    static void Initialisation_Animation()
    {
        OUTILS.Active_Reflexion(); // Remarque : Peut être desactivé pour augmenter les performances pour des GPU faibles


        GESTION_RESEAU.Initialisation();


        JOUEUR_PRINCIPAL.Id = GESTION_RESEAU.Adresse_Mac;


    }



    //==========================================================
    // Cette fonction est invoquée par le Moteur de manière périodique
    // pour Afficher une Frame.
    // L'écran est d'abord effacé avant l'invocation de cette focntion.
    // Le repère est au centre de l'écran (0,0,0)
    static void Afficher_Ma_Scene()
    {
        JOUEUR_PRINCIPAL.Affiche_Toi();
        STOCKAGE_JOUEURS.Collision();


        bool Je_Me_Deplace = JOUEUR_PRINCIPAL.Deplace_Toi(Vers_Le_Haut, Vers_Le_Bas, Vers_La_Droite, Vers_La_Gauche);

        JOUEUR_PRINCIPAL.To_DTO(out Joueur_Dto);

        if (Je_Me_Deplace)
        {
            
            GESTION_RESEAU.Send(Joueur_Dto);
        }
        
        STOCKAGE_JOUEURS.Affiche_Toi();



    }


    //=========================================================
    // Cette fonction est invoquée en boucle par openGl.
    // Elle peut être utilisée pour modifier des variables globales utilisée
    // dans "Afficher_Ma_Scene"
    static void Animation_Scene()
    {

        //fortement recommandé
        FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
    }

    //======================================================================
    // Cette fonction est invoquée par OpenGl lorsqu'on appuie sur
    // une touche spéciale (flèches, Fx, ...).
    //
    // P_Touche contient le code de la touche,
    // P_X et P_Y contiennent les coordonnées de la souris quand on appuie sur une touche
    static void Gestion_Touches_Speciales(int P_Touche, int P_X, int P_Y)
    {
        if (P_Touche == FG.GLUT_KEY_F1) FG.FullScreen();       // Basculer en plein écran. La résolution est celle du système
        if (P_Touche == FG.GLUT_KEY_F2) FG.LeaveFullScreen();  // retourner en mode fenêtre. La résolution est 800x600

        if (P_Touche == FG.GLUT_KEY_UP)
        {
            Vers_Le_Haut = true;
        }

        if (P_Touche == FG.GLUT_KEY_DOWN)
        {
            Vers_Le_Bas = true;
        }

        if (P_Touche == FG.GLUT_KEY_RIGHT)
        {
            Vers_La_Droite = true;
        }

        if (P_Touche == FG.GLUT_KEY_LEFT)
        {
            Vers_La_Gauche = true;
        }

        //fortement recommandé
        FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
    }

    //======================================================================
    // Cette fonction est invoquée par OpenGl lorsqu'on relache
    // une touche spéciale (flèches, Fx, ...).
    //
    // P_Touche contient le code de la touche,
    // P_X et P_Y contiennent les coordonnées de la souris quand on relache sur une touche
    static void Gestion_Touches_Speciales_Relachees(int P_Touche, int P_X, int P_Y)
    {

        // FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications

        if (P_Touche == FG.GLUT_KEY_UP)
        {
            Vers_Le_Haut = false;
        }

        if (P_Touche == FG.GLUT_KEY_DOWN)
        {
            Vers_Le_Bas = false;
        }

        if (P_Touche == FG.GLUT_KEY_RIGHT)
        {
            Vers_La_Droite = false;
        }

        if (P_Touche == FG.GLUT_KEY_LEFT)
        {
            Vers_La_Gauche = false;
        }
    }

    //======================================================================
    // Cette fonction est invoquée par OpenGl lorsqu'on appuie
    // sur une touche normale (A,Z,E, ...)
    //
    // P_Touche contient le code de la touche,
    // P_X et P_Y contiennent les coordonnées de la souris quand on appuie sur une touche
    static void Gestion_Clavier(byte P_Touche, int P_X, int P_Y)
    {

        if (P_Touche == 27) FG.LeaveMainLoop(); // 27 est le code de la touche "Echap"
                                                // LeaveMainLoop() permet de sortir de la boucle d'analyse des events et d'affichage.
                                                // On retourne dans le Main() puis le programme se termine.

        if (P_Touche == 'a')
        {
            JOUEUR_DTO Dto = new JOUEUR_DTO() { Id = 10, x = 5, y= 5};
            STOCKAGE_JOUEURS.Mise_A_Jour(Dto);
        }

        if (P_Touche == 'z')
        {
            JOUEUR_DTO Dto = new JOUEUR_DTO() { Id = 10, x =-5, y = -5 };
            STOCKAGE_JOUEURS.Mise_A_Jour(Dto);
        }

        //fortement recommandé
        FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
    }

    //======================================================================
    // Cette fonction est invoquée par OpenGl lorsqu'on relache
    // une touche normale (A,Z,E, ...).
    //
    // P_Touche contient le code de la touche,
    // P_X et P_Y contiennent les coordonnées de la souris quand on relache sur une touche
    static void Gestion_Clavier_Relache(byte P_Touche, int P_X, int P_Y)
    {


        // FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
    }

    //==================================================================================
    // Cette fonction est invoquée par OpenGl lorsqu'on appuie
    // sur un bouton de la souris.
    //
    // P_Bouton contient le code du bouton (gauche ou droite),
    // P_Etat son etat,
    // les coordonnées de la souris quand on appuie sur un bouton sont dans P_X et P_Y

    static void Gestion_Bouton_Souris(int P_Bouton, int P_Etat, int P_X, int P_Y)
    {

        //fortement recommandé
        FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
    }

    //====================================================================
    // Cette fonction est invoquée par OpenGl lorsqu'on tourne
    // la molette de la souris.
    //
    // P_Molette contient le code de la molette,
    // P_Sens son sens de rotation,
    // Les coordonnées de la souris quand on tourne la molette sont dans P_X et P_Y

    static void Gestion_Molette(int P_Molette, int P_Sens, int P_X, int P_Y)
    {

        //  FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
    }

    //====================================================================
    // Cette fonction est invoquée par OpenGl lorsqu'on bouge la souris
    // sans appuyer sur un bouton.
    // Les coordonnées de la souris ont dans P_X et P_Y
    static void Gestion_Souris_Libre(int P_X, int P_Y)
    {

        // FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
    }


    //====================================================================
    // Cette fonction est invoquée par OpenGl lorsqu'on bouge la souris
    // tout en appuyant sur un bouton.
    // Les coordonnées de la souris ont dans P_X et P_Y
    static void Gestion_Souris_Clique(int P_X, int P_Y)
    {

        // FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
    }
}

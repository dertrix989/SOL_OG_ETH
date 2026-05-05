using OpenGLDotNet;



namespace OG_ETH;

public static class JOUEUR_PRINCIPAL
{
    //--------------------------------------
    static public ulong Id;
    static public double x = 0;
    static public double y = 0;
    //-----------------

    static public double R = 0.4;
    static public double G = 0.2;
    static public double B = 0.5;

    static public double Vx = 0.04;
    static public double Vy = 0.04;
    //--------------------------------------


    static public void Affiche_Toi()
    {
        GL.PushMatrix();
        GL.Translated(x, y, 0);
        GL.Color3d(R, G, B);
        FG.SolidSphere(1, 20, 20);
        GL.PopMatrix();

    }
    static public bool Deplace_Toi(bool P_Vers_Le_Haut, bool P_Vers_Le_Bas, bool P_Vers_La_Droite, bool P_Vers_La_Gauche)
    {
        if (P_Vers_Le_Haut) y += Vy;
        if (P_Vers_Le_Bas) y -= Vy;
        if (P_Vers_La_Gauche) x -= Vx;
        if (P_Vers_La_Droite) x += Vx;

        //-------------------------------------------------

        if (x > 15) x = 15;
        if (x < -15) x = -15;
        if (y > 10) y = 10;
        if (y < -10) y = -10;

        return P_Vers_La_Droite || P_Vers_La_Gauche || P_Vers_Le_Bas || P_Vers_Le_Haut;
    }

    public static void To_DTO(out JOUEUR_DTO P_Dto)
    {
        P_Dto.Id = Id;
        P_Dto.x = x;
        P_Dto.y = y;

        P_Dto.R = R;
        P_Dto.G = G;
        P_Dto.B = B;
    }
    
}

using OpenGLDotNet;
using System;



namespace OG_ETH;

public class JOUEUR_DISTANT
{
    public ulong Id;
    public double x;
    public double y;

    public double R;
    public double G;
    public double B;


    public int Durre_Vie;
    //---------------------

    public void Affiche_Toi()
    {
        GL.PushMatrix();
        GL.Translated(x, y, 0);
        GL.Color3d(R, G, B);
        FG.SolidSphere(1, 20, 20);
        GL.PopMatrix();
    }



    public void From_Dto(in JOUEUR_DTO P_Dto)
    {
        Id = P_Dto.Id;
        x = P_Dto.x;
        y = P_Dto.y;
        R = P_Dto.R;
        G = P_Dto.G;
        B = P_Dto.B;
    }

    public void To_DTO(out JOUEUR_DTO P_Dto)
    {
        P_Dto.Id = Id;
        P_Dto.x = x;
        P_Dto.y = y;

        P_Dto.R = R;
        P_Dto.G = G;
        P_Dto.B = B;
    }




}

/*
 * NE PAS MODIFIER CE FICHIER
 * 
 */

using OpenGLDotNet;


namespace OG_ETH
{
    partial class Program
    {

        // NE PAS TOUCHER CE FICHIER


        //static float[] Materiel_Speculaire = new float[] { 1.0f, 1.0f, 1.0f, 1.0f };
        //static float[] Materiel_Brillant = new float[] { 50.0f };
        //static float[] Position_Lumiere = new float[] { -1.0f, 1.0f, 1.0f, 0.0f };

        static void Initialisation_3D()
        {
            int[] argc = new int[1] { 0 };
            string[] argv = new string[1] { "BaseOpenGl_2025" };
            FG.Init(argc, argv);

            FG.InitDisplayMode(FG.GLUT_DOUBLE | FG.GLUT_RGBA | FG.GLUT_DEPTH);
            FG.InitWindowSize(800, 600);
            FG.CreateWindow("BASE OPENGL 2025 (.Net 9.0) - JLV - SIO");

            GL.Init(true);
            IL.Init();
            ILU.Init();
            ILUT.Init();
            ILUT.Renderer(ILUT.ILUT_OPENGL);

            GL.Enable(GL.GL_LIGHTING);
            GL.Enable(GL.GL_LIGHT0);
            GL.Enable(GL.GL_COLOR_MATERIAL);
            GL.ShadeModel(GL.GL_SMOOTH);
            GL.ClearDepth(1.0);
            GL.Enable(GL.GL_DEPTH_TEST);
            GL.DepthFunc(GL.GL_LESS);


            GL.BlendFunc(GL.GL_SRC_ALPHA, GL.GL_ONE_MINUS_SRC_ALPHA);
            GL.Enable(GL.GL_BLEND);

            // WGL.SwapIntervalEXT(1);
        }
        //------------------------------------------------

        static void On_Changement_Taille_Fenetre(int P_Largeur, int P_Hauteur)
        {
            GL.MatrixMode(GL.GL_PROJECTION);
            GL.LoadIdentity();
            GL.Viewport(0, 0, P_Largeur, P_Hauteur);
            float L_Rapport_Largeur_Hauteur = (float)P_Largeur / (float)P_Hauteur;
            GLU.Perspective(60.0, L_Rapport_Largeur_Hauteur, 1.5, 100.0);
        }
        //------------------------------------------------

        static void On_Afficher_Scene()
        {
            //.... DEBUT DE NE PAS TOUCHER
            GL.Clear(GL.GL_COLOR_BUFFER_BIT | GL.GL_DEPTH_BUFFER_BIT | GL.GL_STENCIL_BUFFER_BIT);   // Effacer les buffer d'affichage, de profondeur et de masque
            GL.MatrixMode(GL.GL_MODELVIEW);  // choisir la matrice de vue
            GL.LoadIdentity(); // initialiser la matrice vue en matrice identité Le repere est donc en 0,0,0
            GLU.LookAt(0.0, 0.0, 20.0, // La caméra est à  0,0,20 (x y z)
                        0.0, 0.0, 0.0,   // regarde 0,0,0 (le centre)
                        0.0, 1.0, 0.0);  // vecteur orientation  (vers le haut)

            Afficher_Ma_Scene();
            FG.SwapBuffers();
        }

        //------------------------------------------------
        static void OPENGL_Affiche_Sprite(uint P_Id, double P_Largeur, double P_Hauteur)
        {
            double Demi_Largeur = P_Largeur / 2;
            double Demi_Hauteur = P_Hauteur / 2;


            GL.PushAttrib(GL.GL_ENABLE_BIT);

            GL.Disable(GL.GL_DEPTH_TEST);
            //   GL.Enable(GL.GL_BLEND);
            //   GL.BlendFunc(GL.GL_SRC_ALPHA, GL.GL_ONE_MINUS_SRC_ALPHA);

            GL.Enable(GL.GL_TEXTURE_2D);
            GL.BindTexture(GL.GL_TEXTURE_2D, P_Id);


            //GL.TexParameteri(GL.GL_TEXTURE_2D, GL.GL_TEXTURE_MAG_FILTER, (int)GL.GL_NEAREST);
            //GL.TexParameteri(GL.GL_TEXTURE_2D, GL.GL_TEXTURE_MIN_FILTER, (int)GL.GL_NEAREST);
            //GL.Enable(GL.GL_BLEND);
            //GL.BlendFunc(GL.GL_SRC_ALPHA, GL.GL_ONE_MINUS_SRC_ALPHA);
            //GL.BlendEquation(GL.GL_FUNC_ADD);

            GL.Begin(GL.GL_QUADS);

            GL.TexCoord2d(0.0f, 1.0f);
            GL.Vertex2d(-Demi_Largeur, Demi_Hauteur);

            GL.TexCoord2d(1.0, 1.0);
            GL.Vertex2d(Demi_Largeur, Demi_Hauteur);

            GL.TexCoord2d(1, 0);
            GL.Vertex2d(Demi_Largeur, -Demi_Hauteur);

            GL.TexCoord2d(0.0, 0.0);
            GL.Vertex2d(-Demi_Largeur, -Demi_Hauteur);

            GL.End();

            GL.Disable(GL.GL_TEXTURE_2D);

            //     GL.Disable(GL.GL_BLEND);

            GL.PopAttrib();
        }


    }

    //===========================


}

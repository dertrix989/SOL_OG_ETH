/*
 * NE PAS MODIFIER CE FICHIER
 * 
 */

using OpenGLDotNet;



namespace OG_ETH
{
    public static class OUTILS
    {
        //-----------------------
        static float[] Materiel_Speculaire = new float[] { 1.0f, 1.0f, 1.0f, 1.0f };
        static float[] Materiel_Brillant = new float[] { 50.0f };
        static float[] Position_Lumiere = new float[] { -1.0f, 1.0f, 1.0f, 0.0f };
        //-----------------------
        /// <summary>
        /// Desactive les réflexions de la lumière sur les objets 3D. Permet de limiter la charge GPU
        /// </summary>
        public static void Active_Reflexion()
        {
            GL.Materialfv(GL.GL_FRONT, GL.GL_SPECULAR, Materiel_Speculaire);
            GL.Materialfv(GL.GL_FRONT, GL.GL_SHININESS, Materiel_Brillant);
            GL.Lightfv(GL.GL_LIGHT0, GL.GL_POSITION, Position_Lumiere);
        }
        //-----------------------
        /// <summary>
        /// Repositionne le repère à la position d'origine tel que cela est le cas en début de la fonction "Affiche_Scene".
        /// (0,0,0) est alors au centre de l'écran. La caméra est reculée de 20.
        /// </summary>
        public static void Reinitialise_Repere()
        {
            // GL.MatrixMode(GL.GL_MODELVIEW);  
            GL.LoadIdentity();
            GLU.LookAt(0.0, 0.0, 20.0, 0.0, 0.0, 0.0, 0.0, 1.0, 0.0);
        }
        //-----------------------

        //-----------------------
        /// <summary>
        /// Affiche une chaine de caractères de manière relative au repère
        /// </summary>
        public static void Affiche_Chaine(string P_Chaine, double P_X = 0, double P_Y = 0, double P_Z = 0, uint P_Police = FG.GLUT_BITMAP_TIMES_ROMAN_24)
        {
            GL.PushAttrib(GL.GL_ENABLE_BIT);

            GL.Disable(GL.GL_DEPTH_TEST);
            GL.Disable(GL.GL_LIGHTING);
            GL.RasterPos3d(P_X, P_Y, P_Z);
            int Nombre_Caracteres = P_Chaine.Length;
            for (int Index_Caractere = 0; Index_Caractere < Nombre_Caracteres; Index_Caractere++)
            {
                FG.BitmapCharacter(P_Police, P_Chaine[Index_Caractere]);
            }
            GL.PopAttrib();
        }

        //-----------------------
        /// <summary>
        /// Charge une texture. Retourne un identificateur unique exploitable par exemple avec "Affiche_Sprite" ou "Gl.BindTexture". 
        /// Une symétrie horizontale et/ou verticale peut être indiquée
        /// </summary>
        /// <param name="P_Nom"></param>
        /// <param name="P_Miroir_X"></param>
        /// <param name="P_Miroir_Y"></param>
        /// <returns></returns>
        public static uint Charge_Texture(string P_Nom, bool P_Miroir_X = false, bool P_Miroir_Y = false)
        {
            uint Numero_Image = IL.GenImage();
            IL.BindImage(Numero_Image);
            bool OK = IL.LoadImage(P_Nom);

            if (OK)
            {
                uint[] Code_Texture = new uint[1];
                GL.GenTextures(1, Code_Texture);
                if (P_Miroir_X) ILU.Mirror();
                if (P_Miroir_Y) ILU.FlipImage();
                int Format_Image = IL.GetInteger(IL.IL_IMAGE_FORMAT);
                GL.Enable(GL.GL_TEXTURE_2D);
                GL.BindTexture(GL.GL_TEXTURE_2D, Code_Texture[0]);
                GL.TexImage2D(GL.GL_TEXTURE_2D, 0, (int)Format_Image, IL.GetInteger(IL.IL_IMAGE_WIDTH), IL.GetInteger(IL.IL_IMAGE_HEIGHT), 0,
                                               (uint)Format_Image, (uint)IL.GetInteger(IL.IL_IMAGE_TYPE), IL.GetData());
                GL.TexParameteri(GL.GL_TEXTURE_2D, GL.GL_TEXTURE_WRAP_S, (int)GL.GL_CLAMP_TO_EDGE);
                GL.TexParameteri(GL.GL_TEXTURE_2D, GL.GL_TEXTURE_WRAP_T, (int)GL.GL_CLAMP_TO_EDGE);
                GL.TexParameteri(GL.GL_TEXTURE_2D, GL.GL_TEXTURE_WRAP_R, (int)GL.GL_CLAMP_TO_EDGE);
                GL.TexParameteri(GL.GL_TEXTURE_2D, GL.GL_TEXTURE_MAG_FILTER, (int)GL.GL_LINEAR);
                GL.TexParameteri(GL.GL_TEXTURE_2D, GL.GL_TEXTURE_MIN_FILTER, (int)GL.GL_LINEAR);
                GL.TexEnvf(GL.GL_TEXTURE_ENV, GL.GL_TEXTURE_ENV_MODE, GL.GL_REPLACE);
                IL.DeleteImage(Numero_Image);
                GL.Disable(GL.GL_TEXTURE_2D);
                return Code_Texture[0];
            }
            return 0;
        }
        //-------------------------------
        /// <summary>
        /// Affiche un sprite à partir d'un id de texture. La position est relative au repère. 
        /// Une rotation autour de l'axe Z est indiquée. La taille du sprite est spécifié. Si la texture est égale à 0, un simple rectangle sera affiché
        /// </summary>

        public static void Affiche_Sprite(uint P_Id, double P_X, double P_Y, double P_Rotation, double P_Largeur, double P_Hauteur)
        {
            double Demi_Largeur = P_Largeur / 2;
            double Demi_Hauteur = P_Hauteur / 2;


            GL.PushMatrix();
            GL.Translated(P_X, P_Y, 0);
            GL.Rotated(P_Rotation, 0, 0, 1);
            GL.PushAttrib(GL.GL_ENABLE_BIT);

            GL.Disable(GL.GL_DEPTH_TEST);
            if (P_Id > 0)
            {
                GL.Enable(GL.GL_TEXTURE_2D);
                GL.BindTexture(GL.GL_TEXTURE_2D, P_Id);


                GL.Begin(GL.GL_QUADS);

                GL.TexCoord2d(0.0f, 0.0f);
                GL.Vertex2d(-Demi_Largeur, Demi_Hauteur);

                GL.TexCoord2d(1.0, 0.0);
                GL.Vertex2d(Demi_Largeur, Demi_Hauteur);

                GL.TexCoord2d(1, 1);
                GL.Vertex2d(Demi_Largeur, -Demi_Hauteur);

                GL.TexCoord2d(0.0, 1.0);
                GL.Vertex2d(-Demi_Largeur, -Demi_Hauteur);

                GL.End();

                GL.Disable(GL.GL_TEXTURE_2D);
            }
            else
            {


                GL.Begin(GL.GL_QUADS);
                GL.Vertex2d(-Demi_Largeur, Demi_Hauteur);
                GL.Vertex2d(Demi_Largeur, Demi_Hauteur);
                GL.Vertex2d(Demi_Largeur, -Demi_Hauteur);
                GL.Vertex2d(-Demi_Largeur, -Demi_Hauteur);
                GL.End();

            }

            GL.PopAttrib();
            GL.PopMatrix();

        }

    }
}
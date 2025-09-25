using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;


namespace zombs.io
{
    class Wall
    {
        public Vector2 worldPosition;
        public static Texture2D wImg;
        public int level;
       
        int xcord;
        int ycord;
        public Wall(int x, int y)
        {
            level = 1;

            x = xcord;
            y = ycord;

            worldPosition = new Vector2(0, 0);

        }
        public static void LoadContent(ContentManager cm)
        {
            // load the image for the sprite
            wImg = cm.Load<Texture2D>("wall.1");

        }
        public void Upgrade(ContentManager cm)
        {
            wImg = cm.Load<Texture2D>("wall.2");
        }
        public void Draw(SpriteBatch sb)
        {
            sb.Begin();
            sb.Draw(wImg,worldPosition, Color.Brown);
    
            sb.End();
        }
       
    }
}

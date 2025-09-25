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
    class Stone
    {
       public Vector2 worldPosition;
        public static Texture2D Img;
        public BoundingBox bb;

      public  Stone(float x , float y)
        {
            worldPosition = new Vector2(x, y);
            bb = new BoundingBox(new Vector3(worldPosition.X, worldPosition.Y, 0), new Vector3(worldPosition.X + Img.Width, worldPosition.Y + Img.Height, 0));
        }

        public static void LoadContent(ContentManager cm)
        {


            Img = cm.Load<Texture2D>("stone");

        }
        public void Draw(SpriteBatch sb, Vector2 playerPos, Vector2 playerOffsetPos)
        {
            sb.Begin();
            sb.Draw(Img, worldPosition - playerPos + playerOffsetPos, Color.White);

            sb.End();
        }



    }
}

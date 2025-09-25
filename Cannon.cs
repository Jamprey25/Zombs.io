using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// add these and any more you may need
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
// needed for user input
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;

namespace zombs.io
{
    class Cannon
    {
        public Vector2 worldPosition;
        public static Texture2D wImg;
        public BoundingBox bb;

        public Cannon(float x, float y)
        {

            worldPosition = new Vector2(x, y);


               bb = new BoundingBox(new Vector3(worldPosition.X, worldPosition.Y, 0), new Vector3(worldPosition.X + wImg.Width, worldPosition.Y + wImg.Height, 0));
          

        }
        public static void LoadContent(ContentManager cm)
        {
            // load the image for the sprite
            wImg = cm.Load<Texture2D>("cannon");
            




        }

    public void Draw(SpriteBatch sb, Vector2 playerPos, Vector2 playerOffsetPos)
        {
            sb.Begin();
            sb.Draw(wImg, worldPosition - playerPos + playerOffsetPos, Color.White);

            sb.End();
        }

    }
}




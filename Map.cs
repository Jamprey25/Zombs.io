using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
// needed for user input
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;

namespace zombs.io
{
    class Map
    {
       public Vector2 worldPosition;
        public Texture2D mapImg;
        public Color mapColor = Color.ForestGreen;
       

       
        

        public Map(float x, float y, Color color)
        {
           
            worldPosition =  new Vector2(x,y);
            mapColor = color;
        }

        public void LoadContent(ContentManager cm)
        {
            // load the image for the sprite
            mapImg = cm.Load<Texture2D>("map");

        }


        public void Draw(SpriteBatch sb, Vector2 playerpos , Vector2 playerOffsetPos)
        {
            sb.Begin();
            sb.Draw(mapImg, worldPosition-playerpos +playerOffsetPos, mapColor);
            sb.End();
        }












    }

}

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
    class Bullet

    {



        //public Vector2 offsetPosition;
       
        public static Texture2D zImg;
        public Vector2 worldPosition;
        public Vector2 Speed;
        public BoundingBox bb;
        public Color bulletColor;


        public Bullet(float x, float y, Vector2 inputSpeed, Color color)
        {


            Speed = inputSpeed;
            worldPosition = new Vector2(x, y);
            bb = new BoundingBox(new Vector3(worldPosition.X, worldPosition.Y, 0), new Vector3(worldPosition.X + zImg.Width, worldPosition.Y + zImg.Height, 0));
            bulletColor = color;
        

        }




        public static void LoadContent(ContentManager cm)
        {


            zImg = cm.Load<Texture2D>("bullet");

        }

        public void Update()
        {

            worldPosition.X = worldPosition.X +Speed.X;
            worldPosition.Y = worldPosition.Y +Speed.Y;
            bb = new BoundingBox(new Vector3(worldPosition.X, worldPosition.Y, 0), new Vector3(worldPosition.X + zImg.Width, worldPosition.Y + zImg.Height, 0));
        }
        public void Draw(SpriteBatch sb, Vector2 playerPos, Vector2 playerOffsetPos)
        {
            sb.Begin();
            sb.Draw(zImg, worldPosition - playerPos + playerOffsetPos, bulletColor);

            sb.End();
        }












    }











}




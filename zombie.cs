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
    class Zombie

    {


       
        //public Vector2 offsetPosition;
       public int health;
        public static Texture2D zImg;
         public Vector2 worldPosition;
        public int maxSpeed = 2;
        float headingAngle;
       public BoundingBox bb;
        int r;
            int b;
        int g;
        Color ZombieColor;
        Random random;

       

        public Zombie(float x, float y)
        {
           
            //headingAngle = Random(2 * Math.PI);
            health = 100;
            worldPosition = new Vector2(x, y);
            bb = new BoundingBox(new Vector3(worldPosition.X, worldPosition.Y,0), new Vector3(worldPosition.X+ zImg.Width, worldPosition.Y+ zImg.Height,0));
            random = new Random();
            r = random.Next(256);
            g = random.Next(256);
            b = random.Next(256);
            ZombieColor = new Color(r, g, b);
        }



        public static void LoadContent(ContentManager cm)
        {
          

           zImg = cm.Load<Texture2D>("zombie");

        }
        
       


        public void Move(Vector2 playerPos) {
            Vector2 distance = Vector2.Subtract(playerPos, worldPosition);
            if (distance.Length() > maxSpeed)
            {
               distance.Normalize();
                distance.X = distance.X *maxSpeed;
                distance.Y = distance.Y * maxSpeed;

            }
           
            worldPosition.X = distance.X + worldPosition.X;
            worldPosition.Y = distance.Y + worldPosition.Y;

            bb =  new BoundingBox(new Vector3(worldPosition.X, worldPosition.Y, 0), new Vector3(worldPosition.X + zImg.Width, worldPosition.Y + zImg.Height, 0));


        }
        public void Draw(SpriteBatch sb, Vector2 playerPos, Vector2 playerOffsetPos)
            {
                sb.Begin();
            random = new Random();
         
            sb.Draw(zImg, worldPosition - playerPos + playerOffsetPos, ZombieColor);
            

                sb.End();
            }



        public void showHealth(SpriteBatch sb)
        {
            sb.Begin();
           
        }



        




    }

   









    }




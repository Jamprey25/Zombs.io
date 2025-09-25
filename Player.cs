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
    class player
    {
  
       // Properties
        public Texture2D PlayerImg;   // the image for our player
     
       public  Vector2 worldPosition;
       public  Vector2 offsetPosition;
        int health; //player health
        int Gold; //our players gold
       public int Wood;// our 
       public int Stone;
        int score;
       public BoundingBox bb;


        // Constructors
        public player()
        {
          
            Stone = 0;
            Wood = 0;
            worldPosition = new Vector2(0, 0);
            offsetPosition = new Vector2(700,300);
      // initialize it to (0,0)
            health = 100;
          
        }

    

        public void LoadContent(ContentManager cm)
        {
            // load the image for the sprite
            PlayerImg = cm.Load<Texture2D>("player");
            bb = new BoundingBox(new Vector3(worldPosition.X, worldPosition.Y, 0), new Vector3(worldPosition.X + PlayerImg.Width, worldPosition.Y + PlayerImg.Height, 0));

        }

        // Abilities
        public void Move(List<BoundingBox> obstacles)
        {
            KeyboardState keys = Keyboard.GetState();

            Vector2 newPosition = worldPosition;

            if (keys.IsKeyDown(Keys.D)) 
            {
                newPosition.X += 15;
            }
            if (keys.IsKeyDown(Keys.A))
            {
                newPosition.X -= 15;
            }
            if (keys.IsKeyDown(Keys.W))
            {
                newPosition.Y -= 15;
            }
            if (keys.IsKeyDown(Keys.S))
            {
                newPosition.Y += 15;
            }

           
            bb = new BoundingBox(new Vector3(newPosition.X, newPosition.Y, 0),new Vector3(newPosition.X + PlayerImg.Width, newPosition.Y + PlayerImg.Height, 0));

         
            bool canMove = true;
            foreach (BoundingBox obstacle in obstacles)
            {
                if (bb.Intersects(obstacle))
                {

                    canMove = false;

                    break;
                }
            }

            // Update position only if movement is allowed
            if (canMove)
            {
                worldPosition = newPosition;
                bb = new BoundingBox(new Vector3(newPosition.X, newPosition.Y, 0), new Vector3(newPosition.X + PlayerImg.Width, newPosition.Y + PlayerImg.Height, 0));
                // Update the player's bounding box
            }
        }

        // if working with a joystick
        /* GamePadState joystick = GamePad.GetState(PlayerIndex.One);

         if (joystick.ThumbSticks.Right.X > 10) //right
         {
             position = position + new Vector2(1, 0);
         }
         if (joystick.ThumbSticks.Right.X < 10) //left
         {
             position = position + new Vector2(-1, 0);
         }
         if (keys.IsKeyDown(Keys.W)) //up
         {
             position = position + new Vector2(0, -1);
         }
         if (keys.IsKeyDown(Keys.S)) //down
         {
             position = position + new Vector2(0, 1);
         }
         */

    

    public void Draw(SpriteBatch sb)
        {
            sb.Begin();
            sb.Draw(PlayerImg, offsetPosition, Color.White);
          
            sb.End();
        }



    }
}


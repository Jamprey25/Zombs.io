//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Microsoft.Xna.Framework;
//using Microsoft.Xna.Framework.Graphics;
//// needed for user input
//using Microsoft.Xna.Framework.Input;
//using Microsoft.Xna.Framework.Content;

//namespace zombs.io
//{
//    abstract class Enemy
//    {

//        Vector2 position;
//        float headingAngle;  // player faces this angle in radians.  0 is due east
//        Color c;
//        int maxSpeed = 5; // maximum distance that a player can move in one frame (update)

//        Enemy()
//        {
//            Random rnd = new Random();

//            position = new Vector2(rnd.Next(50, mapImg.Width - 50), rnd.Next(50, mapImg.height - 50));
//            headingAngle = rnd.Next(2 * Math.PI);
//            c = Color.DarkBlue;
//        }






//        abstract void update();
        

//        void display()
//        {
//            pushMatrix();
//            translate(position.x, position.y);
//            rotate(headingAngle);
//            fill(c);
//            triangle(10, 0, -10, 10, -10, -10);  // draw facing due east
//            popMatrix();

//        }

//    }
//}

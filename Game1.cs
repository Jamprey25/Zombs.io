using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

namespace zombs.io
{
    /// <summary>
    /// This is the main type for your game.
    /// </summary>
    public class Game1 : Game
    {

        public enum GameState
        {
            MainMenu,
            Playing,
            Lose,
            Win,
        }
        GameState CurrentState = GameState.MainMenu;
        MouseState mouseState = Mouse.GetState();
        private TimeSpan timeSinceLastBullet = TimeSpan.Zero;
        private TimeSpan bulletCooldown = TimeSpan.FromSeconds(0.6);
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        player p1;
        KeyboardState previousState;
        KeyboardState currentState;
        int score;
        List<Zombie> zombies;
        List<Tower> towers;
        List<Cannon> cannons;
        List<Laser> lasers;
        List<Bullet> bullets;
        goldStash gS;
        Map zombsMap;
        Random rnd;
        List<Tree> trees;
        List<Stone> stones;
        Texture2D menuBackground;
        int wave =1;
        List<BoundingBox> obstacles = new List<BoundingBox>();
        Song song;


        int time = 2000;

        int placeGS;

        //List<goldStash> goldStashes = new List<Wall>();

        private SpriteFont font;








        public Game1()
        {
            previousState = Keyboard.GetState();
            currentState = Keyboard.GetState();
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            p1 = new player();
            zombies = new List<Zombie>();
            towers = new List<Tower>();
            bullets = new List<Bullet>();
            lasers = new List<Laser>();
            trees = new List<Tree>();
            stones = new List<Stone>();
            cannons = new List<Cannon>();
            gS = null;
            rnd = new Random();
            zombsMap = new Map(0, 0, Color.ForestGreen);
            placeGS = 1;



        }

        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        public bool canPlace(BoundingBox newBuildingBoundingBox)
        {

            if (gS != null && gS.bb.Intersects(newBuildingBoundingBox))
            {
                return false;
            }
            foreach (Tower tower in towers)
            {
                if (tower.bb.Intersects(newBuildingBoundingBox))
                {

                    return false;
                }
            }

            foreach (Cannon cannon in cannons)
            {
                if (cannon.bb.Intersects(newBuildingBoundingBox))
                {

                    return false;
                }
            }
            foreach (Laser laser in lasers)
            {
                if (laser.bb.Intersects(newBuildingBoundingBox))
                {

                    return false;
                }
            }
            foreach (Stone stone in stones)
            {
                if (stone.bb.Intersects(newBuildingBoundingBox))
                {

                    return false;
                }
            }
            foreach (Tree tree in trees)
            {
                if (tree.bb.Intersects(newBuildingBoundingBox))
                {

                    return false;
                }
            }



            return true;
        }






        protected override void LoadContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            spriteBatch = new SpriteBatch(GraphicsDevice);
            p1.LoadContent(Content);
            zombsMap.LoadContent(Content);
            Tree.LoadContent(Content);
            Stone.LoadContent(Content);


            menuBackground = Content.Load<Texture2D>("background");
            font = Content.Load<SpriteFont>("file");
            Zombie.LoadContent(Content);
            Laser.LoadContent(Content);
            goldStash.LoadContent(Content);
            Tower.LoadContent(Content);
            song = Content.Load<Song>("music");

            Bullet.LoadContent(Content);
            Cannon.LoadContent(Content);
            for (int i = 0; i < 3; i++)
            {
                BoundingBox placeCheck = new BoundingBox(new Vector3(p1.worldPosition.X, p1.worldPosition.Y - p1.PlayerImg.Height, 0), new Vector3(p1.worldPosition.X + Tower.wImg.Width, p1.worldPosition.Y, 0));
                if (canPlace(placeCheck))
                {
                    stones.Add(new Stone(rnd.Next((int)zombsMap.worldPosition.X, zombsMap.mapImg.Width - 80), rnd.Next((int)zombsMap.worldPosition.Y, zombsMap.mapImg.Height - 80)));
                }
                    for (int k =0; k < stones.Count; k++)
                {
                    obstacles.Add(stones[k].bb);
                }
                if (canPlace(placeCheck))
                {
                    placeCheck = new BoundingBox(new Vector3(p1.worldPosition.X, p1.worldPosition.Y - p1.PlayerImg.Height, 0), new Vector3(p1.worldPosition.X + Tower.wImg.Width, p1.worldPosition.Y, 0));
                    if (canPlace(placeCheck))
                        trees.Add(new Tree(rnd.Next((int)zombsMap.worldPosition.X, zombsMap.mapImg.Width - 80), rnd.Next((int)zombsMap.worldPosition.Y, zombsMap.mapImg.Height - 80)));
                }
                    for (int k = 0; k < trees.Count; k++)
                {

                 
                    obstacles.Add(trees[k].bb);
                }
                p1.Move(obstacles);
            }


        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// game-specific content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here
        }

        void restart()
        {
           
            zombies.Clear();
            towers.Clear();
            lasers.Clear();
            cannons.Clear();
            bullets.Clear();
            trees.Clear();
            stones.Clear();
            score = 0;
            p1.Stone = 0;
            p1.Wood = 0;
            gS = null;
            time = 2000;
            wave = 1;
            Random rnd = new Random();
            placeGS = 1;
            for (int i = 0; i < 3; i++)
            {
              
                int treeX = rnd.Next((int)zombsMap.worldPosition.X, zombsMap.mapImg.Width - 80);
                int treeY = rnd.Next((int)zombsMap.worldPosition.Y, zombsMap.mapImg.Height - 80);
                trees.Add(new Tree(treeX, treeY));

                int stoneX = rnd.Next((int)zombsMap.worldPosition.X, zombsMap.mapImg.Width - 80);
                int stoneY = rnd.Next((int)zombsMap.worldPosition.Y, zombsMap.mapImg.Height - 80);
                stones.Add(new Stone(stoneX, stoneY));
            }

          
            obstacles.Clear();

         
            foreach (Tree tree in trees)
            {
                obstacles.Add(tree.bb);
            }
            foreach (Stone stone in stones)
            {
                obstacles.Add(stone.bb);
            }
        }

      

        protected override void Update(GameTime gameTime)
        {
            // TODO: Add your update logic here


            currentState = Keyboard.GetState();

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
            {
                this.Exit();
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Q))
            {
                this.Exit();
            }

            if (CurrentState == GameState.MainMenu)
            {

                if (currentState.IsKeyDown(Keys.Space) && previousState.IsKeyUp(Keys.Space))
                {

                    CurrentState = GameState.Playing;
                }
            }

            if (CurrentState == GameState.Lose)
            {

                if (currentState.IsKeyDown(Keys.R) && previousState.IsKeyUp(Keys.R))
                {
                    restart();
                    CurrentState = GameState.MainMenu;
                }
            }
            if (CurrentState == GameState.Win)
            {
                if (currentState.IsKeyDown(Keys.F) && previousState.IsKeyUp(Keys.F))
                {
                    restart();
                    CurrentState = GameState.MainMenu;
                    time = 2000;

                }
            }



            if (CurrentState == GameState.Playing)
            {


                if (currentState.IsKeyDown(Keys.G) && previousState.IsKeyUp(Keys.G) && placeGS != 0)
                {
                    gS = new goldStash(p1.worldPosition.X, p1.worldPosition.Y - p1.PlayerImg.Height -80);
                    placeGS = 0;
                    obstacles.Add(gS.bb);
                }
               
                
                    p1.Move(obstacles);
                
               
                if (p1.worldPosition.X + p1.PlayerImg.Width > zombsMap.mapImg.Width)//so I cant go off the map
                {
                    p1.worldPosition.X = zombsMap.mapImg.Width - p1.PlayerImg.Height;
                }

                if (p1.worldPosition.X <0)
                {
                    p1.worldPosition.X = 0;
                }

                if (p1.worldPosition.Y + p1.PlayerImg.Height > zombsMap.mapImg.Height)
                {
                    p1.worldPosition.Y =  zombsMap.mapImg.Height - p1.PlayerImg.Height;
                }
                if (p1.worldPosition.Y < 0)
                {
                    p1.worldPosition.Y = 0;
                }

                if (gS != null ^ zombies.Count != 0 && time != 0)
                {
                    time = time - 1;
                }
                int ZombieX = 0;
                int ZombieY = 0;
             



                if (time == 0 && CurrentState == GameState.Playing)
                {
                 
                    for (int k = 0; k < wave;)
                    {

                        for (int i = 0; i < 30 * wave; i++)
                        {
                             ZombieX = rnd.Next((int)zombsMap.worldPosition.X, zombsMap.mapImg.Width);
                             ZombieY = rnd.Next((int)zombsMap.worldPosition.Y, zombsMap.mapImg.Height);

                            if (Vector2.Distance(new Vector2(ZombieX, ZombieY), p1.worldPosition) < 750)
                            {
                                continue;
                            }

                            zombies.Add(new Zombie(ZombieX, ZombieY));
                        }

                        break;
                    }

                    time = 2000;


                }




                if (currentState.IsKeyDown(Keys.T) && previousState.IsKeyUp(Keys.T))
                {
                    BoundingBox placeCheck = new BoundingBox( new Vector3(p1.worldPosition.X, p1.worldPosition.Y - p1.PlayerImg.Height, 0),new Vector3(p1.worldPosition.X + Tower.wImg.Width, p1.worldPosition.Y, 0));
                    if (canPlace(placeCheck))
                    {
                        if (p1.Wood >= 100 && p1.Stone >= 100)
                        {
                            towers.Add(new Tower(p1.worldPosition.X, p1.worldPosition.Y - p1.PlayerImg.Height));
                          for(int i = 0; i < towers.Count; i++)
                            {
                                obstacles.Add(towers[i].bb);
                            }
                            p1.Move(obstacles);
                            p1.Wood = p1.Wood - 100;
                            p1.Stone = p1.Stone - 100;
                        }

                    }


                }



                if (currentState.IsKeyDown(Keys.C) && previousState.IsKeyUp(Keys.C))
                {
                    BoundingBox placeCheck = new BoundingBox(new Vector3(p1.worldPosition.X, p1.worldPosition.Y - p1.PlayerImg.Height, 0), new Vector3(p1.worldPosition.X + Tower.wImg.Width, p1.worldPosition.Y, 0));
                    if (canPlace(placeCheck))
                    {

                        if (p1.Wood >= 500 && p1.Stone >= 500)
                        {

                            cannons.Add(new Cannon(p1.worldPosition.X, p1.worldPosition.Y - p1.PlayerImg.Height-10));
                            for (int i = 0; i < cannons.Count; i++)
                            {
                                obstacles.Add(cannons[i].bb);
                            }
                            p1.Move(obstacles);
                            p1.Wood = p1.Wood - 300;
                            p1.Stone = p1.Stone - 300;
                        }
                    }


                }

                if (currentState.IsKeyDown(Keys.L) && previousState.IsKeyUp(Keys.L))
                {
                    BoundingBox placeCheck = new BoundingBox(new Vector3(p1.worldPosition.X, p1.worldPosition.Y - p1.PlayerImg.Height, 0), new Vector3(p1.worldPosition.X + Tower.wImg.Width, p1.worldPosition.Y, 0));
                    if (canPlace(placeCheck))
                    {
                        if (p1.Wood >= 1000 && p1.Stone >=1000)
                        {

                            lasers.Add(new Laser(p1.worldPosition.X, p1.worldPosition.Y - p1.PlayerImg.Height));
                            for (int i = 0; i < lasers.Count; i++)
                            {
                                obstacles.Add(lasers[i].bb);
                            }
                            p1.Move(obstacles);
                            p1.Wood = p1.Wood - 1000;
                            p1.Stone = p1.Stone - 1000;
                        }

                    }
                }



                for (int i = 0; i < zombies.Count; i++)
                {
                    if (gS != null)
                    {
                        zombies[i].Move(gS.worldPosition);
                    }

                }
                for (int i = 0; i < zombies.Count; i++)
                {
                    if (gS != null && zombies[i].bb.Intersects(gS.bb))
                    {

                        CurrentState = GameState.Lose;


                    }

                }

                if (currentState.IsKeyDown(Keys.Space) && previousState.IsKeyUp(Keys.Space))
                {
                    for (int i = 0; i < stones.Count; i++)

                        if (p1.bb.Intersects(stones[i].bb))
                        {
                            if (gS != null)
                            {
                                p1.Stone = p1.Stone + 1000;
                            }
                        }

                    for (int i = 0; i < trees.Count; i++)
                    {
                        if (p1.bb.Intersects(trees[i].bb))

                        {
                            if (gS != null)
                            {
                                p1.Wood = p1.Wood +1000;
                            }
                        }
                    }

                }

                ////// BULLET LOGIC HERE
                timeSinceLastBullet = timeSinceLastBullet + gameTime.ElapsedGameTime;
                if (timeSinceLastBullet >= bulletCooldown)
                {
                    // Logic to shoot bullets
                    if (zombies.Count > 0)
                    {
                        for (int i = 0; i < towers.Count; i++)
                        {
                            bulletCooldown = TimeSpan.FromSeconds(0.6);
                            int shootDirection = rnd.Next(1, 5);

                            if (shootDirection == 1)
                            {
                                bullets.Add(new Bullet(towers[i].worldPosition.X, towers[i].worldPosition.Y, new Vector2(5, 0), Color.Red));
                                Bullet.LoadContent(Content);
                            }
                            else if (shootDirection == 2)
                            {
                                bullets.Add(new Bullet(towers[i].worldPosition.X, towers[i].worldPosition.Y, new Vector2(-5, 0), Color.Red));
                                Bullet.LoadContent(Content);
                            }
                            else if (shootDirection == 3)
                            {

                                bullets.Add(new Bullet(towers[i].worldPosition.X, towers[i].worldPosition.Y, new Vector2(0, -5), Color.Red));
                                Bullet.LoadContent(Content);
                            }
                            else if (shootDirection == 4)
                            {

                                bullets.Add(new Bullet(towers[i].worldPosition.X, towers[i].worldPosition.Y, new Vector2(0, 51), Color.Red));
                                Bullet.LoadContent(Content);
                            }

                        }
                        // Reset the time since last bullet shot
                        timeSinceLastBullet = TimeSpan.Zero;

                        for (int i = 0; i < cannons.Count; i++)
                        {
                            Zombie closestZombie = null;
                            float closestDistance = 1000000000;
                          


                            for (int k = 0; k < zombies.Count; k++)
                            {


                                float distance = Vector2.Distance(cannons[i].worldPosition, zombies[k].worldPosition);


                                if (distance < closestDistance)
                                {
                                    closestDistance = distance;
                                    closestZombie = zombies[k];
                                }
                            }


                            if (closestZombie != null)
                            {
                                bulletCooldown = TimeSpan.FromSeconds(0.4);
                                Vector2 direction = Vector2.Normalize(closestZombie.worldPosition - cannons[i].worldPosition);
                                direction = direction * 10;


                                bullets.Add(new Bullet(cannons[i].worldPosition.X, cannons[i].worldPosition.Y, direction, Color.LightYellow));
                                Bullet.LoadContent(Content);
                            }
                        }
                        timeSinceLastBullet = TimeSpan.Zero;

                        for (int i = 0; i < lasers.Count; i++)
                        {

                            float laserRange = 500;


                            List<Zombie> zombieTargets = new List<Zombie>();


                            for (int k = 0; k < zombies.Count; k++)
                            {
                                float distance = Vector2.Distance(lasers[i].worldPosition, zombies[k].worldPosition);

                                if (distance < laserRange)
                                {
                                    zombieTargets.Add(zombies[k]);
                                }
                            }


                            for (int j = 0; j < zombieTargets.Count; j++)
                            {
                                Zombie target = zombieTargets[j];


                                Vector2 direction = Vector2.Normalize(target.worldPosition - lasers[i].worldPosition);


                                float bulletSpeed = 10;


                                Bullet newBullet = new Bullet(lasers[i].worldPosition.X, lasers[i].worldPosition.Y, direction * bulletSpeed, Color.White);

                                Bullet.LoadContent(Content);
                                bullets.Add(newBullet);
                                TimeSpan bulletCooldown = TimeSpan.FromSeconds(0.20);

                            }
                        }

                        timeSinceLastBullet = TimeSpan.Zero;
                    }
                }

                for (int i = 0; i < bullets.Count; i++)
                {


                    bullets[i].Update();
                }
            }

            int damage = 100;
            for (int i = zombies.Count - 1; i >= 0; i--)
            {


                for (int k = bullets.Count - 1; k >= 0; k--)
                {
                    // if (i < zombies.Count - 1 && i >= 0&& k<bullets.Count&k>=0)
                    // {
                    if (bullets[k].bb.Intersects(zombies[i].bb) || zombies[i].bb.Contains(bullets[k].bb) == ContainmentType.Contains)
                    {
                        zombies[i].health = zombies[i].health - damage;
                        if (zombies[i].health == 0)
                        {
                            zombies.Remove(zombies[i]);
                            bullets.Remove(bullets[k]);
                            score = score + 5;
                        }
                        if(zombies.Count == 0)
                        {
                            wave = wave + 1;
                            time = 2000;
                            damage = damage - 10;
                            zombsMap.mapColor = Color.ForestGreen;
                            for (int a = 0; a < zombies.Count; a++)
                            {
                                zombies[a].maxSpeed = zombies[k].maxSpeed + 1;
                            }
                        }
                        if (wave==10)
                        {
                            CurrentState = GameState.Win;
                        }
                        break;


                    }


                }
            }
            if (time ==10)
            {
                MediaPlayer.Play(song);
            }
         

            previousState = currentState;
            base.Update(gameTime);
        }
       


      
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.ForestGreen);

           

            if (CurrentState == GameState.MainMenu)
            {
                spriteBatch.Begin();
                spriteBatch.Draw(menuBackground, GraphicsDevice.Viewport.Bounds, Color.White);

              
                spriteBatch.DrawString(font, "Zombs.io", new Vector2(600, 250), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0f);

             
                spriteBatch.DrawString(font, "Press SpaceBar to Play", new Vector2(550, 450), Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                spriteBatch.End();
            }
            else if (CurrentState == GameState.Lose)
            {
                spriteBatch.Begin();
                spriteBatch.Draw(menuBackground, GraphicsDevice.Viewport.Bounds, Color.Black);

              
                spriteBatch.DrawString(font, "YOU Lose", new Vector2(600, 200), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0f);

              
                spriteBatch.DrawString(font, "Press R to Return to Main Menu", new Vector2(500, 400), Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);


                spriteBatch.End();
            }
            else if (CurrentState == GameState.Win)
            {
                spriteBatch.Begin();
                spriteBatch.Draw(menuBackground, GraphicsDevice.Viewport.Bounds, Color.Black);

               
                spriteBatch.DrawString(font, "YOU SURVIVED WAVE " + wave, new Vector2(600, 150), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0f);

             
                spriteBatch.DrawString(font, "Press F to Return to Main Menu", new Vector2(600, 400), Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                spriteBatch.End();
            }
           
            else if (CurrentState == GameState.Playing)
            {

                zombsMap.Draw(spriteBatch, p1.worldPosition, p1.offsetPosition);
                p1.Draw(spriteBatch);
                if (gS != null)
                {
                    gS.Draw(spriteBatch, p1.worldPosition, p1.offsetPosition);
                }
                for (int i = 0; i < trees.Count; i++)
                {
                    trees[i].Draw(spriteBatch, p1.worldPosition, p1.offsetPosition);
                }
                for (int i = 0; i < stones.Count; i++)
                {
                    stones[i].Draw(spriteBatch, p1.worldPosition, p1.offsetPosition);
                }

                // }
                for (int i = 0; i < towers.Count; i++)
                {
                    towers[i].Draw(spriteBatch, p1.worldPosition, p1.offsetPosition);
                }

                for (int i = 0; i < cannons.Count; i++)
                {
                    cannons[i].Draw(spriteBatch, p1.worldPosition, p1.offsetPosition);
                }
                for (int i = 0; i < lasers.Count; i++)
                {
                    lasers[i].Draw(spriteBatch, p1.worldPosition, p1.offsetPosition);
                }

       

                for (int i = 0; i < zombies.Count; i++)
                {
                    if (gS != null)
                    {
                        zombies[i].Draw(spriteBatch, p1.worldPosition, p1.offsetPosition);
                        zombies[i].Move(gS.worldPosition);
                    }
                }

                for (int i = 0; i < bullets.Count; i++)
                {
                    bullets[i].Draw(spriteBatch, p1.worldPosition, p1.offsetPosition);

                }

                spriteBatch.Begin();
                spriteBatch.DrawString(font, "Wave: " + wave, new Vector2(20, 20), Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                spriteBatch.DrawString(font, "Time: " + time, new Vector2(200, 20), Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                spriteBatch.DrawString(font, "Stone: " + p1.Stone, new Vector2(400, 20), Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                spriteBatch.DrawString(font, "Wood: " + p1.Wood, new Vector2(600, 20), Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                spriteBatch.DrawString(font, "Score: " + score, new Vector2(800, 20), Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);

              
                spriteBatch.DrawString(font, "Controls: G - Goldstash | T - Tower | C - Cannon | L - Laser | Space - Collect Resources", new Vector2(20, GraphicsDevice.Viewport.Height - 60), Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                spriteBatch.End();
            }

          

            base.Draw(gameTime);
        }
    }
}




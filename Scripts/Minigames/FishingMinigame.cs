using Core.Components;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Debug;
using Core;
using Fishing.Scripts.Scenes;
using Core.Cameras;
using Core.UI;
using Core.UI.Elements;

namespace Fishing.Scripts.Minigames
{
    public class FishingMinigameEventArgs : EventArgs
    {
        public int fishID;
    }

    public class FishingMinigame : IComponent
    {
        private Canvas canvas;
        public Sprite minigameArea { get; set; }
        public Line[] progressionBar { get; set; }= new Line[5];
        public Rect backdropRect { get; set; }

        private float difficulty { get; set; }
        private float baseSpeed { get; set; } = 20f;
        private float currentSpeed { get; set; } 
        private float timerDirectionChange { get; set; } = .5f;
        private int direction { get; set; } = 1;
        private int[] scoring { get; set; } = new int[] {1,2,3};
        public int score { get; private set; }

        public Vector2 position { get; private set; }
        public int fishID { get; private set; }

        public EventHandler<FishingMinigameEventArgs> OnFishCatchEvent { get; set; }

        private Line fishingCursor { get;set; }

        private Random random;
        //used to "punish" the cursor for being over void/scoreable area for too long.
        public float locationScore;
        private bool wasInVoidLastTime = false;
        private float punishmentIncrement = .05f;

        private Image backdrop;
        private Image fishShadow;

        public FishingMinigame( float difficulty, Vector2 position, int fishID)
        {
            canvas = new Canvas("canvas", true);

            backdrop = new Image(new Rect(position,new Vector2(80),Color.Black,true,.000001f).SetFillColor(Color.Green));
            fishShadow = new Image(new Rect(position, new Vector2(10, 5), Color.Gray, true).SetFillColor(Color.Blue));
            canvas.AddUIELement(backdrop);
            canvas.AddUIELement(fishShadow);
            
            currentSpeed = baseSpeed;
            random = new Random();
           // this.difficulty = difficulty;                                     THIS IS JUST WRONG ?????????
            this.position = position;

            fishingCursor = new Line(position+new Vector2(20,1), new Vector2(1, 3), Helper.HexToRgb("000000"), .1f);
            this.minigameArea = new Sprite(this.position, new Vector2(40, 9), Vector2.Zero, "Art/UI/UI", layer: .11f);
            for (int i = 0; i < 5; i++)
            {
                progressionBar[i] = new Line(position + new Vector2(13, 7) + new Vector2((i * 2)+i*1, 0), new Vector2(2, 1), Game1.gold,.1f);
            }
            this.backdropRect = new Rect(position - new Vector2(10, 10), new Vector2(60, 40), new Color(0, 0, 0,125), true,.12f);
            backdropRect.layer = 0.01f;
            LoadContent(Game1.contentManager);
            this.fishID = fishID;

            OnFishCatchEvent += Game1.player.OnFishCatch;
            InputManager.OnKeyboardPressEvent += OnKeyHit;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            canvas.Draw(spriteBatch);
            /*minigameArea.Draw(spriteBatch);
            fishingCursor.Draw(spriteBatch);
            for (int i = 0; i < score; i++)
            {
                progressionBar[i].Draw(spriteBatch);
            }
            backdropRect.Draw(spriteBatch);*/
        }
        private void OnKeyHit(Object o,KeyboardInputEventArgs e)
        {
            if (e.keys.Contains(Microsoft.Xna.Framework.Input.Keys.K))
            {
                fishShadow.position = Helper.GetRandomPos((int)position.X, (int)position.Y, (int)position.X + 80, (int)position.Y + 80);
            }
        }
        public void LoadContent(ContentManager contentManager)
        {
            minigameArea.LoadContent(contentManager);
            canvas.LoadContent(contentManager);
        }
        public int CalculateScore()
        {
            if((fishingCursor.position.X >=position.X+12&& fishingCursor.position.X <= position.X + 17)|| (fishingCursor.position.X > position.X + 23 && fishingCursor.position.X <= position.X + 28)) { return scoring[0]; }
            if ((fishingCursor.position.X > position.X + 17 && fishingCursor.position.X <= position.X + 19) || (fishingCursor.position.X > position.X + 21 && fishingCursor.position.X <= position.X + 23)) { return scoring[1]; }
            if ((fishingCursor.position.X > position.X + 19 && fishingCursor.position.X <= position.X + 21)) { return scoring[2]; }
            return -1;
        }
        private float GetRandomSpeed() => (random.Next((int)baseSpeed, (int)(baseSpeed + 10)))*(1f+difficulty);
        private int CalculateMinValueForRandomTime() => (35+(int)difficulty*100) - (-10 * (int)difficulty * 10);
        private float GetRandomTimeNextDirChange() 
        {
            if(fishingCursor.position.X<= position.X + 12 || fishingCursor.position.X >= this.position.X + 28)
            {
                if (wasInVoidLastTime) {
                    locationScore += punishmentIncrement;
                }
                else {
                    locationScore = punishmentIncrement;
                }
                wasInVoidLastTime = true;
            }
            else
            {
                if (!wasInVoidLastTime){
                    locationScore += punishmentIncrement;
                }
                else{
                    locationScore = punishmentIncrement;
                }
                wasInVoidLastTime = false;
            }
            if(locationScore >= .1){ locationScore = .09f; }
            int num = CalculateMinValueForRandomTime();
            return Math.Clamp((random.Next( num>= 100 ? num/10:num, 65)/100)+random.Next(-3,5)/100, (.35f - ((-1 * difficulty)/10))+locationScore, .9f); 
        }
        
        public void Update(GameTime gameTime)
        {
            canvas.Update(gameTime);
           /* timerDirectionChange -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (timerDirectionChange <= 0)
            {
                direction *= -1;
                timerDirectionChange = GetRandomTimeNextDirChange();
                currentSpeed = GetRandomSpeed();
            }
            if(fishingCursor.position.X <= minigameArea.position.X+1 || fishingCursor.position.X >= minigameArea.position.X + 38)
            {
                fishingCursor.position = new Vector2(Math.Clamp(fishingCursor.position.X, position.X + 1, position.X + 38), fishingCursor.position.Y);
                direction *= -1;
            }

            fishingCursor.position += new Vector2(currentSpeed * direction, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (InputManager.IsMouseButtonPressed(0))
            {
                score += CalculateScore();
                if(score < 0)
                {
                    score = 0;
                    ((FishingScene)Game1.stateManager.GetActiveGameState()).boat.fishingState = FishingState.WaitingForFish;
                }else  if(score >= progressionBar.Length)
                {
                    OnFishCatchEvent?.Invoke(this,new FishingMinigameEventArgs { fishID=this.fishID });

                }
          
            }*/
            minigameArea.Update(gameTime);
        }
    }
}

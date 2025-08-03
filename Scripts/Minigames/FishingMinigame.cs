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
using Fishing.Scripts.Food;
using Core.Audio;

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
        private ProgressBar scoreBar;

        private float difficulty { get; set; }
        private float baseSpeed = 20f;
        private float currentSpeed { get; set; } 

        public Vector2 position { get; private set; }
        public int fishID { get; private set; }

        public EventHandler<FishingMinigameEventArgs> OnFishCatchEvent { get; set; }


        private Random random;
        //used to "punish" the cursor for being over void/scoreable area for too long.
        public float locationScore;
        private bool wasInVoidLastTime = false;
        private float punishmentIncrement = .05f;

        private Image backdrop;
        private Image fishShadow;
        private Vector2 fishTargetDestination;
        private Image destinationPoint;
        private Image testImage;
        Vector2 velocity;
        private float distanceThreshold = 1.5f;

        private int maxPoints = 100;
        private int positiveScoreIncrease = 10;
        private int negativeScoreDecrease = 6;
        private float spawnPointDecreaseSafeguardTime = 2f;
        private bool canDecreasePoints = false;
        private float spawnTimer;
        private int difficultyBaseSpeedModifier;
        private Vector2 movementNoise;
        private float noiseStrength = 3f;
        private float randomNoiseCalculationInterval = .2f;
        private float noiseTimer = 0;
        public FishingMinigame(Vector2 position, int fishID)
        {
            canvas = new Canvas("canvas", true);

            backdrop = new Image(new Rect(position,new Vector2(80),ReferenceHolder.DarkBrown,true,.000001f).SetFillColor(new Color(131,204,211)));
            fishShadow = new Image(new Rect(position, new Vector2(10, 5), Color.Gray, true).SetFillColor(Color.Blue));
            destinationPoint = new Image(new Line(position, Vector2.One, Color.Red));
            scoreBar = new ProgressBar(position + new Vector2(85, 0), new Vector2(7, 80), ReferenceHolder.Green, ReferenceHolder.DarkBrown, ReferenceHolder.Red, true,layer:.02f).SetMaxAndMinValues(0, maxPoints);
            scoreBar.SetValue(scoreBar.maxValue);

            canvas.AddUIELement(backdrop);
            canvas.AddUIELement(fishShadow);
           // canvas.AddUIELement(destinationPoint);
            canvas.AddUIELement(scoreBar);
            
            currentSpeed = baseSpeed;
            random = new Random();
            this.difficulty = /*((Fish)Game1.GetItem(fishID)).difficulty;*/1f;
            difficultyBaseSpeedModifier = (int)Math.Pow(difficulty * 7.55,2);
            this.position = position;
            spawnTimer = spawnPointDecreaseSafeguardTime;

            LoadContent(Game1.contentManager);
            this.fishID = fishID;

            currentSpeed = GetRandomSpeed();
            CalculateNewPositionToSwimTowards();

            OnFishCatchEvent += Game1.player.OnFishCatch;
            InputManager.OnKeyboardPressEvent += OnKeyHit;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            canvas.Draw(spriteBatch);
        }
        private void OnKeyHit(Object o,KeyboardInputEventArgs e)
        {
            if (e.keys.Contains(Microsoft.Xna.Framework.Input.Keys.K))
            {
                AudioManager.PlayCue("seagull_chirp");
            }

        }
        public void LoadContent(ContentManager contentManager)
        {
            canvas.LoadContent(contentManager);
        }
        private float GetRandomSpeed() => random.Next((int)baseSpeed+difficultyBaseSpeedModifier, (int)(baseSpeed +difficultyBaseSpeedModifier+4+(int)Math.Pow(difficulty*1.85,3)));
        private void CalculateNewPositionToSwimTowards()=> fishTargetDestination = Helper.GetRandomPos((int)position.X, (int)position.Y, (int)position.X + 80 - (int)fishShadow.size.X, (int)position.Y + 80 - (int)fishShadow.size.Y);
        public void Update(GameTime gameTime)
        {
            velocity = fishTargetDestination- fishShadow.position;
            noiseTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if(noiseTimer <= 0)
            {
                movementNoise = new Vector2
                (
                    //rand * (maximum - minimum) + minimum
                    (float)ReferenceHolder.random.NextDouble() * 2 - 1,
                    (float)ReferenceHolder.random.NextDouble() * 2 - 1
                );
                movementNoise *= noiseStrength;
                noiseTimer=randomNoiseCalculationInterval;
            }

            if (!canDecreasePoints)
            {
                spawnTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (spawnTimer <= 0)
                {
                    canDecreasePoints = true;
                }
            }
            if (InputManager.GetMouseRect(20).Intersects(fishShadow.GetCollisionBox()))
            {
                scoreBar.DecreaseValue((float)positiveScoreIncrease*(float)gameTime.ElapsedGameTime.TotalSeconds);
            }
            else
            {
                if (canDecreasePoints)
                {
                    scoreBar.IncreaseValue(negativeScoreDecrease * (float)gameTime.ElapsedGameTime.TotalSeconds);
                }
            }
            if (Math.Abs(velocity.X) <= distanceThreshold && Math.Abs(velocity.Y) <= distanceThreshold)
            {
                CalculateNewPositionToSwimTowards();
                currentSpeed = GetRandomSpeed();
            }
            if (fishTargetDestination!= fishShadow.position)
            {
                fishShadow.position+=Vector2.Normalize(velocity+movementNoise)*currentSpeed*(float)gameTime.ElapsedGameTime.TotalSeconds;
            }
            destinationPoint.position = fishTargetDestination;
            System.Diagnostics.Debug.WriteLine(velocity);
            canvas.Update(gameTime);
        }
    }
}

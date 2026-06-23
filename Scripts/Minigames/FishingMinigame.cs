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
using Core.Effects;

namespace Fishing.Scripts.Minigames
{
    public class FishingMinigameEventArgs : EventArgs
    {
        public int fishID;
    }

    public enum FishingMinigameState
    {
        NoPunishment,
        FishReeling,
        FishEscaping,
        CaughtFish,
        FailedFishing

    }
    public class FishingMinigame : IComponent
    {
        #region UI
        private Canvas canvas;
        private ProgressBar scoreBar;
        private Image backdrop;
        private Image fishShadow;
        private Text tutorialText;
        #endregion UI
        public EventHandler<FishingMinigameEventArgs> OnFishCatchEvent { get; set; }
        public EventHandler OnFishingFailedEvent { get; set; }
        private Random random;
        #region Settings
        private FishingMinigameState minigameState;
        private int maxPoints = 100;
        private int positiveScoreIncrease = 10;
        private int negativeScoreDecrease = 6;
        private float spawnPointDecreaseSafeguardTime = 2f;
        private float noiseStrength = 3f;
        private float randomNoiseCalculationInterval = .2f;
        private float pauseTimeOnFishingEnded = 1.5f;
        private int difficultyBaseSpeedModifier;
        private float difficulty;
        private float baseSpeed = 20f;

        private List<Sprite> waterTrails = new List<Sprite>();
        private const float waterTrailGenerationInterval = .1f;
        private  Color waterTrailColor = Color.LightBlue;
        #endregion Settings
        #region Timers
        private float spawnTimer;
        private float noiseTimer = 0;
        private float waterTrailTimer = waterTrailGenerationInterval;
        #endregion Timers
        #region Variables
        public Vector2 position { get; private set; }
        private Vector2 movementNoise;
        private Vector2 fishTargetDestination;
        private Vector2 velocity;
        private float currentSpeed;
        public int fishID { get; private set; }
        #endregion Variables
        public FishingMinigame(Vector2 position, int fishID)
        {
            canvas = new Canvas("canvas", true);
            this.position = position;

            tutorialText = new Text(new Vector2(Helper.GetCenteredPosAlongXAxis(Game1.GetLocalizedTextLength("TutorialFishingMinigame"),128),100), Game1.GetLocalizedText("TutorialFishingMinigame"), Color.White, Game1.Font_Big, layer: Layer.Entity-.0001f, isActive: Game1.player.isTutorialEnabled);
            backdrop = new Image(new Rect(this.position, new Vector2(80), ReferenceHolder.DarkBrown, true, Layer.Entity-.0001f).SetFillColor(new Color(131, 204, 211)));
            fishShadow = new Image(new Sprite(this.position + new Vector2((int)(backdrop.objectToDraw.size.X / 2)-10, (int)(backdrop.objectToDraw.size.Y / 2)-5), new Rectangle(100, 24, 10, 5), "Art/UI/UI", layer:Layer.Entity-.01f).SetColor(new Color(32,46,55)));
            scoreBar = new ProgressBar(this.position + new Vector2(85, 0), new Vector2(7, 80), ReferenceHolder.Green, ReferenceHolder.DarkBrown, ReferenceHolder.Red, true,layer:.02f).SetMaxAndMinValues(0, maxPoints);
            scoreBar.SetValue(scoreBar.maxValue*.8f);

            canvas.AddElement("FishingMinigame", tutorialText);
            canvas.AddElement("FishingMinigame", backdrop, fishShadow, scoreBar as IUIElement);
            
            currentSpeed = baseSpeed;
            random = new Random();
            this.difficulty = ((Fish)Game1.GetItem(fishID)).difficulty;
            difficultyBaseSpeedModifier = (int)Math.Pow(difficulty * 7.55,2);

            spawnTimer = spawnPointDecreaseSafeguardTime;
            minigameState = FishingMinigameState.NoPunishment;

            LoadContent(Game1.contentManager);
            this.fishID = fishID;

            currentSpeed = GetRandomSpeed();
            CalculateNewPositionToSwimTowards();

            OnFishCatchEvent += Game1.player.OnFishCatch;
            OnFishingFailedEvent += Game1.player.OnFishingFailed;
        }
        public void Destroy() {canvas.RemoveAllGroupElements("FishingMinigame"); waterTrails.RemoveAll(p=>p is not null);}
        public void Draw(SpriteBatch spriteBatch)
        {
            waterTrails.ForEach(p => p.Draw(spriteBatch));
            canvas.Draw(spriteBatch);
        }
        public void LoadContent(ContentManager contentManager)
        {
            canvas.LoadContent(contentManager);
        }
        public void DrawText(SpriteBatch spriteBatch)
        {
            canvas.DrawText(spriteBatch);
        }
        private float GetRandomSpeed() => random.Next((int)baseSpeed+difficultyBaseSpeedModifier, (int)(baseSpeed +difficultyBaseSpeedModifier+4+(int)Math.Pow(difficulty*1.85,3)));
        private void CalculateNewPositionToSwimTowards()=> fishTargetDestination = Helper.GetRandomPos((int)position.X, (int)position.Y, (int)position.X + 80 - (int)fishShadow.size.X, (int)position.Y + 80 - (int)fishShadow.size.Y);
        private void ManageMinigameAudio()
        {
            switch (minigameState)
            {
                case FishingMinigameState.FishReeling:
                    AudioManager.StopCue("reeling_out");
                    if (!AudioManager.IsPlayingCue("reeling")) { AudioManager.PlayCue("reeling"); }
                    break;
                case FishingMinigameState.FishEscaping:
                    AudioManager.StopCue("reeling");
                    if (!AudioManager.IsPlayingCue("reeling_out")) { AudioManager.PlayCue("reeling_out"); }
                    break;
                default:
                    break;
            }
        }
        private void StopReelingSounds()
        {
            AudioManager.StopCue("reeling");
            AudioManager.StopCue("reeling_out");
        }
        public void Update(GameTime gameTime)
        {
            waterTrails.ForEach(p => p.Update(gameTime));
            switch (minigameState)
            {
                case FishingMinigameState.NoPunishment:
                    spawnTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if (spawnTimer <= 0)
                    {
                        minigameState = FishingMinigameState.FishEscaping;
                    }
                    break;
                case FishingMinigameState.CaughtFish:
                    pauseTimeOnFishingEnded -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if (pauseTimeOnFishingEnded <= 0) { Destroy(); OnFishCatchEvent?.Invoke(this, new FishingMinigameEventArgs { fishID = fishID }); }

                    break;
                case FishingMinigameState.FailedFishing:
                    pauseTimeOnFishingEnded -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if (pauseTimeOnFishingEnded <= 0) { OnFishingFailedEvent?.Invoke(this, EventArgs.Empty); }
                    break;
                default:
                    velocity = fishTargetDestination - fishShadow.position;
                    noiseTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if (InputManager.GetMouseRect(20).Intersects(fishShadow.GetCollisionBox()))
                    {
                        minigameState = FishingMinigameState.FishReeling;
                        scoreBar.DecreaseValue((float)positiveScoreIncrease * (float)gameTime.ElapsedGameTime.TotalSeconds);
                    }
                    else
                    {
                        minigameState = FishingMinigameState.FishEscaping;
                        scoreBar.IncreaseValue(negativeScoreDecrease * (float)gameTime.ElapsedGameTime.TotalSeconds);
                    }

                    if (Math.Abs(velocity.X) <= Game1.player.fishingRodCatchRadius && Math.Abs(velocity.Y) <= Game1.player.fishingRodCatchRadius)
                    {
                        CalculateNewPositionToSwimTowards();
                        currentSpeed = GetRandomSpeed();
                    }
                    if (fishTargetDestination != fishShadow.position)
                    {
                        fishShadow.position += Vector2.Normalize(velocity + movementNoise) * currentSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    }
                    if (noiseTimer <= 0)
                    {
                        movementNoise = new Vector2
                        (
                            //rand * (maximum - minimum) + minimum
                            (float)ReferenceHolder.random.NextDouble() * 2 - 1,
                            (float)ReferenceHolder.random.NextDouble() * 2 - 1
                        );
                        movementNoise *= noiseStrength;
                        noiseTimer = randomNoiseCalculationInterval;
                    }

                    if (scoreBar.GetValue() == 0)
                    {
                        StopReelingSounds();
                        AudioManager.PlayCue("fishCaught");
                        fishShadow.objectToDraw.AddEffect(new Scale(1.5f, .1f, fishShadow.objectToDraw));
                        minigameState = FishingMinigameState.CaughtFish;
                    }
                    else if (scoreBar.GetValue() == maxPoints)
                    {
                        StopReelingSounds();
                        AudioManager.PlayCue("fishingFailed");
                        minigameState = FishingMinigameState.FailedFishing;
                    }
                    waterTrailTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if (waterTrailTimer <= 0)
                    {
                        waterTrailTimer = waterTrailGenerationInterval;
                        Sprite waterTrail = new Sprite(fishShadow.position, new Rectangle(57, 96, 9, 9), "Art/UI/UI", "f", fishShadow.layer+.0001f).SetColor(waterTrailColor);
                        waterTrail.AddEffect(new Fade(2.5f, waterTrail, goBackToOriginalState: false));
                        waterTrail.AddEffect(new ScaleUp(2, 3, waterTrail, goBackToOriginalState: false));

                        waterTrail.LoadContent(Game1.contentManager);
                        waterTrails.Add(waterTrail);

                        waterTrails.RemoveAll(p => p.effects.Count == 0);
                    }

                    break;
            }
            if(minigameState != FishingMinigameState.CaughtFish||minigameState !=FishingMinigameState.FailedFishing)
            {

            }
            ManageMinigameAudio();
            canvas.Update(gameTime);
        }
    }
}

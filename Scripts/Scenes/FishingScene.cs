using System;
using System.Collections.Generic;
using Core.Components;
using Core.SceneManagement;
using Core.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Core;
using Core.UI.Elements;
using Fishing.Scripts.UI;
using Core.Audio;
using Core.Animations;
using Fishing.Scripts.BellsAndWhistles;
using System.Linq;
using Core.Debug;
using Core.Particles;
using Core.Effects;

namespace Fishing.Scripts.Scenes
{
    internal class FishingScene : IScene
    {

        public Sprite backgroundSprite { get; set; }
        public FishingBoat boat { get; set; }

        public Canvas uiCanvas { get; set; }

        public FishingResultsScreen fishingResultsScreen { get; set; }

        public HUD hud { get; set; }

        private Sprite[] oceanFloorDecorations;
        private Sprite[] clouds;
        private Sprite[] backgroundObjectsHolder;
        public Button goToRestaurantButton { get; set; }
        private float cloudMoveSpeed = 5f;

        private int minCloudYPos = 20;
        private int maxCloudYPos = 0;
        private float minTimeBetweenRandomBackgroundObjectGeneration=15;
        private float timer;

        private float waveScrollX = 0;
        private Texture2D scrollingWaves;

        private InputField inputField;
        public FishingScene(string name, bool isActive = false, bool isDrawing = false)
            : base(name, isActive, isDrawing)
        {

            uiCanvas = new Canvas("fishingSceneCanvas", true);
            hud = new HUD(Vector2.Zero, Vector2.Zero, Layer.UI, uiCanvas).SetActive(true);
            boat = new FishingBoat(new Vector2(0, 51), new Vector2(50, 51));
            fishingResultsScreen = new FishingResultsScreen(new Vector2(31, 46), new Vector2(66, 12), Layer.Overlay, 0, uiCanvas);
            fishingResultsScreen.name = "fishingResultsScreen";
            SimplifiedSpriteJsonRepresentation[] backgroundSprites = FileWriter.ReadJson<SimplifiedSpriteJsonRepresentation[]>(Game1.contentManager.RootDirectory + "/Data/Settings/backgroundObjects.json", false);
            backgroundObjectsHolder = new Sprite[backgroundSprites.Length];
            for (int i = 0; i < backgroundSprites.Length; i++)
            {
                backgroundObjectsHolder[i] = backgroundSprites[i].GetSprite();
            }
            //randomBackgroundStuff = new List<BackgroundMovingObject>();
           /* testParticles = new ParticleEmmiter(new Particle(Vector2.Zero, sprite: new Sprite(Vector2.Zero, new Rectangle(4, 5, 1, 1), "Art/UI/bodyParts", layer: Layer.AlwaysOnTop)),new Rectangle(10, 10, 1, 1),Game1.contentManager,2);
            testParticles.particleTemplate.AddEffect(new Move(new Vector2(1, 0), 5, testParticles.particleTemplate.objectToDraw, goBackToOriginalState: false));*/

            backgroundSprite = new Sprite(Vector2.Zero, new Vector2(128), Vector2.Zero, "Art/Backdrops/Ocean", "oceanBackground", layer: Layer.Backdrop);
            goToRestaurantButton = new Button(new Sprite(new Vector2(116, 116), new Vector2(10, 10), new Vector2(18, 19), "Art/UI/UI", layer: Layer.UI), true, "click").SetOnButtonCLickAction(OnRestaurantButtonClick);
            inputField = new InputField(Vector2.One + new Vector2(1000), new Vector2(25, 10), 0, uiCanvas, true, Game1.Font_24);

            // uiCanvas.AddUIELement(fishingResultsScreen);
            uiCanvas.AddUIELement(hud);
            components.Add(backgroundSprite);
            components.Add(boat);
            uiCanvas.AddClickableElement(goToRestaurantButton);
            uiCanvas.AddClickableElement(inputField);

            GenerateSeafloor();
            GenerateClouds(6);

            Game1.disableHUDGloballyEvent += OnHUDDisable;
            Game1.enableHUDGloballyEvent+= OnHUDEnable;
            InputManager.OnKeyboardPressEvent += Onkeyboard;

        }
        public override IScene SetActive(bool active)
        {
            uiCanvas.SetActive(active);
            if (active) { AudioManager.PlaySong("ocean_waves", Game1.stateManager.currentScene.name,true); ; }

                return base.SetActive(active);
        }
        public override IScene SetDrawing(bool drawing)
        {
            uiCanvas.SetDrawing(drawing);
            return base.SetDrawing(drawing);
        }
        public void OnRestaurantButtonClick()
        {
            if (boat.fishingState != FishingState.BoatIsMoving && boat.fishingState != FishingState.FishingMinigame && boat.fishingState != FishingState.FishingResults)
                Game1.stateManager.SetActive(true, "restaurantScene");
        }
        private void Onkeyboard(Object o,KeyboardInputEventArgs e)
        {
            if (e.keys.Contains(Microsoft.Xna.Framework.Input.Keys.M))
            {
                GenerateBackgroundObject();
            }
        }
        public void OnHUDDisable(Object o, EventArgs e) => hud.SetActive(false);
        public void OnHUDEnable(Object o, EventArgs e) => hud.SetActive(true);
        private void GenerateSeafloor(int maxSeaweed = 10,int maxRocks = 4)
        {
            Rectangle[] seaweeDimensions = new Rectangle[] {new Rectangle(12,18,12,21),new Rectangle(11,39,11,17),new Rectangle(9,56,9,14)/*,new Rectangle(22,14,3,10),new Rectangle(25,14,5,14)*/ };
            Rectangle[] rockDimensions = new Rectangle[] { new Rectangle(30, 14, 3, 2), new Rectangle(33, 14, 5, 3) };
            oceanFloorDecorations = new Sprite[maxSeaweed + maxRocks];
            int currentSeaweed = 0;
            int currentRocks = 0;
            Vector2 positionToSpawn = new Vector2(9, 126);
            for (int i = 0; i < oceanFloorDecorations.Length; i++)
            {
                float randomNum = (float)ReferenceHolder.random.NextDouble();
                
                if (randomNum <= .65f&&currentSeaweed<maxSeaweed)
                {
                    int index = ReferenceHolder.random.Next(0, seaweeDimensions.Length);
                    oceanFloorDecorations[i] = new Sprite(positionToSpawn, seaweeDimensions[index], "Art/Props/enviroment", $"seaweed_{currentSeaweed}", Layer.Entity-.0001f,
                        new Animation("move",1,
                            new Rectangle(seaweeDimensions[index].X, seaweeDimensions[index].Y, seaweeDimensions[index].Width, seaweeDimensions[index].Height),
                            new Rectangle(seaweeDimensions[index].X + seaweeDimensions[index].Width, seaweeDimensions[index].Y , seaweeDimensions[index].Width, seaweeDimensions[index].Height),
                            new Rectangle(seaweeDimensions[index].X, seaweeDimensions[index].Y, seaweeDimensions[index].Width, seaweeDimensions[index].Height),
                            new Rectangle(seaweeDimensions[index].X - seaweeDimensions[index].Width, seaweeDimensions[index].Y, seaweeDimensions[index].Width, seaweeDimensions[index].Height)
                        )
                        
                        ).SetOrigin(Origin.BottomCenter);
                    oceanFloorDecorations[i].SetOrigin(oceanFloorDecorations[i].origin - (Vector2.One*2));
                    currentSeaweed++;
                    oceanFloorDecorations[i].PlayAnimation("move");
                }else if(randomNum > .65f&&currentRocks < maxRocks)
                {
                    oceanFloorDecorations[i] = new Sprite(positionToSpawn, rockDimensions[ReferenceHolder.random.Next(0, rockDimensions.Length )], "Art/Props/enviroment", $"rock_{currentRocks}", Layer.Entity - .0001f).SetOrigin(Origin.BottomCenter);
                    currentRocks++;
                }
                else
                {
                    int randomSeaweed = ReferenceHolder.random.Next(0, seaweeDimensions.Length);
                    oceanFloorDecorations[i] = currentSeaweed < maxSeaweed ? 
                        new Sprite(positionToSpawn, seaweeDimensions[randomSeaweed], "Art/Props/enviroment", $"seaweed_{currentSeaweed+=1}", Layer.Entity - .0001f, 
                            new Animation("move", 1,
                                new Rectangle(seaweeDimensions[randomSeaweed].X, seaweeDimensions[randomSeaweed].Y, seaweeDimensions[randomSeaweed].Width, seaweeDimensions[randomSeaweed].Height),
                                new Rectangle(seaweeDimensions[randomSeaweed].X + seaweeDimensions[randomSeaweed].Width, seaweeDimensions[randomSeaweed].Y, seaweeDimensions[randomSeaweed].Width, seaweeDimensions[randomSeaweed].Height),
                                new Rectangle(seaweeDimensions[randomSeaweed].X, seaweeDimensions[randomSeaweed].Y, seaweeDimensions[randomSeaweed].Width, seaweeDimensions[randomSeaweed].Height),
                                new Rectangle(seaweeDimensions[randomSeaweed].X - seaweeDimensions[randomSeaweed].Width, seaweeDimensions[randomSeaweed].Y, seaweeDimensions[randomSeaweed].Width, seaweeDimensions[randomSeaweed].Height)
                        )).SetOrigin(Origin.BottomCenter) :
                        new Sprite(positionToSpawn, rockDimensions[ReferenceHolder.random.Next(0, rockDimensions.Length )], "Art/Props/enviroment", $"rock_{currentRocks+=1}", Layer.Entity - .0001f).SetOrigin(Origin.BottomCenter);
                    if (oceanFloorDecorations[i].name == "seaweed_" + currentSeaweed)
                    {
                        oceanFloorDecorations[i].PlayAnimation("move");
                    }
                }

                positionToSpawn += new Vector2(oceanFloorDecorations[i].name.StartsWith("seaweed")? oceanFloorDecorations[i].size.X-2 : oceanFloorDecorations[i].size.X + ReferenceHolder.random.Next(1, 5),0);
                positionToSpawn = new Vector2(positionToSpawn.X, 125 + ReferenceHolder.random.Next(0, 2));

                oceanFloorDecorations[i].LoadContent(Game1.contentManager);
            }


        }

        private void GenerateClouds (int cloudCount)
        {
            Rectangle[] cloudBounds = new Rectangle[] { new Rectangle(0, 0, 27, 14) ,new Rectangle(27,0,16,10),new Rectangle(43,0,15,10)};

            clouds = new Sprite[cloudCount];
            for (int i = 0; i < cloudCount; i++)
            {
                clouds[i] = new Sprite(new Vector2(-20+((i * 25)+ReferenceHolder.random.Next(-3,4)), ReferenceHolder.random.Next(maxCloudYPos,minCloudYPos)), cloudBounds[ReferenceHolder.random.Next(0, 3)], "Art/Props/enviroment", "cloud", Layer.Entity-.000001f);
                clouds[i].LoadContent(Game1.contentManager);
                clouds[i].SetTransparency(.95f);
                components.Add(clouds[i]);
            }
        }
        private void OnBackgroundObjectDestroyed(Object o,EventArgs e)
        {
            components.Remove(o as IComponent);
        }
        private void GenerateBackgroundObject()
        {

            BackgroundMovingObject @object = new BackgroundMovingObject(new Sprite(backgroundObjectsHolder[1]).setPosition(new Vector2(120,30)), Direction.Left, backgroundObjectsHolder[1].name);
            @object.LoadContent(Game1.contentManager);
            @object.OnDestroyEvent += OnBackgroundObjectDestroyed;
            components.Add(@object);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(scrollingWaves, Vector2.Zero, new Rectangle(-(int)waveScrollX, 0, 128, 128), Color.White, 0, Vector2.Zero, 1, SpriteEffects.None, Layer.Game);
            foreach (var item in oceanFloorDecorations)
                {
                    item.Draw(spriteBatch);
                }
                components.ForEach(p => p.Draw(spriteBatch));

        }

        public override void DrawUI(SpriteBatch spriteBatch)
        {
                fishingResultsScreen.Draw(spriteBatch);
                uiCanvas.Draw(spriteBatch);
        }

        public override void LoadContent(ContentManager contentManager)
        {
            components.ForEach(p=>p.LoadContent(contentManager));
            goToRestaurantButton.LoadContent(contentManager);
            scrollingWaves = contentManager.Load<Texture2D>("Art/Backdrops/waves");
            uiCanvas.LoadContent(contentManager);
            backgroundObjectsHolder.ToList().ForEach(p => p.LoadContent(contentManager));
        }

        public override void Update(GameTime gameTime)
        {
            waveScrollX += 11f * (float)gameTime.ElapsedGameTime.TotalSeconds;
                fishingResultsScreen.Update(gameTime);
                uiCanvas.Update(gameTime);
                hud.Update(gameTime);
                components.ToList().ForEach(p => p.Update(gameTime));
                foreach (var item in oceanFloorDecorations)
                {
                    item.Update(gameTime);
                }
                foreach (var item in clouds)
                {
                    item.position += new Vector2(cloudMoveSpeed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if(item.position.X +item.size.X >128+item.size.X)
                    {
                        item.position = new Vector2(-item.size.X, ReferenceHolder.random.Next(maxCloudYPos, minCloudYPos));
                    }
                }
            timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if(timer <= 0)
            {
                timer = minTimeBetweenRandomBackgroundObjectGeneration;
                GenerateBackgroundObject();
            }
        }

        public override void DrawText(SpriteBatch spriteBatch)
        {
                uiCanvas.DrawText(spriteBatch);
        }
    }
}

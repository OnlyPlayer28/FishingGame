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
using Fishing.Scripts.Ambience;

namespace Fishing.Scripts.Scenes
{
    internal class FishingScene : IScene
    {

        public Sprite backgroundSprite { get; set; }
        private Line skybox;
        public FishingBoat boat { get; set; }
        public Canvas uiCanvas { get; set; }
        public FishingResultsScreen fishingResultsScreen { get; set; }
        public HUD hud { get; set; }

        private List<Sprite> oceanFloorDecorations;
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

        public static List<SeaplantSpawnPoint> seafloorFaunaSpawns;
        public static List<SeaPlant> seafloorFauna;
        private ParticleEmmiter waterBubbles;
        private Color cloudDayTimeColor = Color.White;
        private Color cloudNighTimeColor = new Color(57, 74, 80);

        private BackgroundObjectEmitter backgroundObjectEmitter;
        public FishingScene(string name, bool isActive = false, bool isDrawing = false)
            : base(name, isActive, isDrawing)
        {
            seafloorFauna = FileWriter.ReadJson<List<SeaPlant>>(Game1.contentManager.RootDirectory + "/Data/Settings/BellsAndWhistles/seafloorFlora.json");
            seafloorFaunaSpawns = FileWriter.ReadJson<List<SeaplantSpawnPoint>>(Game1.contentManager.RootDirectory + "/Data/Settings/BellsAndWhistles/seafloorFloraSpawnPoints.json");

            Particle particle = new Particle(new Sprite(Vector2.Zero, LineTool.pointTexture, layer: Layer.Entity).SetColor(new Color(164,221,219)).SetTransparency(.8f));
            particle.sprite.AddEffect(new Move(new Vector2(0, -1), 20f, particle.sprite, goBackToOriginalState: false,speed:3f));
            particle.sprite.AddEffect(new Fade(10,particle.sprite,10,goBackToOriginalState:false));
            waterBubbles = new ParticleEmmiter(particle, new Rectangle(0, 111, 128, 1), Game1.contentManager,.8f);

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

            backgroundSprite = new Sprite(Vector2.Zero, new Vector2(128), Vector2.Zero, "Art/Backdrops/Ocean", "oceanBackground", layer: Layer.Backdrop);
            skybox = new Line(Vector2.Zero,new Vector2(128,51),Color.White,Layer.Backdrop-.001f);
            goToRestaurantButton = new Button(new Sprite(new Vector2(116, 116), new Vector2(10, 10), new Vector2(18, 19), "Art/UI/UI", layer: Layer.UI), true, "click").SetOnButtonCLickAction(OnRestaurantButtonClick);
            inputField = new InputField(Vector2.One + new Vector2(1000), new Vector2(25, 10), 0, uiCanvas, true, Game1.Font_Big);
            backgroundObjectEmitter = new BackgroundObjectEmitter(Game1.contentManager.RootDirectory + "/Data/Settings/fishingBackgroundObjects.json", components, 10,20, Layer.Entity);

            uiCanvas.AddUIELement(hud);
            components.Add(backgroundSprite);
            components.Add(boat);
            components.Add(skybox);
            components.Add(waterBubbles);
            uiCanvas.AddClickableElement(goToRestaurantButton);
            uiCanvas.AddClickableElement(inputField);

            GenerateSeafloor(out oceanFloorDecorations);
            GenerateClouds(6);

            Game1.disableHUDGloballyEvent += OnHUDDisable;
            Game1.enableHUDGloballyEvent+= OnHUDEnable;
            InputManager.OnKeyboardPressEvent += Onkeyboard;
            DayNightSystem.OnHourPassEvent += OnHourPass;
            waterBubbles.Start();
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
        public static void GenerateSeafloor(out List<Sprite> listOfSeafloorItems,float baseLayer = Layer.Entity)
        {

            listOfSeafloorItems = new List<Sprite>();
            int y = 0;
            foreach (var item in seafloorFaunaSpawns)
            {
                SeaPlant[] eligiblePlantsForSpawn= seafloorFauna.Where(p => p.plantType == item.seaplantType).ToArray();
                listOfSeafloorItems.Add(eligiblePlantsForSpawn[ReferenceHolder.random.Next(0, eligiblePlantsForSpawn.Count())].GetSprite(item.spawnPoint, (baseLayer - .000001f)+(.000001f*y)));
                listOfSeafloorItems.Last().SetOrigin(Origin.BottomCenter);
                listOfSeafloorItems.Last().LoadContent(Game1.contentManager);
                listOfSeafloorItems.Last().PlayAnimation("move");
                y++;
            }

        }
        private void OnHourPass(Object o,DateEventArgs e)
        {
            if (6<=e.date.hours&&e.date.hours<=19)
            {
                foreach (var item in clouds)
                {
                    item.color = cloudDayTimeColor;
                }
            }
            else 
            {
                foreach (var item in clouds)
                {
                    item.color = cloudNighTimeColor;
                }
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

            /*BackgroundMovingObject @object = new BackgroundMovingObject(new Sprite(backgroundObjectsHolder[0]).setPosition(new Vector2(120,30)), Direction.Left, backgroundObjectsHolder[1].name);
            @object.LoadContent(Game1.contentManager);
            @object.OnDestroyEvent += OnBackgroundObjectDestroyed;
            components.Add(@object);*/
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(scrollingWaves, Vector2.Zero, new Rectangle(-(int)waveScrollX, 0, 128, 128), Color.White, 0, Vector2.Zero, 1, SpriteEffects.None, Layer.Entity-.0000001f);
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
            skybox.color = AmbienceManager.currentSkyboxColor;
            backgroundObjectEmitter.Update(gameTime);
            waveScrollX += 11f * (float)gameTime.ElapsedGameTime.TotalSeconds;
                fishingResultsScreen.Update(gameTime);
                uiCanvas.Update(gameTime);
                hud.Update(gameTime);
                components.ToList().ForEach(p => p.Update(gameTime));
                foreach (var item in oceanFloorDecorations.ToList())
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

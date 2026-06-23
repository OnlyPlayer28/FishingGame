using Core;
using Core.Audio;
using Core.Components;
using Core.Debug;
using Core.Effects;
using Core.Particles;
using Core.SceneManagement;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.Ambience;
using Fishing.Scripts.SaveSystem;
using Fishing.Scripts.UI.PauseScreenMenus;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Scenes
{
    internal class MainMenuState : IScene
    {
        private Canvas uiCanvas;
        private Button playButton;
        private Button settingsButton;
        private Button exitButton;
        private Sprite backgroundSprite;
        private Button savesButton;
        private Texture2D scrollingWaves;

        private SettingsMenu settingsMenu;
        private SaveMenu saveMenu;

        private float waveScrollX = 0;
        private List<Sprite> oceanFloorDecorations;
        private ParticleEmmiter waterBubbles;
        private Sprite[] clouds;

        private float cloudMoveSpeed = 5f;
        private int minCloudYPos = 20;
        private int maxCloudYPos = 0;

        private ParticleEmmiter cloudDestroyedPartcileEmmiter;
        public MainMenuState(string name, bool isActive = false, bool isDrawing = false) 
            : base(name, isActive, isDrawing)
        {
            uiCanvas = new Canvas("mainMenuCanvas", isActive);
            playButton = new Button(new Vector2(54,49), new Vector2(20, 10), Layer.UI, "playButton",onClickSound:"click").SetSimpleSprite(Helper.HexToRgb("#542424"), Helper.HexToRgb("#6e3b34")).SetHighlightColor(Color.Gray);
            playButton.SetButtonText(Game1.GetLocalizedText("MainMenuPlay"), Color.White, Game1.Font_Big);
            savesButton = new Button(new Rectangle(54, 60, 20, 10), ReferenceHolder.DarkBrown, ReferenceHolder.Brown, Layer.UI, "savesButton", true, "click").SetButtonText(Game1.GetLocalizedText("MainMenuSaves"), Color.White, Game1.Font_Big);
            settingsButton = new Button(new Rectangle(53, 71 , 22, 10), ReferenceHolder.DarkBrown, ReferenceHolder.Brown, Layer.UI, "settingsButton", onClickSound: "click");
            settingsButton.SetButtonText(Game1.GetLocalizedText("MainMenuSettings"), Color.White, Game1.Font_Big);
            exitButton = new Button(new Rectangle(54, 82, 20, 10), ReferenceHolder.DarkBrown, ReferenceHolder.Brown, Layer.UI, "exitButton", onClickSound: "click");
            exitButton.SetButtonText(Game1.GetLocalizedText("MainMenuExit"), Color.White, Game1.Font_Big);
            backgroundSprite = new Sprite(Vector2.Zero, new Vector2(128), Vector2.Zero, "Art/Backdrops/Ocean", "oceanBackground", layer: Layer.Backdrop);

            Particle particle = new Particle(new Sprite(LineTool.pointTexture, layer: Layer.Entity).SetColor(new Color(164, 221, 219)).SetTransparency(.8f));
            particle.sprite.AddEffect(new Move(new Vector2(0, -1), 20f, particle.sprite, goBackToOriginalState: false, speed: 3f));
            particle.sprite.AddEffect(new Fade(10, particle.sprite, 10, goBackToOriginalState: false));
            waterBubbles = new ParticleEmmiter(particle, new Rectangle(0, 111, 128, 1), Game1.contentManager, .8f);

            Particle cloudParticle = new Particle(new Sprite(LineTool.pointTexture, layer: Layer.Entity));
            cloudParticle.AddEffect(new Move(Vector2.Zero, 1, cloudParticle.sprite, 15, goBackToOriginalState: false, randomDirection: true));
            cloudParticle.AddEffect(new Fade(1, cloudParticle.sprite, goBackToOriginalState:false));

            cloudDestroyedPartcileEmmiter = new ParticleEmmiter(cloudParticle, new Rectangle(20, 20, 1, 1), Game1.contentManager,0 ,ParticleSpawnMode.Burst,  20,false);

            uiCanvas.AddElement("MenuBackdrop", new Image(new Rect(Vector2.One, new Vector2(80,126), ReferenceHolder.DarkBrown, ReferenceHolder.Brown,Layer.UI+.001f),isActive:false));
            settingsMenu = new SettingsMenu(new Vector2(2),new Vector2(64),Layer.UI,uiCanvas);
            saveMenu = new SaveMenu(new Vector2(2), new Vector2(77), Layer.UI, uiCanvas,false);

            oceanFloorDecorations = new List<Sprite>();
            FishingScene.GenerateSeafloor(out oceanFloorDecorations);
            foreach (var item in oceanFloorDecorations)
            {
                uiCanvas.AddUIELement(new Image(item, true, true));
            }
            components.Add(backgroundSprite);

            uiCanvas.AddElement("MainPage", playButton, exitButton, settingsButton,savesButton);
            components.Add(waterBubbles);
            components.Add(cloudDestroyedPartcileEmmiter);

            playButton.OnButtonClickEvent += OnButtonClick;
            exitButton.OnButtonClickEvent += OnButtonClick;
            settingsButton.OnButtonClickEvent += OnButtonClick;
            savesButton.OnButtonClickEvent += OnButtonClick;
            InputManager.OnMouseClickEvent += OnMouseButtonClicked;
            SaveManager.OnSaveFileLoadedEvent += OnSaveLoaded;

            waterBubbles.Start();
            GenerateClouds(6);
        }
        private void OnSaveLoaded(Object o,SaveFileEventArgs e)
        {
            if (!isActive) { return; }
            Game1.stateManager.SetActive(true, e.saveFile.currentSceneName);
        }
        public override IScene SetActive(bool active)
        {
            if (active) { AudioManager.PlaySong("ocean_waves", Game1.stateManager.GetGameState<MainMenuState>().name, true); ; }
            uiCanvas.SetActive(active);
            return base.SetActive(active);
        }
        public override IScene SetDrawing(bool drawing)
        {
            uiCanvas.SetDrawing(drawing);
            return base.SetDrawing(drawing);
        }
        private void OnMouseButtonClicked(Object o,MouseInputEventArgs e)
        {
            if (e.mouseButton == MouseButton.Left)
            {
                if (clouds.Any(p => InputManager.GetMouseRect().Intersects(p.GetCollisionRect())))
                {
                    Sprite cloudClicked = clouds.Where(p => InputManager.GetMouseRect().Intersects(p.GetCollisionRect())).FirstOrDefault();
                    cloudDestroyedPartcileEmmiter.SetSpawningArea(Helper.GetRectFromVector2(cloudClicked.position+(cloudClicked.size/2), Vector2.One));
                    cloudDestroyedPartcileEmmiter.Start();
                    components.Remove(cloudClicked);
                }
            }
            if(e.mouseButton == MouseButton.Right)
            {
                MenuOpened(false);
            }
        }
        private void MenuOpened(bool opened)
        {
            if (opened)
            {
                uiCanvas.SetGroupElementsActive("MainPage", false);
                uiCanvas.SetGroupElementsActive("MenuBackdrop", true);
            }
            else
            {
                uiCanvas.SetGroupElementsActive("MainPage", true);
                uiCanvas.SetGroupElementsActive("MenuBackdrop", false);
                settingsMenu.SetActive(false);
                saveMenu.SetActive(false);
            }
        }
        public void OnButtonClick(Object o,ButtonEventArgs e)
        {
            if (!isActive) { return; }
            switch (e.buttonRef.name)
            {
                case "playButton":
                    Game1.stateManager.SetActive(true, "fishingScene");
                    break;
                case "exitButton":
                    Game1.exitGameEvent?.Invoke(this, EventArgs.Empty);
                    break;
                case "settingsButton":
                    settingsMenu.SetActive(true);
                    MenuOpened(true);
                    break;
                case "savesButton":
                    saveMenu.SetActive(true);
                    MenuOpened(true);
                    break;
                default:
                    break;
            }
        }
        public override void LoadContent(ContentManager contentManager)
        {
            scrollingWaves = contentManager.Load<Texture2D>("Art/Backdrops/waves");
            uiCanvas.LoadContent(contentManager);
            playButton.LoadContent(contentManager);
            backgroundSprite.LoadContent(contentManager);
            exitButton.LoadContent(contentManager);
            settingsButton.LoadContent(contentManager);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            
            spriteBatch.Draw(scrollingWaves, Vector2.Zero, new Rectangle(-(int)waveScrollX, 0, 128, 128), Color.White, 0, Vector2.Zero, 1, SpriteEffects.None, .69f);
            components.ForEach(p => p.Draw(spriteBatch));
        }

        public override void DrawText(SpriteBatch spriteBatch)
        {
            uiCanvas.DrawText(spriteBatch);
        }

        public override void DrawUI(SpriteBatch spriteBatch)
        {
            uiCanvas.Draw(spriteBatch);
        }

        private void GenerateClouds(int cloudCount)
        {
            Rectangle[] cloudBounds = new Rectangle[] { new Rectangle(0, 0, 27, 14), new Rectangle(27, 0, 16, 10), new Rectangle(43, 0, 15, 10) };

            clouds = new Sprite[cloudCount];
            for (int i = 0; i < cloudCount; i++)
            {
                clouds[i] = new Sprite(new Vector2(-20 + ((i * 25) + ReferenceHolder.random.Next(-3, 4)), ReferenceHolder.random.Next(maxCloudYPos, minCloudYPos)), cloudBounds[ReferenceHolder.random.Next(0, 3)], "Art/Props/enviroment", "cloud", Layer.Entity - .000001f);
                clouds[i].LoadContent(Game1.contentManager);
                clouds[i].SetTransparency(.95f);
                components.Add(clouds[i]);
            }
        }
        public override void Update(GameTime gameTime)
        {
            uiCanvas.Update(gameTime);
            waveScrollX += 11f * (float)gameTime.ElapsedGameTime.TotalSeconds;
            foreach (var item in clouds)
            {
                item.position += new Vector2(cloudMoveSpeed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (item.position.X + item.size.X > 128 + item.size.X)
                {
                    item.position = new Vector2(-item.size.X, ReferenceHolder.random.Next(maxCloudYPos, minCloudYPos));
                }
            }
            base.Update(gameTime);
        }
    }
}

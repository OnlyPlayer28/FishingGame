using Core;
using Core.Audio;
using Core.Components;
using Core.SceneManagement;
using Core.UI;
using Core.UI.Elements;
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
        private Image backgroundSprite;
        private Texture2D scrollingWaves;
        private SettingsMenu settingsMenu;

        private float waveScrollX = 0;
        private List<Sprite> oceanFloorDecorations;
        public MainMenuState(string name, bool isActive = false, bool isDrawing = false) 
            : base(name, isActive, isDrawing)
        {
            uiCanvas = new Canvas("canvas", true);
            playButton = new Button(new Vector2(54,49), new Vector2(20, 10), Layer.UI, "playButton",onClickSound:"click").SetSimpleSprite(Helper.HexToRgb("#542424"), Helper.HexToRgb("#6e3b34")).SetHighlightColor(Color.Gray);
            playButton.SetButtonText(Game1.GetLocalizedText("MainMenuPlay"), Color.White, Game1.Font_Big);
            settingsButton = new Button(new Rectangle(53, 60 , 22, 10), ReferenceHolder.DarkBrown, ReferenceHolder.Brown, Layer.UI, "settingsButton", onClickSound: "click");
            settingsButton.SetButtonText(Game1.GetLocalizedText("MainMenuSettings"), Color.White, Game1.Font_Big);
            exitButton = new Button(new Rectangle(54, 71, 20, 10), ReferenceHolder.DarkBrown, ReferenceHolder.Brown, Layer.UI, "exitButton", onClickSound: "click");
            exitButton.SetButtonText(Game1.GetLocalizedText("MainMenuExit"), Color.White, Game1.Font_Big);
            backgroundSprite = new Image(new Sprite(Vector2.Zero, new Vector2(128), Vector2.Zero, "Art/Backdrops/Ocean", "oceanBackground", layer: Layer.Backdrop), true, true);

            settingsMenu = new SettingsMenu(Vector2.Zero,new Vector2(64),0,uiCanvas);
            oceanFloorDecorations = new List<Sprite>();
            FishingScene.GenerateSeafloor(out oceanFloorDecorations);
            foreach (var item in oceanFloorDecorations)
            {
                uiCanvas.AddUIELement(new Image(item, true, true));
            }


            uiCanvas.AddClickableElement(playButton);
            uiCanvas.AddUIELement(backgroundSprite);
            uiCanvas.AddClickableElement(exitButton);
            uiCanvas.AddClickableElement(settingsButton);

            playButton.OnButtonClickEvent += OnMouseClick;
            exitButton.OnButtonClickEvent += OnMouseClick;
            settingsButton.OnButtonClickEvent += OnMouseClick;
            
        }
        public override IScene SetActive(bool active)
        {
            if (active) { AudioManager.PlaySong("ocean_waves", Game1.stateManager.currentScene.name, true); ; }
            return base.SetActive(active);
        }
        public void OnMouseClick(Object o,ButtonEventArgs e)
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
            base.Draw(spriteBatch);
        }

        public override void DrawText(SpriteBatch spriteBatch)
        {
            uiCanvas.DrawText(spriteBatch);
        }

        public override void DrawUI(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(scrollingWaves, Vector2.Zero, new Rectangle(-(int)waveScrollX, 0, 128, 128), Color.White, 0, Vector2.Zero, 1, SpriteEffects.None, Layer.Backdrop - .0001f);
            uiCanvas.Draw(spriteBatch);
        }


        public override void Update(GameTime gameTime)
        {
            uiCanvas.Update(gameTime);
            waveScrollX += 11f * (float)gameTime.ElapsedGameTime.TotalSeconds;
            base.Update(gameTime);
        }
    }
}

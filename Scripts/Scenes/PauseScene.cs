using Core;
using Core.Components;
using Core.Debug;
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
    public enum PauseMenuPages
    {
        Restaurant,
        Menu,
        Settings,
        Upgrades,
        Achievments,
        Saves,
        Exit
    }
    internal class PauseScene : IScene
    {
        private Rect backdrop;
        private Rect outline;
        private Canvas canvas;
        private Text currentPageText;
        private Button restaurantButton;
        private Button menuButton;
        private Button settingsButton;
        private Button exitButton;
        private Button upgradesButton;
        private Button savesButton;
        private Button achievmentsButton;

        private Line buttonsDevider;

        public IMenu[] pages { get; private set; } = new IMenu[7];
        private int currentPage = 0;

        public PauseScene(string name, bool isActive = false, bool isDrawing = false) 
            : base(name, isActive, isDrawing)
        {
            canvas = new Canvas("canvas", true);
            currentPageText = new Text(new Vector2((128 / 2) -14, 2), $"-={Game1.GetLocalizedText(PauseMenuPages.Restaurant.ToString())}=-", Color.White, Game1.Font_Big, layer: Layer.UI,isActive:true);
            restaurantButton = new Button(new Vector2(11, 11), new Vector2(11, 11), Layer.UI - .001f, PauseMenuPages.Restaurant.ToString(), true, "click").SetSimpleSprite(Helper.HexToRgb("#542424"), Helper.HexToRgb("#6e3b34")).SetButtonIcon(new Sprite(new Vector2(0), new Vector2(6, 7), new Vector2(13, 30), "Art/UI/UI", layer: Layer.UI - .01f),Game1.contentManager,new Vector2(2));
            menuButton = new Button(new Vector2(24, 11), new Vector2(11, 11), Layer.UI - .001f, PauseMenuPages.Menu.ToString(), true, "click").SetSimpleSprite(Helper.HexToRgb("#542424"), Helper.HexToRgb("#6e3b34")).SetButtonIcon(new Sprite(new Vector2(0), new Vector2(6, 7), new Vector2(7, 30), "Art/UI/UI", layer: Layer.UI - .01f),Game1.contentManager, new Vector2(2));
            settingsButton = new Button(new Vector2(50, 11), new Vector2(11, 11), Layer.UI - .001f, PauseMenuPages.Settings.ToString(), true, "click").SetSimpleSprite(Helper.HexToRgb("#542424"), Helper.HexToRgb("#6e3b34")).SetButtonIcon(new Sprite(new Vector2(0), new Vector2(7, 7), new Vector2(19, 30), "Art/UI/UI", layer: Layer.UI - .01f),Game1.contentManager, new Vector2(2));
            upgradesButton = new Button(new Vector2(37, 11), new Vector2(11, 11), Layer.UI - .001f, PauseMenuPages.Upgrades.ToString(), true, "click").SetSimpleSprite(Helper.HexToRgb("#542424"), Helper.HexToRgb("#6e3b34")).SetButtonIcon(new Sprite(new Vector2(0), new Vector2(5, 7), new Vector2(41, 30), "Art/UI/UI", layer: Layer.UI - .01f),Game1.contentManager, new Vector2(3,2));
            achievmentsButton = new Button(new Vector2(63, 11), new Vector2(11, 11), Layer.UI - .001f, PauseMenuPages.Achievments.ToString(), true, "click").SetSimpleSprite(Helper.HexToRgb("#542424"), Helper.HexToRgb("#6e3b34")).SetButtonIcon(new Sprite(new Vector2(0), new Vector2(7, 7), new Vector2(119, 54), "Art/UI/UI", layer: Layer.UI - .01f),Game1.contentManager, new Vector2(2,2));
            savesButton = new Button(new Vector2(76, 11), new Vector2(11, 11), Layer.UI - .001f, PauseMenuPages.Saves.ToString(), true, "click").SetSimpleSprite(Helper.HexToRgb("#542424"), Helper.HexToRgb("#6e3b34")).SetButtonIcon(new Sprite(new Vector2(0), new Vector2(6, 7), new Vector2(0, 96), "Art/UI/UI", layer: Layer.UI - .01f), Game1.contentManager, new Vector2(2, 2));
            exitButton = new Button(new Vector2(89, 11), new Vector2(11, 11), Layer.UI - .001f, PauseMenuPages.Exit.ToString(), true, "click").SetSimpleSprite(Helper.HexToRgb("#542424"), Helper.HexToRgb("#6e3b34")).SetButtonIcon(new Sprite(new Vector2(0), new Vector2(8, 7), new Vector2(26, 30), "Art/UI/UI", layer: Layer.UI - .01f), Game1.contentManager, new Vector2(2));

            canvas.AddElement("None", restaurantButton, menuButton, settingsButton, exitButton, upgradesButton, savesButton, achievmentsButton);
            canvas.AddElement("None",currentPageText);

            backdrop = new Rect(new Vector2(3,3), new Vector2(122, 122), Helper.HexToRgb("#542424"), true, Layer.UI).SetFillColor(Helper.HexToRgb("#6e3b34"));
            outline = new Rect(new Vector2(9,9), new Vector2(111, 114), Helper.HexToRgb("#a06f51"),  layer: Layer.UI-.00000001f);
            buttonsDevider = new Line(new Vector2(9, 23), new Vector2(111, 1), Helper.HexToRgb("#a06f51"), layer: Layer.UI - .00000001f);

            components.Add(backdrop);
            components.Add(outline);
            components.Add(buttonsDevider);

            LoadContent(Game1.contentManager);


            restaurantButton.OnButtonClickEvent += OnButtonClick;
            menuButton.OnButtonClickEvent += OnButtonClick;
            settingsButton.OnButtonClickEvent += OnButtonClick;
            exitButton.OnButtonClickEvent += OnButtonClick;
            upgradesButton.OnButtonClickEvent += OnButtonClick;
            achievmentsButton.OnButtonClickEvent += OnButtonClick;
            savesButton.OnButtonClickEvent += OnButtonClick;
            InputManager.OnMouseClickEvent += OnMouseClick;

            pages[0] = new RestaurantSettingsMenu(new Vector2(10,24),new Vector2(109),Layer.UI-.0001f,canvas);
            pages[1] = new RestaurantMenuSettings(new Vector2(10, 24), new Vector2(109), Layer.UI - .0001f, canvas);
            pages[2] = new SettingsMenu(new Vector2(10, 24), new Vector2(109), Layer.UI - .0001f, canvas);
            pages[3] = new UpgradesMenu(new Vector2(10, 24), new Vector2(109), Layer.UI - .0001f, canvas);
            pages[4] = new AchievmentsMenu(new Vector2(10, 24), new Vector2(109), Layer.UI - .0001f, canvas);
            pages[5] = new SaveMenu(new Vector2(10, 24), new Vector2(109), Layer.UI - .0001f, canvas);
            pages[6] = new ExitMenu(new Vector2(10, 24), new Vector2(109), Layer.UI - .0001f, canvas);

            pages[0].SetActive(true);


        }
        public override IScene SetDrawing(bool drawing)
        {
            canvas.SetDrawing(drawing);
            return base.SetDrawing(drawing);
        }
        public override IScene SetActive(bool active)
        {
            canvas.isActive = active;
            if (active) { Game1.disableHUDGloballyEvent?.Invoke(this, EventArgs.Empty); }
            else { Game1.enableHUDGloballyEvent?.Invoke(this, EventArgs.Empty); }
            return base.SetActive(active);
        }
        public override void LoadContent(ContentManager contentManager)
        {
            canvas.LoadContent(contentManager);
            base.LoadContent(contentManager);
        }
        public void OnButtonClick(Object o,ButtonEventArgs e)
        {
            currentPage = (int)Enum.Parse(typeof(PauseMenuPages),e.buttonRef.name);
            for (int i = 0; i < pages.Length; i++)
            {
                if(i == currentPage) { pages[i].SetActive(true); }
                else {  pages[i].SetActive(false); }
            }
            currentPageText.setPosition(new Vector2((backdrop.size.X-10-Game1.GetLocalizedTextLength(e.buttonRef.name))/2f,currentPageText.GetWorldPosition().Y));
            currentPageText.text = $"-={Game1.GetLocalizedText(e.buttonRef.name)}=-";
        }
        public void OnMouseClick(Object o,MouseInputEventArgs e)
        {
            if(isActive&& e.mouseButton is MouseButton.Right) {Game1.stateManager.SetActiveAndPause(!Game1.stateManager.GetGameState("pauseScene").isActive, "pauseScene"); }
        }
        public bool GetServingCustomersToggleState() => pages.ToList().OfType<RestaurantSettingsMenu>().First().openRestaurantToggle.GetValue();
        public override void Update(GameTime gameTime)
        {
            canvas.Update(gameTime);
            pages[currentPage].Update(gameTime);
            base.Update(gameTime);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }

        public override void DrawText(SpriteBatch spriteBatch)
        {
            canvas.DrawText(spriteBatch);
        }

        public override void DrawUI(SpriteBatch spriteBatch)
        {
            
            canvas.Draw(spriteBatch);
            pages[currentPage].Draw(spriteBatch);
        }
    }
}

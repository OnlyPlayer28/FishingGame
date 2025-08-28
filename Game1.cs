using Core.Cameras;
using Core.SceneManagement;
using Fishing.Scripts.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using Core;
using Core.Debug;
using Fishing.Scripts;
using Core.Components;
using System.Collections.Generic;
using System.Linq;
using Core.InventoryManagement;
using Fishing.Scripts.Food;
using Microsoft.Xna.Framework.Audio;
using Core.Audio;
using Fishing.Core.Components;
using Fishing.Scripts.Restaurant.Customers;
using Core.Localization;
using MonoSound;
using Fishing.Scripts.Restaurant;
using System.IO;
using Fishing.Scripts.Crafting;
using Fishing.Scripts.NotificationSystem;


namespace Fishing
{
    public class Game1 : Game
    {

        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        internal static ContentManager contentManager;


        private MainMenuState mainMenuState;
        private FishingScene fishingState;
        private RestaurantScene restaurantScene;
        internal static SceneManagement stateManager;
        private PauseScene pauseScene;
        private ShiftEndScene shiftEndScene;

        internal static CameraManager cameraManager;
        internal static Vector2 resolution = new Vector2(128*5, 128*5);

        public static float FPS { get; private set; }

        public static Player player { get; private set; }

        public static SpriteFont Font_36;
        public static SpriteFont Font_24;
        public static SpriteFont Font_12;
        public static SpriteFont Font_HUD;

        public static Color gold = new Color(192, 139, 59);

        public static bool isFocused { get; private set; }


        public static List<IAddableToInventory> itemRegistry;

        public static SoundEffect testEffect { get; set; }
        public static string debugText = "";


        internal DayNightSystem dayNightSystem;

        public static bool devMode = true;

        internal static EventHandler disableHUDGloballyEvent;
        internal static EventHandler enableHUDGloballyEvent;
        internal static EventHandler exitGameEvent;

        internal static LanguageFile currentLanguage { get; private set; }
        internal static int[] currentLanguageTextlength { get; private set; }
        public static List<string> allAvailableLanguages { get; private set; }

        internal static List<BodyPart> bodyParts { get; private set; }
        internal static EmotionSpriteContainer[] faceExpressions { get; private set; }

        #region ItemLoading
        /// <summary>
        /// Returns a new instance of an inventory item.
        /// </summary>
        /// <returns></returns>
        public static IAddableToInventory GetItem(int ID)
        {
            return ID == -1?new IAddableToInventory(-1,default,new Sprite(),0,Tags.None):(IAddableToInventory)itemRegistry.Where(p=>p.ID == ID).FirstOrDefault().Clone();
        }
        private static void LoadItemsIntoItemRegistry()
        {
            itemRegistry.AddRange(FileWriter.ReadJson<List<Fish>>(contentManager.RootDirectory + "/Data/Food/fish.json"));
            itemRegistry.AddRange(FileWriter.ReadJson<List<IAddableToInventory>>(contentManager.RootDirectory + "/Data/Food/consumables.json"));

            itemRegistry.OrderBy(p => p.ID);
        }
        #endregion ItemLoading
        #region Localization
        public static string GetLocalizedText(string ID,params string[] arguments)
        {
            if(currentLanguage is null) { return ""; }
            string text = currentLanguage.GetText(ID);
            try 
            {
                 return String.Format(text, arguments); 
            }
            catch(Exception)
            {
                return text;
            }
        }
        public static int GetLocalizedTextLength(string ID)
        {
            return -1;
        }
        private static void GenerateTextLengthForCurrentLanguage()
        {
            int[] length = new int[currentLanguage.translations.Count];
            int i = 0;
            foreach (var item in currentLanguage.translations)
            {
                length[i] =(int)(Font_24.MeasureString(GetLocalizedText(item.Key)).X);
                i++;
            }

            FileWriter.WriteJson(length, contentManager.RootDirectory + $"/Data/Localization/{currentLanguage.language_abr}_length.json",false);
        }
        private static void LoadTextLengthForCurrentLanguage()
        {
            int[] textLengthTemp = FileWriter.ReadJson<int[]>(contentManager.RootDirectory + $"/Data/Localization/{currentLanguage.language_abr}_length.json", false);
            if(textLengthTemp.Length != currentLanguage.translations.Count)
            {
                System.Diagnostics.Debug.WriteLine("regenerated text length.");
                GenerateTextLengthForCurrentLanguage();
                LoadTextLengthForCurrentLanguage();
                return;
            }
            currentLanguageTextlength = textLengthTemp;
        }
        public static void LoadLanguage(string lang_abr)
        {
            currentLanguage = null;
            currentLanguage = FileWriter.ReadJson<LanguageFile>(contentManager.RootDirectory + "/Data/Localization/" + lang_abr + ".json");
        }
        private static void LoadAllAvailableLanguages()
        {
            foreach (var item in Directory.GetFiles(contentManager.RootDirectory + @"\Data\Localization"))
            {
                try
                {
                    Object o = FileWriter.ReadJson<LanguageName>(item, false);
                    if (o is LanguageName) { allAvailableLanguages.Add((o as LanguageName).language); }
                    o = null;
                }
                catch (Exception)
                {
                    throw;
                }
            }
            foreach (var item in allAvailableLanguages)
            {
                System.Diagnostics.Debug.WriteLine("detected language: " + item);
            }
        }
        #endregion Localization
        public Game1()
        {
            FileWriter.SetAllowedTypesToDeserialize("Fishing","Core");
            allAvailableLanguages = new List<string>();
            itemRegistry = new List<IAddableToInventory>();

            _graphics = new GraphicsDeviceManager(this);
            _graphics.PreferredBackBufferWidth = (int)resolution.X; _graphics.PreferredBackBufferHeight =(int)resolution.Y;

            _graphics.IsFullScreen = true;
            _graphics.IsFullScreen = false;
            isFocused = true;
            IsMouseVisible = true;

            Content.RootDirectory = "Content";
            contentManager = new ContentManager(Content.ServiceProvider, Content.RootDirectory);

            CameraManager.AddCamera(new Camera(Vector2.Zero, 5, new Vector2(1600, 900), "mainCamera"));
            CameraManager.SetCurrentCamera("mainCamera");

            LoadAllAvailableLanguages();
            LoadLanguage("en");

            LoadItemsIntoItemRegistry();

            ControlsManager.SetupInputKeys(Content.RootDirectory + "/Data/Settings/controls.json");
            exitGameEvent += ExitGame;
        }

        protected override void Initialize()
        {
            base.Initialize();
            this.Activated += OnFocus;
            this.Deactivated += OnFocusLoss;
        }
        public void OnFocus(Object o,EventArgs e)
        {
            isFocused = true;
        }
        public void OnFocusLoss(Object o,EventArgs e)
        {
            isFocused = false;
            testEffect.Play();
        }
        public  void ExitGame(Object o, EventArgs e)
        {
            base.Exit();
        }
        protected override void OnExiting(object sender, EventArgs args)
        {
            AudioManager.Dispose();
            MonoSoundLibrary.DeInit();
            base.OnExiting(sender, args);
        }
        protected override void LoadContent()
        {

            LineTool.Initialize(GraphicsDevice);
            MonoSoundLibrary.Init(this);

            Font_36 = Content.Load<SpriteFont>("Fonts/Tuna");
            Font_24 = Content.Load<SpriteFont>("Fonts/Tuna_24");
            Font_12 = Content.Load<SpriteFont>("Fonts/Tuna_12");
            Font_HUD = Content.Load<SpriteFont>("Fonts/Tuna_HUD");
            LoadTextLengthForCurrentLanguage();

            testEffect = Content.Load<SoundEffect>("Audio/error");
            stateManager = new SceneManagement(gameWindowSize:resolution);
            player = new Player();

            dayNightSystem = new DayNightSystem(10, scenesToPauseTimeIn: new Type[] { typeof(MainMenuState) });
            DayNightSystem.SetTime(6, 0);

            pauseScene = new PauseScene("pauseScene");
            fishingState = new FishingScene("fishingScene");
            mainMenuState = new MainMenuState("mainMenuScene");
            restaurantScene = new RestaurantScene("restaurantScene");
            shiftEndScene = new ShiftEndScene("shiftEndScene");
            stateManager.AddScenes(mainMenuState, fishingState, restaurantScene, pauseScene, shiftEndScene);
            stateManager.SetActive(true, devMode ? "restaurantScene" : "mainMenuScene",false);

            _spriteBatch = new SpriteBatch(GraphicsDevice);
            stateManager.LoadContent(contentManager);
            CameraManager.LoadContent(contentManager);

            InputManager.OnKeyboardPressEvent += OnInput;

            for (int i = 0; i < 5; i++)
            {
                player.inventory.AddItem(i, 2);
            }

            player.restaurantManager.currentRestaurantMenu.AddMenuItem(4);

            bodyParts= FileWriter.ReadJson<List<BodyPart>>(Content.RootDirectory + "/Data/Settings/body_parts.json");
            faceExpressions = FileWriter.ReadJson<EmotionSpriteContainer[]>(Content.RootDirectory + "/Data/Settings/face_expressions.json");

        }

        public void OnInput(Object o,KeyboardInputEventArgs e)
        {
            if (e.keys.Contains(ControlsManager.GetInputKey("PAUSE")))
            {
                stateManager.SetActiveAndPause(!stateManager.GetGameState("pauseScene").isActive, "pauseScene");
            }
            else if (devMode&& e.keys.First() == Keys.L)
            {
                NotificationManager.AddNotification(new Notification("hi!", () => { System.Diagnostics.Debug.WriteLine("test one :)"); }, "this is a default description"));
                player.inventory.AddItem(1,1);
            }
            else if (devMode&&e.keys.First() == Keys.P)
            {
                NotificationManager.AddNotification(new Notification("today is monday", () => { System.Diagnostics.Debug.WriteLine("test two :)"); }, "this is a default description"));
                player.inventory.AddItem(1, -1);
            }
            else if (devMode && e.keys.First() == Keys.G)
            {
                NotificationManager.AddNotification(new Notification("bottle?", () => { System.Diagnostics.Debug.WriteLine("test two :)"); }, "this is a default description"));
                player.inventory.AddItem(1, -1);
            }
            else if (devMode && e.keys.First() == Keys.J)
            {
                NotificationManager.RemoveNotification("hi!");
                player.inventory.AddItem(1, -1);
            }
        }
        int previousScrollValue;
        protected override void Update(GameTime gameTime)
        {
            dayNightSystem.Update(gameTime);
            FPS = 1/(float)gameTime.ElapsedGameTime.TotalSeconds;

            AudioManager.Update(gameTime);
            player.Update(gameTime);

            CameraManager.Update(gameTime);
            stateManager.Update(gameTime);
            InputManager.Update(gameTime,isFocused);
            //debugText = "horizontalScrollWheelVal: "+Mouse.GetState().HorizontalScrollWheelValue+"\nscroll wheel value: "+ Mouse.GetState().HorizontalScrollWheelValue+"\nprevious:"+previousScrollValue;
            previousScrollValue = Mouse.GetState().ScrollWheelValue;
            debugText = (Mouse.GetState().Position/new Point(5)).ToString();
            base.Update(gameTime);
        }

        DepthStencilState depthStencilState = new DepthStencilState
        {
            DepthBufferEnable = true,
            DepthBufferWriteEnable = true,
            DepthBufferFunction = CompareFunction.LessEqual
        };
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(/*ClearOptions.Target,*/ Color.CornflowerBlue/*, 1, 0*/);
            //========== World rendering ==========
            _spriteBatch.Begin(SpriteSortMode.BackToFront, samplerState: SamplerState.PointWrap,transformMatrix: CameraManager.GetCurrentMatrix(),depthStencilState:depthStencilState, blendState: BlendState.AlphaBlend);
            stateManager.Draw(_spriteBatch);
            player.Draw(_spriteBatch);
            LineTool.Draw(_spriteBatch);
            _spriteBatch.End();
            //========== On canvas UI rendering ==========
            _spriteBatch.Begin(SpriteSortMode.BackToFront, transformMatrix: CameraManager.GetCurrentCamera().uiMatrix, samplerState: SamplerState.PointWrap, depthStencilState: depthStencilState, blendState: BlendState.AlphaBlend);
            stateManager.DrawUI(_spriteBatch);
            _spriteBatch.End();
            //========== Text rendering ==========
            _spriteBatch.Begin(SpriteSortMode.BackToFront, transformMatrix: CameraManager.GetCurrentCamera().textMatrix, samplerState: SamplerState.PointClamp, depthStencilState:depthStencilState);
            stateManager.DrawText(_spriteBatch);
            _spriteBatch.DrawString(Font_24, debugText is null?"":debugText, new Vector2(2, 2), Color.Black);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}

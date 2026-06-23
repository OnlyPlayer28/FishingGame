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
using System.IO;
using Fishing.Scripts.NotificationSystem;
using Fishing.Scripts.Crafting;
using Fishing.Scripts.BellsAndWhistles;
using Fishing.Scripts.UI;
using Fishing.Scripts.Newspaper;
using Fishing.Scripts.Ambience;
using Core.UI;
using Fishing.Scripts.SaveSystem;


namespace Fishing
{
    public class Game1 : Game
    {
        public const string gameVersion = "1.0.0";
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        internal static ContentManager contentManager;

        #region scenes
        internal static SceneManagement stateManager;
        private MainMenuState mainMenuState;
        private FishingScene fishingState;
        private RestaurantScene restaurantScene;
        private PauseScene pauseScene;
        private ShiftEndScene shiftEndScene;
        private GameOverScene gameOverScene;
        private SplashScreenScene splashScreenScene;
        #endregion scenes

        internal static CameraManager cameraManager;
        internal static Vector2 resolution = new Vector2(128*5, 128*5);
        public static float FPS { get; private set; }
        public static Player player { get; private set; }

        public static SpriteFont Font_Big;
        public static SpriteFont Font_Small;
        public static bool isFocused { get; private set; }

        public static List<IAddableToInventory> itemRegistry;
        public static SoundEffect testEffect { get; set; }
        public static string debugText = "";

        internal DayNightSystem dayNightSystem;

        public static bool devMode = false;

        internal static EventHandler disableHUDGloballyEvent;
        internal static EventHandler enableHUDGloballyEvent;
        internal static EventHandler exitGameEvent;

        #region language references
        internal static LanguageFile currentLanguage { get; private set; }
        internal static int[] currentLanguageTextlength { get; private set; }
        public static List<string> allAvailableLanguages { get; private set; }
        public static List<string> allAvailableLanguagesAbr { get; private set; }
        public static string languageAbrToSave { get; set; }
        #endregion language references
        internal static List<BodyPart> bodyParts { get; private set; }
        internal static EmotionSpriteContainer[] faceExpressions { get; private set; }
        internal static Letter letterTemplate;
        internal static Canvas defaultCanvas;

        private const int gameStartHour = 12;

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
            return (int)(currentLanguageTextlength[currentLanguage.translations.Keys.ToList().IndexOf(ID)] / CameraManager.GetCurrentCamera().zoom);
        }
        private static void GenerateTextLengthForCurrentLanguage()
        {
            int[] length = new int[currentLanguage.translations.Count];
            int i = 0;
            foreach (var item in currentLanguage.translations)
            {
                length[i] =(int)(Font_Big.MeasureString(GetLocalizedText(item.Key)).X);
                i++;
            }

            FileWriter.WriteJson(length, contentManager.RootDirectory + $"/Data/Localization/{currentLanguage.language_abr}_length.json",false);
        }
        private static void LoadTextLengthForCurrentLanguage()
        {
            int[] textLengthTemp = FileWriter.ReadJson<int[]>(contentManager.RootDirectory + $"/Data/Localization/{currentLanguage.language_abr}_length.json", false);
            if(textLengthTemp == null)
            {
                GenerateTextLengthForCurrentLanguage();
                textLengthTemp = FileWriter.ReadJson<int[]>(contentManager.RootDirectory + $"/Data/Localization/{currentLanguage.language_abr}_length.json", false);
            }
            if(textLengthTemp.Length != currentLanguage.translations.Count)
            {
                System.Diagnostics.Debug.WriteLine("regenerated text length.");
                GenerateTextLengthForCurrentLanguage();
                LoadTextLengthForCurrentLanguage();
                return;
            }
            System.Diagnostics.Debug.WriteLine("Loaded text length for language: " + currentLanguage.language_abr);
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
                    Object o = FileWriter.ReadJson<LanguageFile>(item, false);
                    if (o is LanguageFile) { allAvailableLanguages.Add((o as LanguageFile).language); allAvailableLanguagesAbr.Add((o as LanguageFile).language_abr); }
                    o = null;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }
        #endregion Localization
        public Game1()
        {
            FileWriter.SetAllowedTypesToDeserialize("Fishing","Core");
            allAvailableLanguages = new List<string>();
            allAvailableLanguagesAbr = new List<string>();
            itemRegistry = new List<IAddableToInventory>();

            _graphics = new GraphicsDeviceManager(this);
            _graphics.PreferredBackBufferWidth = (int)resolution.X; _graphics.PreferredBackBufferHeight =(int)resolution.Y;

            _graphics.IsFullScreen = true;
            _graphics.IsFullScreen = false;
            _graphics.PreferHalfPixelOffset = true;
            isFocused = true;
            IsMouseVisible = true;

            Content.RootDirectory = "Content";
            contentManager = new ContentManager(Content.ServiceProvider, Content.RootDirectory);

            CameraManager.AddCamera(new Camera(Vector2.Zero, 5, new Vector2(1600, 900), "mainCamera"));
            CameraManager.SetCurrentCamera("mainCamera");

            LoadAllAvailableLanguages();
            LoadLanguage(SaveManager.LoadUserSettings().language);
            languageAbrToSave = currentLanguage.language_abr;

            LoadItemsIntoItemRegistry();

            ControlsManager.SetupInputKeys(Content.RootDirectory + "/Data/Settings/controls.json");
            SaveManager.OnSaveFileLoadedEvent += OnSaveDataLoaded;
            exitGameEvent += ExitGame;

            _graphics.ApplyChanges();
        }
        private static void LoadUserSettings()
        {
            UserSettings settings = SaveManager.LoadUserSettings();
            AudioManager.SetSFXEnabled(settings.SFXToggle);
            AudioManager.SetMusicEnabled(settings.musicToggle);
            AudioManager.SetMusicVolume(settings.musicVolume);
            AudioManager.SetSFXVolume(settings.SFXVolume);
            player.SetTutorialEnabled(settings.isTutorialEnabled);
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
            SaveManager.SaveUserSettings();
            AudioManager.Dispose();
            MonoSoundLibrary.DeInit();
            base.OnExiting(sender, args);
        }
        protected override void LoadContent()
        {
            defaultCanvas = new Canvas("defaultCanvas", true);
            LineTool.Initialize(GraphicsDevice);
            MonoSoundLibrary.Init(this);

            Font_Big = Content.Load<SpriteFont>("Fonts/Tuna_24");
            Font_Small = Content.Load<SpriteFont>("Fonts/TunaSmall");
            LoadTextLengthForCurrentLanguage();

            DayNightSystem.SetTime(gameStartHour, 0);
            testEffect = Content.Load<SoundEffect>("Audio/error");
            stateManager = new SceneManagement(gameWindowSize:resolution);
            player = new Player();

            dayNightSystem = new DayNightSystem(15, scenesToPauseTimeIn: new Type[] { typeof(MainMenuState),typeof(GameOverScene) });

            letterTemplate = new Letter(new Vector2(3,15), new Vector2(122, 83), Layer.UI-.01f, new Canvas("", false), "", "", "");

            splashScreenScene = new SplashScreenScene("splashScreenScene");
            pauseScene = new PauseScene("pauseScene");
            fishingState = new FishingScene("fishingScene");
            mainMenuState = new MainMenuState("mainMenuScene");
            restaurantScene = new RestaurantScene("restaurantScene");
            shiftEndScene = new ShiftEndScene("shiftEndScene");
            gameOverScene = new GameOverScene("gameOverScene");
            stateManager.AddScenes(splashScreenScene,mainMenuState, fishingState, restaurantScene, pauseScene, shiftEndScene,gameOverScene);
            stateManager.SetActive(true, devMode ? "fishingScene" : "mainMenuScene", false);

            _spriteBatch = new SpriteBatch(GraphicsDevice);
            stateManager.LoadContent(contentManager);
            CameraManager.LoadContent(contentManager);

            InputManager.OnKeyboardPressEvent += OnInput;

            if (devMode)
            {
                for (int i = 0; i < itemRegistry.Count; i++)
                {
                    player.inventory.AddItem(i, 1);
                }
                player.GiveMoney(1000);
            }
            else
            {
                player.GiveMoney(250);
            }

            bodyParts= FileWriter.ReadJson<List<BodyPart>>(Content.RootDirectory + "/Data/Settings/body_parts.json");
            faceExpressions = FileWriter.ReadJson<EmotionSpriteContainer[]>(Content.RootDirectory + "/Data/Settings/face_expressions.json");


            LoadUserSettings();
        }
        private void OnSaveDataLoaded(Object o,SaveFileEventArgs e)
        {

        }
        public void OnInput(Object o,KeyboardInputEventArgs e)
        {
            if (e.keys.Contains(ControlsManager.GetInputKey("PAUSE")))
            {
                if(stateManager.GetActiveGameState().name == "mainMenuScene"|| stateManager.GetActiveGameState().name == "gameOverScene" || stateManager.GetActiveGameState().name == "shiftEndScene")
                {
                    return;
                }
                stateManager.SetActiveAndPause(!stateManager.GetGameState("pauseScene").isActive, "pauseScene");
            }
            else if (devMode&& e.keys.First() == Keys.L)
            {
                Game1.player.GiveMoney(100);
            }
            else if (devMode&&e.keys.First() == Keys.P)
            {
                Game1.player.GiveMoney(-100);
            }
            else if (devMode && e.keys.First() == Keys.M)
            {
                player.inventory.AddItem(0, 1);
            }else if(devMode && e.keys.First() == Keys.NumPad0)
            {
                System.Diagnostics.Debug.WriteLine("saved game");
               // SaveManager.SaveGame();
            }
            else if (devMode && e.keys.First() == Keys.NumPad1)
            {
                System.Diagnostics.Debug.WriteLine("loaded game");
               // SaveManager.LoadGame();
            }
        }
        protected override void Update(GameTime gameTime)
        {
            defaultCanvas.Update(gameTime);
            dayNightSystem.Update(gameTime);
            FPS = 1/(float)gameTime.ElapsedGameTime.TotalSeconds;

            AudioManager.Update(gameTime);
            player.Update(gameTime);

            AmbienceManager.Update(gameTime);
            CameraManager.Update(gameTime);
            stateManager.Update(gameTime);
            InputManager.Update(gameTime,isFocused);
            debugText = "";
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
            GraphicsDevice.Clear(/*ClearOptions.Target,*/ Color.Yellow/*, 1, 0*/);
            //========== World rendering ==========
            _spriteBatch.Begin(SpriteSortMode.BackToFront, samplerState: SamplerState.PointWrap,transformMatrix: CameraManager.GetCurrentMatrix(),depthStencilState:depthStencilState, blendState: BlendState.AlphaBlend);
            stateManager.Draw(_spriteBatch);
            player.Draw(_spriteBatch);
            LineTool.Draw(_spriteBatch);
            _spriteBatch.End();
            //========== On canvas UI rendering ==========
            _spriteBatch.Begin(SpriteSortMode.BackToFront, transformMatrix: CameraManager.GetCurrentCamera().uiMatrix, samplerState: SamplerState.PointClamp, depthStencilState: depthStencilState, blendState: BlendState.AlphaBlend);
            stateManager.DrawUI(_spriteBatch);
            defaultCanvas.Draw(_spriteBatch);
            _spriteBatch.End();
            //========== Text rendering ==========
            _spriteBatch.Begin(SpriteSortMode.BackToFront, transformMatrix: CameraManager.GetCurrentCamera().textMatrix, samplerState: SamplerState.PointClamp, depthStencilState:depthStencilState);
            stateManager.DrawText(_spriteBatch);
            defaultCanvas.DrawText(_spriteBatch);
            _spriteBatch.DrawString(Font_Big, debugText is null?"":debugText, new Vector2(2, 2), Color.Black);
            _spriteBatch.End();


            base.Draw(gameTime);
        }
    }
}

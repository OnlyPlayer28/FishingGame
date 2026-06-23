using Core;
using Core.Audio;
using Core.Components;
using Core.Debug;
using Core.Effects;
using Core.Particles;
using Core.SceneManagement;
using Core.UI;
using Core.UI.Elements;
using Fishing.Core;
using Fishing.Scripts.Ambience;
using Fishing.Scripts.BellsAndWhistles;
using Fishing.Scripts.Crafting;
using Fishing.Scripts.Newspaper;
using Fishing.Scripts.NotificationSystem;
using Fishing.Scripts.SaveSystem;
using Fishing.Scripts.UI;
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
    internal class RestaurantScene : IScene
    {
        private Sprite backdrop;
        private Sprite tree;
        private Sprite counter;
        private Sprite window;
        private Sprite skybox;
        private Sprite windowView;
        private Sprite warningSign;
        private Plant cactus;
        private Plant tallPlant;
        private Sprite displayCounterWindow;
        private Image[] displayCounterSlots;
        private Sprite mailman;
        private Sprite[] clouds;
        private Rect ovenLight;
        private OpenCloseSign openSign;
        private ParticleEmmiter fryerParticles;
        private ParticleEmmiter leafParticles;
        private Image tippingJarMoney;
        public Canvas uiCanvas { get; private set; }
        private Button goToOceanButton;
        private Button inventoryButton;
        private Button cuttingBoardButton;
        private Button displayCounterButton;
        private Button fryerButton;
        private Button cashRegister;
        private Button tippingJar;
        private Button ovenButton;

        public InventoryScreen inventoryScreen { get; private set; }
        public CuttingBoardScreen cuttingBoardScreen { get; private set; }
        public DisplayCounterScreen displayCounterScreen { get; private set; }
        public FryerScreen fryerScreen { get; private set; }
        public OvenScreen ovenScreen { get; private set; }
        private NewspaperMenu newspaperMenu;
        internal List<IMenu> openableMenus { get; set; }
        private string[] restaurantTracks;
        public HUD hud { get; set; }

        private int postmanArrivalHour = 6;
        private int postamnDepartureHour = 9;

        private int minCloudYPos = 18;
        private int maxCloudYPos = 10;
        private float cloudMoveSpeed = 2f;

        #region Initialization
        private void InitializeSprites()
        {
            tree = new Sprite(new Vector2(100, 13), new Rectangle(118, 0, 10, 27), "Art/Backdrops/Windows", layer: Layer.Backdrop - .00001625f);
            cactus = new Plant(new Vector2(16, 71), Layer.Overlay, PlantType.Cactus);
            tallPlant = new Plant(new Vector2(19, 31), Layer.Backdrop-.0000201f, PlantType.PottedPlantTall);
            backdrop = new Sprite(Vector2.Zero, new Vector2(128, 74), Vector2.Zero, "Art/Backdrops/restaurant", layer: Layer.Backdrop - .00002f);
            counter = new Sprite(new Vector2(0,74), new Vector2(128, 54), new Vector2(0,74), "Art/Backdrops/restaurant", layer: Layer.Backdrop - .000022f);
            windowView = new Sprite(new Vector2(18, 13), new Vector2(92, 39), new Vector2(2, 2), "Art/Backdrops/Windows", layer: Layer.Backdrop - .000016f);
            skybox = new Sprite(new Vector2(18, 13), new Vector2(94, 13), new Vector2(2, 54), "Art/Backdrops/window_overlay", layer: Layer.Backdrop - .000015f);
            mailman = new Sprite(new Vector2(8, 34 + 34), new Rectangle(0, 0, 26, 40), "Art/Characters/characters", "", Layer.Backdrop - .000021f).SetTransparency(0);
            window = new Sprite(new Vector2(18, 13), new Vector2(92, 39), new Vector2(2, 2), "Art/Backdrops/window_overlay", layer: Layer.Backdrop - .000017f).SetColor(Helper.HexToRgb("#43546e")).SetTransparency(.25f);
            displayCounterWindow = new Sprite(new Vector2(24, 68), new Rectangle(0, 39, 39, 13), "Art/Backdrops/window_overlay", layer:Layer.Overlay-.0000001f).SetColor(Helper.HexToRgb("#43546e")).SetTransparency(.25f);
            warningSign = new Sprite(new Vector2(83, 73), new Rectangle(10, 9, 3, 9), "Art/UI/UI", layer: Layer.Overlay).SetTransparency(0);
            displayCounterSlots = new Image[1];
            openSign = new OpenCloseSign(new Vector2(44, 27));
            ovenLight = new Rect(new Vector2(31,103), new Vector2(29, 3), new Color(232,193,112), true, Layer.Overlay - .0001f);
            Particle particle = new Particle(new Sprite(LineTool.pointTexture, layer: Layer.Overlay - .0001f).SetColor(new Color(232,193,112)));
            particle.AddEffect(new Move(new Vector2(0 ,- 1), .12f, particle.sprite, 40, goBackToOriginalState: false));
            particle.AddEffect(new Fade(.06f, particle.sprite, .06f, goBackToOriginalState: false));
            fryerParticles = new ParticleEmmiter(particle, new Rectangle(73, 76, 7, 9), Game1.contentManager, .1f);

            Particle leafParticle = new Particle(new Sprite(Vector2.Zero, new Rectangle(20, 68, 3, 4), "Art/Props/enviroment",layer: Layer.Backdrop - .0000162f));
            leafParticle.AddEffect(new Move(new Vector2(-.25f,.1f), 20, leafParticle.sprite, 10, 0, false, false));
            leafParticle.sprite.SetRandomRotation();
            leafParticles = new ParticleEmmiter(leafParticle, new Rectangle(110, 8, 12, 30), Game1.contentManager, 1, ParticleSpawnMode.Random);
        }
        private void InitializeUI()
        {
            goToOceanButton = new Button(new Vector2(1, 2), new Vector2(10), layer: Layer.Overlay, onClickSound: "click")
                .SetButtonSprite(new Sprite(new Vector2(1, 2), new Vector2(10, 10), new Vector2(28, 19), "Art/UI/UI"), Game1.contentManager).SetOnButtonCLickAction(GoToOcean);
            inventoryButton = new Button(new Sprite(new Vector2(91, 89), new Vector2(30, 34), new Vector2(70, 0), "Art/UI/UI", layer: Layer.Overlay), onClickSound: "fridge_opening_and_closing")
                .SetOnButtonCLickAction(() => { OpenMenu("inventoryScreen"); });
            cuttingBoardButton = new Button(new Vector2(87, 75), new Vector2(27, 10), layer: Layer.Overlay, onClickSound: "click")
                .SetButtonSprite(new Sprite(new Vector2(87, 75), new Vector2(27, 10), new Vector2(100, 0), "Art/UI/UI", layer: Layer.Overlay), Game1.contentManager)
                .SetOnButtonCLickAction(() => { OpenMenu("cuttingBoardScreen"); });
            displayCounterButton = new Button(new Sprite(new Vector2(24, 68), new Rectangle(27, 37, 40, 17), "Art/UI/UI", "", layer: Layer.Overlay), true, "click")
                .SetOnButtonCLickAction(() => { OpenMenu("displayCounterScreen"); });
            fryerButton = new Button(new Sprite(new Vector2(70, 74), new Rectangle(113, 10, 13, 14), "Art/UI/UI", "frierButton", Layer.Overlay), true, "click")
                .SetOnButtonCLickAction(() => { OpenMenu("frierScreen"); });
            ovenButton = new Button(new Sprite(new Vector2(25, 97), new Rectangle(9, 84, 52, 12), "Art/UI/UI", "ovenButton", Layer.Overlay), true, "open_oven")
                .SetOnButtonCLickAction(() => { OpenMenu("ovenScreen"); });
            cashRegister = new Button(new Sprite(new Vector2(3, 70), new Rectangle(87, 72, 12, 11), "Art/UI/UI", "cashRegisterButton", Layer.Overlay), true, "cash_register")
                .SetOnButtonCLickAction(() => { PauseAndOpenMenu(); });
            tippingJar = new Button(new Sprite(new Vector2(117 + 4, 76 + 4), new Rectangle(20, 54, 8, 9), "Art/UI/UI", "tippingJar", Layer.Overlay).SetOrigin(Origin.Center), true);
            tippingJarMoney = new Image(new Sprite(tippingJar.position-(tippingJar.size/2) + new Vector2(1,4.5f), new Rectangle(42, 96, 6, 4), "Art/UI/UI", layer: tippingJar.layer - .000001f), true, false);
        }

        private void SetupEvents()
        {
            Game1.disableHUDGloballyEvent += OnHUDDisable;
            Game1.enableHUDGloballyEvent += OnHUDEnable;

            InputManager.OnMouseClickEvent += OnMouseButtonPress;
            Game1.player.restaurantManager.OnTipGivenEvent += OnTip;
            fryerScreen.minigame.OnBurningStartEvent += OnBurningStart;
            fryerScreen.minigame.OnFryingEndEvent += OnFryingEnd;
            fryerScreen.minigame.OnFryingStartEvent += OnFryingStart;
            displayCounterScreen.OnDisplayCounterUpdateEvent += OnDisplayCounterUpdate;
            ovenScreen.OnOvenLightChangeEvent += OnOvenLightChange;
            tippingJar.onButtonClickAction = () => { Game1.player.restaurantManager.EmptyTippingJar(); tippingJarMoney.SetActive(false); };
            SaveManager.OnSaveFileLoadedEvent += OnSaveLoaded;
        }
        private void AddElementsToCanvas()
        {
            uiCanvas.AddElement("None", goToOceanButton, inventoryButton, cuttingBoardButton, displayCounterButton, fryerButton, cashRegister, ovenButton, tippingJar);
            uiCanvas.AddElement("None", hud as IUIElement, new Image(displayCounterWindow, true, true),tippingJarMoney);
        }
        private void AddElementsToComponents()
        {
            components.Add(tree);
            components.Add(counter);
            components.Add(backdrop);
            components.Add(window);
            components.Add(windowView);
            components.Add(tippingJar);
            components.Add(cactus);
            components.Add(tallPlant);
            components.Add(warningSign);
            components.Add(openSign);
            components.Add(skybox);
            components.Add(fryerParticles);
            openableMenus.Add(inventoryScreen);
            openableMenus.Add(cuttingBoardScreen);
            openableMenus.Add(displayCounterScreen);
            openableMenus.Add(fryerScreen);
            openableMenus.Add(ovenScreen);
            openableMenus.Add(newspaperMenu);
            components.Add(ovenLight);
            components.Add(mailman);
            components.Add(leafParticles);
            //leafParticles.Start();
        }
        private void InitializeMenus()
        {
            openableMenus = new List<IMenu>();
            inventoryScreen = new InventoryScreen(new Vector2(6,23), new Vector2(117, 64), Layer.UI, uiCanvas, "inventoryScreen");
            cuttingBoardScreen = new CuttingBoardScreen(new Vector2(30, 25), new Vector2(68, 70), Layer.UI, uiCanvas, "cuttingBoardScreen");
            displayCounterScreen = new DisplayCounterScreen(new Vector2(19, 20), new Vector2(90, 50), Layer.UI, uiCanvas, "displayCounterScreen");
            fryerScreen = new FryerScreen(new Vector2(20, 20), new Vector2(90), Layer.UI, uiCanvas, "frierScreen");
            ovenScreen = new OvenScreen(new Vector2(30), new Vector2(68,30), Layer.UI, uiCanvas, "ovenScreen");
            newspaperMenu = new NewspaperMenu(Vector2.Zero, new Vector2(128), Layer.UI, uiCanvas,"newspaperScreen");
        }
        #endregion Initialization

        public RestaurantScene(string name, bool isActive = false, bool isDrawing = false)
            : base(name, isActive, isDrawing)
        {
            uiCanvas = new Canvas("uiCanvas", isActive);
            hud = new HUD(Vector2.Zero, Vector2.Zero, .05f, uiCanvas).SetActive(true);
            restaurantTracks = FileWriter.ReadJson<string[]>(Game1.contentManager.RootDirectory + "/Data/Audio/restaurantTracks.json");
            InitializeMenus();
            InitializeSprites();
            InitializeUI();
            AddElementsToCanvas();
            AddElementsToComponents();
            SetupEvents();
            LoadContent(Game1.contentManager);
            OnOvenLightChange(this, new OvenEventArgs { isLightTurnedOn = false });
            GenerateClouds(5);
            DayNightSystem.OnHourPassEvent += OnHourPass;
        }
        private void OnSaveLoaded(Object o,SaveFileEventArgs e)
        {
            ShowPostman(ShouldPostmanBeActive());
        }
        private void GenerateClouds(int cloudCount)
        {
            Rectangle[] cloudBounds = new Rectangle[] { new Rectangle(27,68, 11, 6), new Rectangle(38, 68, 10, 5), new Rectangle(20, 72, 7, 5) };

            clouds = new Sprite[cloudCount];
            for (int i = 0; i < cloudCount; i++)
            {
                clouds[i] = new Sprite(new Vector2(-20 + ((i * 20) + ReferenceHolder.random.Next(-3, 4)), ReferenceHolder.random.Next(maxCloudYPos, minCloudYPos)), cloudBounds[ReferenceHolder.random.Next(0, 3)], "Art/Props/enviroment", "cloud", Layer.Backdrop - .0000162f);
                clouds[i].LoadContent(Game1.contentManager);
                clouds[i].SetTransparency(.95f);
                components.Add(clouds[i]);
            }
        }
        public override void LoadContent(ContentManager contentManager)
        {
            inventoryScreen.LoadContent(contentManager);
            cuttingBoardScreen.LoadContent(contentManager);
            fryerScreen.LoadContent(contentManager);
            ovenScreen.LoadContent(contentManager);
            components.ForEach(p => p.LoadContent(contentManager));
            uiCanvas.LoadContent(contentManager);
        }
        public override IScene SetActive(bool active)
        {
            if (active)
            {
                ShowPostman(ShouldPostmanBeActive());
            }
            uiCanvas.SetActive(active);
            if (active) { tippingJarMoney.SetActive(Game1.player.restaurantManager.GetMoneyAmountInTippingJar() >0);}
            if (active) { AudioManager.PlaySong(restaurantTracks[ReferenceHolder.random.Next(0, restaurantTracks.Length)], Game1.stateManager.currentScene.name,true); }
            
            return base.SetActive(active);
        }
        public override IScene SetDrawing(bool drawing)
        {
            uiCanvas.SetDrawing(drawing);
            return base.SetDrawing(drawing);
        }
        public void OnHUDDisable(Object o, EventArgs e) { hud.SetActive(false); openableMenus.ForEach(p => p.SetActive(false)); }
        public void OnHUDEnable(Object o, EventArgs e) => hud.SetActive(true);
        private void PauseAndOpenMenu()
        {
            Game1.stateManager.SetActiveAndPause(true, "pauseScene");

        }
        private void OnOvenLightChange(Object o,OvenEventArgs e)
        {
           // if (!isActive) { return; }
            ovenLight.SetTransparency( e.isLightTurnedOn? 1f:0f);
            ovenLight.SetActive(e.isLightTurnedOn);
        }
        private void OnDisplayCounterUpdate(Object o,DisplayCounterScreenEventArgs e)
        {
            foreach (Image item in displayCounterSlots)
            {
                if(item != null)
                    uiCanvas.RemoveElement(item);
            }
            displayCounterSlots = new Image[3];
            for (int i = 0; i < displayCounterSlots.Length; i++)
            {
                if (e.slots[i] != null)
                {
                    displayCounterSlots[i] = new Image(new Sprite(e.slots[i].objectToDraw as Sprite).setPosition(new Vector2(24 + 5 + (12 * i), 77)).SetLayer(displayCounterButton.layer - .000001f), true, true);
                    displayCounterSlots[i].objectToDraw.scale = (Helper.FitSizeIntoBounds(displayCounterSlots[i].size, new Vector2(6, 5)).X);
                    displayCounterSlots[i].LoadContent(Game1.contentManager);
                    uiCanvas.AddUIELement(displayCounterSlots[i]);
                }
            }
        }
        private void OnBurningStart(Object o,EventArgs e)
        {
            warningSign.transparency = 1f;
            warningSign.AddEffect(new Shake(.05f,10,warningSign));
            fryerButton.SetButtonSprite(new Sprite(new Vector2(70, 74), new Rectangle(113, 10, 13, 14), "Art/UI/UI", "frierButton", Layer.Overlay), Game1.contentManager);
        }
        private void OnFryingEnd(Object o,EventArgs e)
        {
            fryerParticles.Stop();
            warningSign.StopAllEffects();
            warningSign.transparency = 0f;
        }
        private void OnFryingStart(Object o,EventArgs e)
        {
            fryerParticles.Start();
            fryerButton.SetButtonSprite(new Sprite(new Vector2(70, 74), new Rectangle(100, 10, 13, 14), "Art/UI/UI", "frierButton", Layer.Overlay),Game1.contentManager);
        }
        private void OnTip(Object o,EventArgs e)
        {
            tippingJar.buttonSprite.AddEffect(new Scale(1.3f, .15f, tippingJar.buttonSprite));
            tippingJarMoney.SetActive(true);
        }
        private void OnHourPass(Object o, DateEventArgs e)
        {
            ShowPostman(ShouldPostmanBeActive());
        }
        private void ShowPostman(bool show)
        {
            if (show)
            {
                if (mailman.transparency <= .11f)
                {
                    mailman.setPosition(new Vector2(8, 68));
                    mailman.SetTransparency(1);
                    mailman.SetActive(true);
                    mailman.AddEffect(new Move(new Vector2(0, -1), .4f, mailman, 78, goBackToOriginalState: false));
                }
            }
            else
            {
                if (mailman.transparency == 1)
                {
                    mailman.AddEffect(new Move(new Vector2(0, 1), .4f, mailman, 83, goBackToOriginalState: false, setActiveDelegate: mailman.SetActive));
                    mailman.AddEffect(new Fade(.05f, mailman, .35f, goBackToOriginalState: false));
                }
            }
        }
        private bool ShouldPostmanBeActive() => DayNightSystem.currentHour >= postmanArrivalHour && DayNightSystem.currentHour < postamnDepartureHour;
        private void OnMouseButtonPress(Object o,MouseInputEventArgs e)
        {
            if(!isActive) { return; }
            if (e.mouseButton == MouseButton.Right)
            {
                openableMenus.ForEach(p => p.SetActive(false));
            }else if (e.mouseButton == MouseButton.Left)
            {


                if (openableMenus.All(p=>!p.isActive)&&mailman.transparency == 1&&InputManager.GetMouseRect().Intersects(mailman.GetCollisionRect()))
                {
                    OpenMenu("newspaperScreen");
                }
            }
        }
        public void GoToOcean()
        {
            Game1.stateManager.SetActive(true, "fishingScene");
            inventoryScreen.LoadContent(Game1.contentManager);
        }
        public void OpenMenu(string menuName)
        {
            openableMenus.ForEach(p=>p.SetActive(p.name==menuName?!p.isActive:false));
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            components.ForEach(p => p.Draw(spriteBatch));
        }
        public override void DrawUI(SpriteBatch spriteBatch)
        {
            openableMenus.ForEach(p => p.Draw(spriteBatch));
            uiCanvas.Draw(spriteBatch);
        }
        public override void Update(GameTime gameTime)
        {
            openableMenus.ForEach(p => p.Update(gameTime));
            uiCanvas.Update(gameTime);
            components.ForEach(p => p.Update(gameTime));
            skybox.color = AmbienceManager.currentSkyboxColor;
            foreach (var item in clouds)
            {
                item.color = AmbienceManager.currentCloudsColor;
                item.position += new Vector2(cloudMoveSpeed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (item.position.X + item.size.X > 110 + item.size.X)
                {
                    item.position = new Vector2(15-item.size.X, ReferenceHolder.random.Next(maxCloudYPos, minCloudYPos));
                }
            }
        }

        public override void DrawText(SpriteBatch spriteBatch)
        {
            uiCanvas.DrawText(spriteBatch);
        }
    }
}


using Core;
using Core.Animations;
using Core.Audio;
using Core.Components;
using Core.Debug;
using Core.InventoryManagement;
using Core.UI;
using Core.UI.Elements;
using Fishing.Core.Components;
using Fishing.Scripts.Crafting;
using Fishing.Scripts.Minigames;
using Fishing.Scripts.SaveSystem;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI
{
    public class OvenEventArgs : EventArgs
    {
        public bool isLightTurnedOn { get; set; }
    }
    public enum OvenState
    {
        None,
        Cooking,
        WaitingToBeOpened,
        Burning,
        Opened
    }
    internal class Page
    {
        private List<IUIElement> itemReferences;
        public string name { get; private set; }
        public Page(string name,params IUIElement[] itemReferences)
        {
            this.itemReferences = itemReferences.ToList();
            this.name = name;
        }
        public void SetActive(bool active)
        {
            itemReferences.ForEach(p => p.SetActive(active));
        }
        public void AddItemReference(IUIElement item)
        {
            itemReferences.Add(item);
        }
        public void RemoveItemReference(IUIElement item)
        {
            itemReferences.Remove(item);
        }
    }
    internal class OvenScreen : IMenu
    {
        private Inventory ovenInventory;
        public OvenState currentOvenState { get; private set; }/* =OvenState.Cooking;*/

        private Image cookingTray;
        private Image oven;
        private Image ovenLight;
        private Button startCookingButton;
        private ItemSelectionBar itemSelectionBar;
        private List<Image> spritesOnTray;
        private Button resetTrayItemsButton;
        private ProgressBar bakeProgress;
        private List<Page> ovenUIPages;
        private Button openOvenButton;
        private Image darkBackground;
        private Text tutorialText;

        private float ovenBakeTime=7f;
        private float timeUntilBurn = 4f;
        private float waitAfterOpenedTime = 2f;

        private float timer;
        private List<CraftingRecipe> recipes;

        public EventHandler<OvenEventArgs> OnOvenLightChangeEvent { get; set; }
        
        public OvenScreen(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            ovenInventory = new Inventory();
            spritesOnTray = new List<Image>();
            recipes = FileWriter.ReadJson<List<CraftingRecipe>>(Game1.contentManager.RootDirectory + "/Data/Crafting/ovenCraftingRecipes.json");

            itemSelectionBar = new ItemSelectionBar(position + new Vector2(0, size.Y + 4), "bar", layer - .001f, 5, 2, Tags.Bakeable, Game1.player.inventory,
                new Sprite(position, new Rectangle(56, 17, 12, 12), "Art/UI/UI", "", layer - .001f), Game1.contentManager, Game1.Font_Big, canvas, false);
            cookingTray =new Image( new Rect(position, size, new Color(21,29,40), new Color(32,46,55), layer),isActive:false);
            oven = new Image(new Sprite(position+(size/2), new Rectangle(9, 84, 52, 12), "Art/UI/UI", "oven", layer-.00001f).SetScale(1.3f).SetOrigin(Origin.Center), true, false);
            startCookingButton = new Button(new Sprite(base.position+new Vector2((size.X/2)-6,-13), new Rectangle(116, 24, 12, 12), "Art/UI/UI", "startCookingButton", layer: layer - .0001f, animations: new Animation("click", 6, new Rectangle(116, 24, 12, 12), new Rectangle(116, 36, 12, 12))),false,"click");
            startCookingButton.buttonSprite.StopAllAnimation();
            resetTrayItemsButton = new Button(new Sprite(position+ new Vector2(size.X-6, 1), new Rectangle(0, 44, 5, 5), "Art/UI/UI", "resetTrayButton", layer - .001f).SetColor(new Color(87,114,119)), false, "reset_craft");
            bakeProgress = new ProgressBar(position+new Vector2((size.X/2)-12,0), new Vector2(25, 5), ReferenceHolder.LightGray, ReferenceHolder.DarkGray, ReferenceHolder.Green, false, layer: layer - .0001f);
            bakeProgress.SetMaxAndMinValues(0, ovenBakeTime);
            darkBackground = new Image(new Rect(Vector2.Zero, new Vector2(128), Color.Black*.8f, true, Layer.Overlay-.0001f),isActive:false,ignoreMouseInput:true);
            openOvenButton = new Button(Helper.GetRectFromVector2(position, size), Color.Transparent, Color.Transparent, layer - .011f, "openOvenButton", false, "remove_item_from_oven");
            ovenLight = new Image(new Rect(oven.position - new Vector2(26,0),new Vector2(38,4), new Color(232,193,112), true, layer-.01f), isActive: false);
            tutorialText = new Text(new Vector2(0, itemSelectionBar.position.Y +15), "", Color.White, Game1.Font_Big, layer: layer);

            startCookingButton.OnButtonClickEvent += OnButtonClick;
            itemSelectionBar.OnSelectionMadeEvent += OnItemSelectionBarClicked;
            resetTrayItemsButton.onButtonClickAction=()=> { RemoveAllItemsfromTray(); };
            openOvenButton.onButtonClickAction = CraftCurrentItemsInTray;
            SaveManager.OnSaveFileLoadedEvent += OnSaveFileLoaded;

            canvas.AddElement("None", startCookingButton, resetTrayItemsButton, openOvenButton);
            canvas.AddElement("None", cookingTray, itemSelectionBar as IUIElement, oven, bakeProgress, darkBackground, ovenLight);
            canvas.AddElement("OvenTutorial", tutorialText);

            SetupPages();
        }
        private void SetupPages()
        {
            ovenUIPages = new List<Page>();
            ovenUIPages.Add(new Page(OvenState.None.ToString(), cookingTray, startCookingButton, resetTrayItemsButton,itemSelectionBar,darkBackground));
            ovenUIPages.Add(new Page(OvenState.Cooking.ToString(), oven,bakeProgress,darkBackground,ovenLight));
            ovenUIPages.Add(new Page(OvenState.WaitingToBeOpened.ToString(), oven, bakeProgress,darkBackground,openOvenButton,ovenLight));
            ovenUIPages.Add(new Page(OvenState.Burning.ToString(), oven, bakeProgress, darkBackground));

        }
        public override IActive SetActive(bool active)
        {
            SetActiveCurrentOvenState(active);
            canvas.SetGroupElementsActive("OvenTutorial",active? Game1.player.isTutorialEnabled:false);
            return base.SetActive(active);
        }
        private void SetActiveCurrentOvenState(bool active)
        {
            if(active)
                ChangeOvenTutorialStage();
            foreach (var item in ovenUIPages)
            {
                item.SetActive(false);
            }
            ovenUIPages.First(p=>p.name == currentOvenState.ToString()).SetActive(active);
        }
        private void AddItemToTray(Sprite itemSprite)
        {
            spritesOnTray.Add(new Image(itemSprite.SetScale(Helper.FitSizeIntoBounds(itemSprite.size,base.size).X).SetLayer(layer-.001f).setPosition(position+new Vector2(5+(spritesOnTray.Count*20),5)),true,isActive));
            spritesOnTray.Last().LoadContent(Game1.contentManager);
            canvas.AddUIELement(spritesOnTray.Last());
            ovenUIPages.First().AddItemReference(spritesOnTray.Last());

        }
        private void RemoveAllItemsfromTray(bool moveItemsToPlayersInventory = true)
        {
            foreach (var item in spritesOnTray.ToArray())
            {
                ovenUIPages.First().RemoveItemReference(item);
                canvas.RemoveElement(item);
                spritesOnTray.Remove(item);
            }
            if (moveItemsToPlayersInventory)
            {
                ovenInventory.MoveAllItemsToNewInventory(Game1.player.inventory);
            }
            else
            {
                ovenInventory.inventory.Clear();
            }
        }
        private void OnItemSelectionBarClicked(Object o,ItemSelectionBarEventArgs e)
        {
            if(ovenInventory.totalItemAmount > 2) { AudioManager.PlayCue("error");return; }
            AudioManager.PlayCue("place_item_in_oven");
            ovenInventory.AddItem(e.ID,1);
            
            Game1.player.inventory.AddItem(e.ID,-1);
            AddItemToTray(Game1.GetItem(e.ID).sprite);
        }
        private void ResetBakeProgressBar(float maxValue,Color fillColor)
        {
            bakeProgress.SetMaxAndMinValues(0, maxValue);
            bakeProgress.SetFillColor(fillColor);
            bakeProgress.SetValue(0);
        }
        private void OnButtonClick(Object o,ButtonEventArgs e)
        {
            if(e.buttonRef.name == "startCookingButton")
            {
                startCookingButton.buttonSprite.PlayAnimation("click", false);
                if(ovenInventory.inventory.Count > 0)
                {
                    currentOvenState = OvenState.Cooking;
                    AudioManager.PlayCue("oven_cooking");
                    ResetBakeProgressBar(ovenBakeTime, ReferenceHolder.Green);
                    OnOvenLightChangeEvent?.Invoke(this, new OvenEventArgs { isLightTurnedOn = true });
                    SetActiveCurrentOvenState(true);
                }
            }
        }
        private void CraftCurrentItemsInTray()
        {
            foreach (var item in ovenInventory.inventory.ToArray())
            {
                recipes.First(p => p.input.Exists(p => p.ID == item.ID)).Craft(ovenInventory, Game1.player.inventory,item.amount);
            }
            currentOvenState = OvenState.None;
            RemoveAllItemsfromTray();
            OnOvenLightChangeEvent?.Invoke(this,new OvenEventArgs { isLightTurnedOn=false });
            AudioManager.StopCue("oven_cooking");
            SetActiveCurrentOvenState(true);
        }
        public override void Update(GameTime gameTime)
        {
            switch (currentOvenState)
            {
                case OvenState.None:
                    break;
                case OvenState.Cooking:
                    bakeProgress.IncreaseValue((float)gameTime.ElapsedGameTime.TotalSeconds);
                    if (bakeProgress.GetValue() == bakeProgress.maxValue)
                    {
                        currentOvenState = OvenState.WaitingToBeOpened;
                        AudioManager.PlayCue("timer_end");
                        ResetBakeProgressBar(timeUntilBurn, ReferenceHolder.Gold);
                        SetActiveCurrentOvenState(isActive);
                    }
                    break;
                case OvenState.WaitingToBeOpened:
                    bakeProgress.IncreaseValue((float)gameTime.ElapsedGameTime.TotalSeconds);
                    if(bakeProgress.GetValue() == bakeProgress.maxValue)
                    {
                        currentOvenState = OvenState.Burning;
                        ResetBakeProgressBar(1, ReferenceHolder.Red);
                        bakeProgress.SetValue(1);
                        SetActiveCurrentOvenState(isActive);
                    }
                    break;
                case OvenState.Burning:
                    AudioManager.StopCue("oven_cooking");
                    break;
                default:
                    break;
            }
            base.Update(gameTime);
        }
        public int[] GetCurrentItemsInOven()
        {
            int[] items = new int[] { -1, -1, -1 };
            int x = 0;
            foreach (var item in ovenInventory.inventory)
            {
                for (int i = 0; i < item.amount; i++)
                {
                    items[x] = item.ID;
                    x++;
                }
            }
            return items;
        }
        public float GetCurrentBakeTime() => bakeProgress.GetValue();
        private void OnSaveFileLoaded(Object o, SaveFileEventArgs e)
        {
            RemoveAllItemsfromTray(false);
            foreach (var item in e.saveFile.ovenContent)
            {
                if(item == -1) { continue; }
                ovenInventory.AddItem(item, 1);
                AddItemToTray(Game1.GetItem(item).sprite);
            }
            currentOvenState = e.saveFile.ovenState;
            bakeProgress.SetValue(e.saveFile.ovenTimeRemaining);
            SetActiveCurrentOvenState(isActive);
        }
        private void ChangeOvenTutorialStage()
        {
            string stringID = "";
            switch (currentOvenState)
            {
                case OvenState.None:
                    stringID = "TutorialOvenMinigameAddItems";
                    break;
                case OvenState.Cooking:
                    stringID = "TutorialOvenMinigameWait";
                    break;
                case OvenState.WaitingToBeOpened:
                    stringID = "TutorialOvenMinigameTakeItemsOut";
                    break;
                case OvenState.Burning:
                case OvenState.Opened:
                default:
                    tutorialText.text = "";
                    return;
            }
            tutorialText.text = Game1.GetLocalizedText(stringID);
            tutorialText.setPosition(new Vector2(Helper.GetCenteredPosAlongXAxis(Game1.GetLocalizedTextLength(stringID), 128), tutorialText.GetWorldPosition().Y));
        }
    }
}

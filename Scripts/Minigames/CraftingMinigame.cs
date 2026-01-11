using Core.Components;
using Core.UI;
using Core.UI.Elements;
using Fishing.Core.Components;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core;
using Core.InventoryManagement;
using Fishing.Scripts.Crafting;
using Core.Audio;
using Fishing.Scripts.SaveSystem;

namespace Fishing.Scripts.Minigames
{
    internal class ContentWrapper
    {
        private Image icon;
        private Text amountText;
        private int ID;
        public ContentWrapper(Vector2 position,Vector2 bounds,int ID,int amount,float layer,Canvas canvas)
        {
            this.ID = ID;
            icon = new Image(new Sprite(Game1.GetItem(ID).sprite).setPosition(position+new Vector2(2,0)),true,false);
            icon.objectToDraw.scale = Helper.FitSizeIntoBounds(icon.size, bounds).X;
            icon.layer = layer;

            amountText = new Text(position + new Vector2(-5,-3), amount.ToString() + "x", Color.White, Game1.Font_Small, layer: layer);

            icon.LoadContent(Game1.contentManager);
            canvas.AddTextElement(amountText);
            canvas.AddUIELement(icon);
        }
        public void SetActive(bool active)
        {
            icon.SetActive(active);
            amountText.SetActive(active);
        }
        public void Destroy(Canvas canvas)
        {
            canvas.RemoveElement(icon);
            canvas.RemoveElement(amountText);
        }
    }
    internal class CraftingMinigame : IMenu
    {
        private Image craftingArea;
        private ItemSelectionBar itemSelectionBar;
        private Button craftingResults;
        private Button craftButton;
        private Image arrow;
        private Image arrow2;
        private Button resetCraftButton;
        private Text contentText;

        public Inventory craftingAreaInventory { get;private set; }
        private List<Image> spritesInCraftingArea;
        private List<CraftingRecipe> craftingRecipes;
        private List<ContentWrapper> contentWrappers;

        private int maxUniqueItemsAddableToInventory = 12;
        private int maxContentWrappersInColumn = 3;

        public CraftingMinigame(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            spritesInCraftingArea = new List<Image>();
            contentWrappers = new List<ContentWrapper>();
            craftingAreaInventory = new Inventory();

            craftingArea = new Image(new Sprite(position+new Vector2(2,size.Y/3), new Rectangle(109, 101, 19, 19), "Art/UI/UI", layer: layer- .0001f).SetColor(ReferenceHolder.White),true,false);
            craftButton = new Button(new Sprite(craftingArea.position + new Vector2(27, 5), new Rectangle(100, 29, 12, 9), "Art/UI/UI","craftButton", layer - .0001f),false,"click");
            resetCraftButton = new Button(new Sprite(craftingArea.position + new Vector2(0,-6), new Rectangle(0, 44,5, 5), "Art/UI/UI", "resetCraftButton", layer - .00001f).SetColor(ReferenceHolder.White), false, "reset_craft");
            arrow = new Image(new Sprite(craftButton.position+new Vector2(-5,2), new Rectangle(12, 37, 4, 7), "Art/UI/UI", layer: layer - .0001f).SetColor(ReferenceHolder.White), true, false);
            arrow2 = new Image(new Sprite(craftButton.position + new Vector2(13,2 ), new Rectangle(12, 37, 4, 7), "Art/UI/UI", layer: layer - .0001f).SetColor(ReferenceHolder.White), true, false);
            craftingResults = new Button(new Sprite(arrow2.position+new Vector2(6,-3), new Rectangle(56, 17, 12, 12), "Art/UI/UI", "", layer - .0001f), false, "click");
            contentText = new Text(new Vector2(position.X + 5, craftingArea.position.Y + craftingArea.size.Y + 1), Game1.GetLocalizedText("CraftingAreaContents"), Color.White, Game1.Font_Small, layer: craftingArea.layer);

            itemSelectionBar = new ItemSelectionBar(position + new Vector2(0, size.Y +4), "bar", layer - .001f, 5, 2, Tags.Craftable, Game1.player.inventory,
                new Sprite(position, new Rectangle(56, 17, 12, 12), "Art/UI/UI", "", layer - .001f), Game1.contentManager, Game1.Font_Big, canvas, false);

            canvas.AddElement("CraftingMenu", craftingArea, itemSelectionBar as IUIElement, arrow, arrow2);
            canvas.AddElement("CraftingMenu", craftButton, craftingResults, resetCraftButton);
            canvas.AddElement("CraftingMenu", contentText);

            craftingResults.OnButtonClickEvent += OnButtonClick;
            craftButton.OnButtonClickEvent += OnButtonClick;
            itemSelectionBar.OnSelectionMadeEvent += OnInventoryBarClick;
            resetCraftButton.OnButtonClickEvent += OnButtonClick;
            craftingResults.onButtonClickAction = TryGetCraftingResults;
            SaveManager.OnSaveFileLoadedEvent += OnSaveFileLoaded;

            craftingRecipes = FileWriter.ReadJson<List<CraftingRecipe>>(Game1.contentManager.RootDirectory+"/Data/Crafting/dishCraftingRecipes.json");
            craftingAreaInventory.OnInventoryModifyEvent += OnCraftingInventoryModified;
        }
        public List<CraftingRecipe> GetCraftingRecipes() => this.craftingRecipes;
        public override IActive SetActive(bool active)
        {
            canvas.SetGroupElementsActive("CraftingMenu", active);
            spritesInCraftingArea.ForEach(p => p.SetActive(active));
            contentWrappers.ForEach(p => p.SetActive(active));
            return base.SetActive(active);
        }
        private void OnInventoryBarClick(Object o,ItemSelectionBarEventArgs e)
        {
            if (craftingAreaInventory.GetItemAmount(e.ID) > 0|| craftingAreaInventory.inventory.Count < maxUniqueItemsAddableToInventory)
            {
                craftingAreaInventory.AddItem(e.ID);
            }
            else
            {
                AudioManager.PlayCue("error");
            }
        }
        private void OnCraftingInventoryModified(Object o,InventoryEventArgs e)
        {
            if(e.totalItemAmount <= 0)
            {
                canvas.RemoveElement(spritesInCraftingArea.FirstOrDefault(p => p.name == e.ID.ToString()+"crafting"));
                spritesInCraftingArea.RemoveAll(p=>p.name==e.ID.ToString() + "crafting");
            }
            else
            {
                Game1.player.inventory.AddItem(e.ID, -1);
                MoveItemToCraftArea(e.ID);
            }
            RebuildContentsCounter();
        }
        private void MoveItemToCraftArea(int ID)
        {
            float scale = .75f;
            // itemSelectionBar.GetPositionOfItem(ID);
            Sprite spriteToAdd = Game1.GetItem(ID).sprite;
            spriteToAdd.layer =this.layer-.00012f;
            spriteToAdd.SetScale(scale);
            spriteToAdd.setPosition(Helper.GetRandomPos(
                (int)craftingArea.position.X, (int)craftingArea.position.Y, (int)craftingArea.position.X + 19-(int)(spriteToAdd.size.X*scale), (int)craftingArea.position.Y + 19- (int)(spriteToAdd.size.Y * scale)
            ));
            spritesInCraftingArea.Add(new Image(spriteToAdd, true, isActive));
            spritesInCraftingArea.Last().name = ID.ToString()+ "crafting";
            canvas.AddUIELement(spritesInCraftingArea.Last());
            spritesInCraftingArea.Last().LoadContent(Game1.contentManager);
        }
        private void TryCraftItem(out CraftingRecipe recipe)
        {
            foreach (var item in craftingRecipes)
            {
                if (item.CanCraft(craftingAreaInventory,1))
                {
                    recipe = item;
                    return;
                }
            }
            recipe = null;
        }
        private void SetCraftingResultsButtonIcon(Sprite itemSprite)
        {
            craftingResults.SetButtonIcon(itemSprite, Game1.contentManager, scaleToFitButton: true);
        }
        private void TryGetCraftingResults()
        {
            if(craftingResults.buttonIcon != null)
            {
                craftingResults.buttonIcon = null;
            }
        }
        private void OnButtonClick(Object o,ButtonEventArgs e)
        {
            switch (e.buttonRef.name)
            {
                case "resetCraftButton":
                    foreach (var item in spritesInCraftingArea)
                    {
                        canvas.RemoveElement<Image>(item);
                    }
                    spritesInCraftingArea.RemoveAll(p=>p is  Image);
                    spritesInCraftingArea = new List<Image>();
                    craftingAreaInventory.MoveAllItemsToNewInventory(Game1.player.inventory);
                    break;
                case "craftButton":
                    if (craftingResults.buttonIcon != null) { break; }
                    CraftingRecipe recipe = new CraftingRecipe();
                    TryCraftItem(out recipe);
                    if (recipe != null)
                    {
                        foreach (var item in spritesInCraftingArea.ToArray())
                        {
                            if( recipe.input.Any(p=>p.ID==Convert.ToInt16(item.name.Replace("crafting","").ToString())) )
                            {
                                canvas.RemoveElement<Image>(item);
                                spritesInCraftingArea.Remove(item);
                            }
                        }
                        recipe.Craft(craftingAreaInventory, Game1.player.inventory);
                        AudioManager.PlayCue("craft_sound");
                        SetCraftingResultsButtonIcon(Game1.GetItem(recipe.output.First().ID).sprite);
                    }
                    break;
                default:
                    break;
            }
        }
        private void RebuildContentsCounter()
        {
            contentWrappers.ForEach(p => p.Destroy(canvas));
            contentWrappers.Clear();
            int i = 0;
            int x = 0;
            foreach (var item in craftingAreaInventory.inventory)
            {
                if (i == maxContentWrappersInColumn)
                {
                    x++;
                    i = 0;
                }

                contentWrappers.Add(new ContentWrapper(contentText.GetWorldPosition() + new Vector2(1, 7) + new Vector2(x * 15, i * 6), new Vector2(6), item.ID, item.amount, contentText.layer, canvas));
                contentWrappers.Last().SetActive(isActive);
                i++;
            }
        }
        private void OnSaveFileLoaded(Object o,SaveFileEventArgs e)
        {
            craftingAreaInventory.inventory.Clear();
            foreach (var item in e.saveFile.craftingAreaContent)
            {
                craftingAreaInventory.AddItem(item.ID, item.amount);
            }
        }
    }
}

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

namespace Fishing.Scripts.Minigames
{
    internal class CraftingMinigame : IMenu
    {
        private Image craftingArea;
        private ItemSelectionBar itemSelectionBar;
        private Button craftingResults;
        private Button craftButton;
        private Image arrow;
        private Image arrow2;
        private Button resetCraftButton;

        private Inventory craftingAreaInventory;
        private List<Image> spritesInCraftingArea;

        public CraftingMinigame(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            spritesInCraftingArea = new List<Image>();
            craftingAreaInventory = new Inventory();

            craftingArea = new Image(new Sprite(position+new Vector2(2,size.Y/3), new Rectangle(109, 101, 19, 19), "Art/UI/UI", layer: layer-.0001f).SetColor(ReferenceHolder.White),true,false);
            craftButton = new Button(new Sprite(craftingArea.position + new Vector2(27, 5), new Rectangle(100, 29, 12, 9), "Art/UI/UI","craftButton", layer - .001f),false,"click");
            resetCraftButton = new Button(new Sprite(craftingArea.position + new Vector2(0,-6), new Rectangle(0, 44,5, 5), "Art/UI/UI", "resetCraftButton", layer - .001f).SetColor(ReferenceHolder.White), false, "reset_craft");
            arrow = new Image(new Sprite(craftButton.position+new Vector2(-5,2), new Rectangle(12, 37, 4, 7), "Art/UI/UI", layer: layer - .0001f).SetColor(ReferenceHolder.White), true, false);
            arrow2 = new Image(new Sprite(craftButton.position + new Vector2(13,2 ), new Rectangle(12, 37, 4, 7), "Art/UI/UI", layer: layer - .0001f).SetColor(ReferenceHolder.White), true, false);
            craftingResults = new Button(new Sprite(arrow2.position+new Vector2(6,-3), new Rectangle(56, 17, 12, 12), "Art/UI/UI", "", layer - .001f), false, "click");

            itemSelectionBar = new ItemSelectionBar(position + new Vector2(0, size.Y +4), "bar", layer - .001f, 5, 2, Tags.DisplayableOnCounter, Game1.player.inventory,
                new Sprite(position, new Rectangle(56, 17, 12, 12), "Art/UI/UI", "", layer - .001f), Game1.contentManager, Game1.Font_24, canvas, false);

            canvas.AddUIELement(craftingArea);
            canvas.AddUIELement(craftButton);
            canvas.AddUIELement(itemSelectionBar);
            canvas.AddUIELement(arrow);
            canvas.AddUIELement(arrow2);
            canvas.AddClickableElement(craftingResults);
            canvas.AddClickableElement(resetCraftButton);

            craftingResults.OnButtonClickEvent += OnButtonClick;
            craftButton.OnButtonClickEvent += OnButtonClick;
            itemSelectionBar.OnSelectionMadeEvent += OnInventoryBarClick;
            resetCraftButton.OnButtonClickEvent += OnButtonClick;
        }
        public override IActive SetActive(bool active)
        {
            craftingArea.SetActive(active);
            craftButton.SetActive(active);
            itemSelectionBar.SetActive(active);
            arrow.SetActive(active);
            arrow2.SetActive(active);
            craftingResults.SetActive(active);
            resetCraftButton.SetActive(active);
            spritesInCraftingArea.ForEach(p => p.SetActive(active));
            return base.SetActive(active);
        }
        private void OnInventoryBarClick(Object o,ItemSelectionBarEventArgs e)
        {
            craftingAreaInventory.AddItem(e.ID);
            Game1.player.inventory.AddItem(e.ID,-1);
            MoveItemToCraftArea(e.ID);
        }
        private void MoveItemToCraftArea(int ID)
        {
            float scale = .75f;
            // itemSelectionBar.GetPositionOfItem(ID);
            Sprite spriteToAdd = Game1.GetItem(ID).sprite;
            spriteToAdd.SetScale(scale);
            spriteToAdd.setPosition(Helper.GetRandomPos(
                (int)craftingArea.position.X, (int)craftingArea.position.Y, (int)craftingArea.position.X + 19-(int)(spriteToAdd.size.X*scale), (int)craftingArea.position.Y + 19- (int)(spriteToAdd.size.Y * scale)
            ));
            spritesInCraftingArea.Add(new Image(spriteToAdd, true, true));
            canvas.AddUIELement(spritesInCraftingArea.Last());
            spritesInCraftingArea.Last().LoadContent(Game1.contentManager);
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
                    craftingAreaInventory.MoveAllItemsToNewInventory(Game1.player.inventory);
                    break;
                default:
                    break;
            }
        }
    }
}

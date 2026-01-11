using Core;
using Core.Components;
using Core.Debug;
using Core.InventoryManagement;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.Restaurant;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI
{
    internal class DishHolder : IMenu
    {
        private Button dishButton;
        private Button removeDishButton;
        private Image warningSprite;
        private ArrowButtons priceArrows;
        private Text priceText;
        private Text dishNameText;
        private Text errorText;
        private Rectangle collisionRect;

        public Action openItemSelectionScreenAction;
        public EventHandler OnItemSelectionScreenOpenedEvent;

        public MenuItem? currentMenuItem { get; private set; }
        private bool isMouseHoveringOver;
        private bool isPriceTooHigh = false;
        public DishHolder(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu")
            : base(position, size, layer, canvas, name)
        {
            collisionRect = Helper.GetRectFromVector2(position, size);
            currentMenuItem = new MenuItem(-1);
            dishButton = new Button(new Sprite(new Vector2((size.X / 3), 2) + position, new Rectangle(98, 39, 17, 17), "Art/UI/UI", "defaultB", layer - .0000001f), false, "click");

            removeDishButton = new Button(new Rectangle((int)(position.X+size.X-5), (int)(position.Y+1), 5,5), ReferenceHolder.DarkRed, ReferenceHolder.Red, layer - .0000001f, isActive: false, onClickSound: "reset_craft").SetButtonText("x",Color.White,Game1.Font_Big);
            removeDishButton.ModifyButonTextPosition(new Vector2(-.5f, -3));
            dishNameText = new Text(new Vector2((size.X / 4), 17) + position, Game1.GetLocalizedText("Menu_option_1"), Color.Wheat, Game1.Font_Big, layer: layer - .0000001f);
            priceText = new Text(dishNameText.GetWorldPosition() + new Vector2(5, 6), "", Color.Wheat, Game1.Font_Big, layer: layer);
            errorText = new Text(dishNameText.GetWorldPosition() + new Vector2(0, -5), Game1.GetLocalizedText("ErrorHighPrice"), ReferenceHolder.Red, Game1.Font_Small, layer: priceText.layer);
            priceArrows = new ArrowButtons(priceText.GetWorldPosition() + new Vector2(-3, 2), 9, new Sprite(Vector2.Zero, new Rectangle(24, 37, 3, 5), "Art/UI/UI", layer: layer), false, canvas, name: "priceArrows", color: Helper.HexToRgb("#a06f51"), onCLickSound: "click").SetMinAndMaxValues(1, 999).SetloopingValue(false);
            priceArrows.SetActive(false);
            warningSprite = new Image(new Sprite(priceArrows.position + new Vector2(20, 0), new Rectangle(119, 61, 7, 8), "Art/UI/UI", "warning", layer - .0000001f).SetScale(.5f), true, false);

            canvas.AddTextElement(dishNameText);
            canvas.AddUIELement(warningSprite);
            canvas.AddClickableElement(dishButton);
            canvas.AddTextElement(priceText);
            canvas.AddUIELement(priceArrows);
            canvas.AddClickableElement(removeDishButton);
            canvas.AddTextElement(errorText);

            dishButton.OnButtonClickEvent += OnButtonClick;
            removeDishButton.OnButtonClickEvent += OnButtonClick;
            priceArrows.OnValueChangedEvent += OnPriceModified;
        }
        private void OnButtonClick(Object o, ButtonEventArgs e)
        {
            if (o == dishButton)
            {
                openItemSelectionScreenAction();
                OnItemSelectionScreenOpenedEvent(this, EventArgs.Empty);
            }else if(o == removeDishButton)
            {
                Game1.player.restaurantManager.currentRestaurantMenu.RemoveMenuItem(currentMenuItem.Value.ID);
                RemoveDish();
            }

        }
        public void RemoveDish()
        {
            currentMenuItem = new MenuItem(-1);
            dishButton.name = "defaultB";
            dishNameText.text = Game1.GetLocalizedText("Menu_option_1");
            priceText.text = "";
            isPriceTooHigh = false;
            warningSprite.SetActive(false);
            errorText.SetActive(false);
            ChangeDishButtonSpriteToDefault();
        }
        private void CheckForHighPrice(float price)
        {
            if ((int)price > Game1.player.restaurantManager.customerManager.maxPriceTolerance * (Game1.GetItem(currentMenuItem.Value.ID) as ISellable).price)
            {
                isPriceTooHigh = true;
                warningSprite.SetActive(isActive);
                errorText.SetActive(isActive);
            }
            else
            {
                isPriceTooHigh = false;
                warningSprite.SetActive(false);
                errorText.SetActive(false);
            }
        }
        public void OnPriceModified(Object o, ArrowButtonsEventArgs e)
        {
            if (!HasItemSet()) { return; }
                SetMenuItem(new MenuItem(currentMenuItem.Value.ID, (int)e.value));
            CheckForHighPrice(e.value);
            Game1.player.restaurantManager.currentRestaurantMenu.ModifyItemPrice(currentMenuItem.Value.ID, (int)(e.value));
            priceText.text = currentMenuItem.Value.price.ToString();
        }
        public int GetCurrentItemID() => dishButton.name == "defaultB" ? -1 : Convert.ToInt16(dishButton.name);
        public bool HasItemSet() => dishButton.name == "defaultB" ? false : true;
        private void ChangeDishButtonSpriteToDefault() => dishButton.SetButtonSprite(new Sprite(dishButton.position, new Rectangle(98, 39, 17, 17), "Art/UI/UI", "defaultB", dishButton.layer), Game1.contentManager).SetButtonName("defaultB");
        private void ChangeDishButtonSpriteToItem(int itemID)
        {
            IAddableToInventory item = Game1.GetItem(itemID);
            dishButton.SetButtonSprite(new Sprite(dishButton.position, item.sprite.tilemapLocationRect, item.sprite.texturePath, item.ID.ToString(), dishButton.layer).SetScale(Helper.FitSizeIntoBounds(item.sprite.size, new Vector2(17)).X), Game1.contentManager).SetButtonName(item.ID.ToString());
        }
        public void SetMenuItem(MenuItem menuItem)
        {
            currentMenuItem = menuItem;
            ChangeDishButtonSpriteToItem(currentMenuItem.Value.ID);
            dishNameText.text = Game1.GetLocalizedText(currentMenuItem.Value.ID.ToString());
            priceArrows.SetValue(currentMenuItem.Value.price);
            priceText.text = currentMenuItem.Value.price.ToString();
            CheckForHighPrice(menuItem.price);
        }
        public override void Update(GameTime gameTime)
        {
            if (!isActive) { return; }
            base.Update(gameTime);
            if (InputManager.GetMouseRect().Intersects(collisionRect))
            {
                if (!isMouseHoveringOver)
                {
                    dishNameText.SetActive(true);
                    priceArrows.SetActive(true);
                    priceText.SetActive(true);
                    removeDishButton.SetActive(true);
                    errorText.SetActive(isPriceTooHigh);
                    warningSprite.SetActive(isPriceTooHigh);
                }
                isMouseHoveringOver = true;

            }
            else
            {
                if (isMouseHoveringOver)
                {
                    dishNameText.SetActive(false);
                    priceArrows.SetActive(false);
                    priceText.SetActive(false);
                    removeDishButton.SetActive(false);
                    warningSprite.SetActive(false);
                    errorText.SetActive(false) ;
                }
                isMouseHoveringOver = false;
            }


        }

        public override IActive SetActive(bool active)
        {
            removeDishButton.SetActive(false);
            dishButton.SetActive(active);
            dishNameText.SetActive(false);
            priceArrows.SetActive(false);
            priceText.SetActive(false);
            errorText.SetActive(false);
            warningSprite.SetActive(false);
            return base.SetActive(active);
        }
    }
}

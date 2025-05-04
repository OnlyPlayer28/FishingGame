using Core;
using Core.Components;
using Core.Debug;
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
    public class MenuItemContainer : IMenu
    {
        private Image outline;
        private Button dishNameButton;
        private Button deleteItemButton;
        private ArrowButtons modifyPriceArrows;
        private Text priceText;
        public MenuItem? menuItem { get;private set; }
        public Action openItemSelectionAction { get;  set; }
        public EventHandler OnSelectionScreenOpened { get; set; }

        private string[] defaultText;
        private float price;
        public MenuItemContainer(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            defaultText =new string[] { Game1.GetLocalizedText("Menu_option_1"), "" };
            outline = new Image(new Rect(position,size,(Helper.HexToRgb("#bb8c6e")),layer:layer),true,false);
            dishNameButton = new Button(position + Vector2.One, new Vector2(40,10),layer,"modifyItemButton",false,"click").SetSimpleSprite(new Color(0, 0, 0, 25), Color.Transparent).SetButtonText(defaultText[0],Color.Wheat,Game1.Font_24);
            deleteItemButton = new Button(position + new Vector2(size.X-5,1), new Vector2(4, 5), layer, "deleteItemButton", false, "error").SetSimpleSprite(Helper.HexToRgb("#68232b"), Helper.HexToRgb("#80323b")).SetButtonText("x", Helper.HexToRgb("#edeff7"), Game1.Font_24).ModifyButonTextPosition(new Vector2(-1,-3));
            priceText = new Text(position+new Vector2(size.X - 35, 1), defaultText[1],Color.Wheat,Game1.Font_24, layer:layer);
            modifyPriceArrows = new ArrowButtons(priceText.GetWorldPosition()+new Vector2(-3,2), 9, new Sprite(Vector2.Zero, new Rectangle(24, 37, 3, 5), "Art/UI/UI", layer: layer), true, canvas,name:"priceArrows",color: Helper.HexToRgb("#a06f51"),onCLickSound:"click").SetMinAndMaxValues(1,999).SetloopingValue(false);

            canvas.AddClickableElement(dishNameButton);
            canvas.AddClickableElement(deleteItemButton);
            canvas.AddUIELement(modifyPriceArrows);
            canvas.AddTextElement(priceText);

            dishNameButton.OnButtonClickEvent += OnButtonClick;
            deleteItemButton.OnButtonClickEvent += OnButtonClick;
            modifyPriceArrows.OnValueChangedEvent += OnPriceModified;
        }
        public void OnPriceModified(Object o,ArrowButtonsEventArgs e)
        {
            SetMenuItem(new MenuItem(menuItem.Value.ID, (int)e.value));
            Game1.player.restaurantManager.currentRestaurantMenu.ModifyItemPrice(menuItem.Value.ID, (int)(e.value));
        }
        public void OnButtonClick(Object o, ButtonEventArgs e)
        {
            if (!isActive) { return; }
            if(e.buttonRef.name == "modifyItemButton")
            {
                openItemSelectionAction();
                OnSelectionScreenOpened?.Invoke(this, EventArgs.Empty);
            }
            if(e.buttonRef.name == "deleteItemButton")
            {
                RemoveMenuItem();
            }
        }
        public void SetMenuItem(MenuItem menuItem)
        {
            this.menuItem = menuItem;
            dishNameButton.buttonText.text = Game1.GetItem(menuItem.ID).name;
            priceText.text =/*"price:"+*/ menuItem.price.ToString();
            modifyPriceArrows.SetValue(menuItem.price);
            outline.isActive = false;
            modifyPriceArrows.SetActive(true);
        }
        public void RemoveMenuItem()
        {
            menuItem = null;
            modifyPriceArrows.SetActive(false);
            dishNameButton.buttonText.text = defaultText[0];
            priceText.text = defaultText[1];
        }

        public override IActive SetActive(bool active)
        {
            dishNameButton.isActive= active;
            priceText.isActive= active;
            outline.isActive = active;
            deleteItemButton.SetActive(active);
            modifyPriceArrows.SetActive(active?menuItem is null?false:true:false);

            return base.SetActive(active);
        }
        
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
    }
}

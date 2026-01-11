using Core;
using Core.Components;
using Core.UI;
using Core.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Debug;
using Fishing.Scripts.SaveSystem;

namespace Fishing.Scripts.UI.PauseScreenMenus
{
    internal class RestaurantSettingsMenu : IMenu
    {
        private Text restaurantOpeningHoursText;
        private Text bestSellingItemsText;
        private Text customersThisWeekText;
        private Text averageCustomerSatisfactionText;
        private Text openRestaurantToggleText;
        public Toggle openRestaurantToggle { get; private set; }
        private Image arrowsDisableScreen;

        public EventHandler OnrestarantOpenToggleEvent { get; set; }
        private ArrowButtons arrowButtons;
        private ArrowButtons closingArrows;

        private ColorPerPercentage[] satisfactionColorGradient = {  new ColorPerPercentage(new Color(162, 75, 58), .2f), new ColorPerPercentage(new Color(116, 156, 86), 1), new ColorPerPercentage(new Color(209, 140, 83), .5f) };
        private Image warningSprite;
        private bool hasWarnings = false;
        private Text warningText;
        public RestaurantSettingsMenu(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            satisfactionColorGradient.OrderBy(p => p.percentage).ToArray();
            restaurantOpeningHoursText = new Text(position + new Vector2(1, 1)+new Vector2(0,10), "openingHours",Color.Wheat, Game1.Font_Big, layer:layer);
            bestSellingItemsText = new Text(position + Vector2.One + new Vector2(0, 20), "", Color.Wheat, Game1.Font_Big, layer: layer);
            customersThisWeekText = new Text(position+Vector2.One +new Vector2(0,50),"",Color.Wheat,Game1.Font_Big, layer:layer);  
            averageCustomerSatisfactionText = new Text(position+Vector2.One+new Vector2(0,55),"",Color.Wheat,Game1.Font_Big,layer:layer);
            openRestaurantToggleText = new Text(position + Vector2.One, Game1.GetLocalizedText("Restaurant_option_1"), Color.Wheat, Game1.Font_Big, layer: layer);
            openRestaurantToggle = new Toggle(position+Vector2.One+new Vector2(50,2), new Vector2(5), layer: layer, new Color(160,111,81), new Color(84,36,36), Helper.HexToRgb("#da863e"), canvas).SetValue(false);
            arrowsDisableScreen = new Image(new Rect(position + new Vector2(1, 11), new Vector2(100, 9), Helper.HexToRgb("#6e3b34"), true, layer - .001f));
            warningSprite = warningSprite = new Image(new Sprite(openRestaurantToggle.position + new Vector2(10, 0), new Rectangle(119, 61, 7, 8), "Art/UI/UI", "warning", layer - .0000001f).SetScale(.5f), true, false);
            warningText = new Text(warningSprite.position+new Vector2(5,-3),Game1.GetLocalizedText("ErrorNoMenu"),ReferenceHolder.Red,Game1.Font_Small, layer: layer - .0000001f);

            canvas.AddTextElement(restaurantOpeningHoursText);
            canvas.AddTextElement(bestSellingItemsText);
            canvas.AddTextElement(customersThisWeekText);
            canvas.AddTextElement(averageCustomerSatisfactionText);
            canvas.AddTextElement(openRestaurantToggleText);
            canvas.AddUIELement(warningSprite);
            canvas.AddTextElement(warningText);

            arrowButtons = new ArrowButtons(position + new Vector2(27, 12), 12, new Sprite(Vector2.Zero,new Rectangle(7,37,4,7),"Art/UI/UI","",layer), true,canvas, "click","openingArrows", Helper.HexToRgb("#a06f51")).SetValue(Game1.player.restaurantManager.openingHour).SetMinAndMaxValues(0,23);
            closingArrows = new ArrowButtons(position + new Vector2(56, 12), 12, new Sprite(Vector2.Zero, new Rectangle(7, 37, 4, 7), "Art/UI/UI", "", layer), true, canvas, "click", "closingArrows", Helper.HexToRgb("#a06f51")).SetValue(Game1.player.restaurantManager.closingHour).SetMinAndMaxValues(0, 23);
            canvas.AddUIELement(arrowButtons);
            canvas.AddUIELement(closingArrows);
            canvas.AddUIELement(openRestaurantToggle);
            canvas.AddUIELement(arrowsDisableScreen);

            arrowButtons.OnValueChangedEvent += OnOpeningHoursChanged;
            closingArrows.OnValueChangedEvent += OnOpeningHoursChanged;

            Game1.player.restaurantManager.OnRestaurantStatChangeEvent += OnRestaurantStatsUpdate;
            openRestaurantToggle.OnToggleClickedEvent += OnRestaurantOpenToggle;
            OnRestaurantStatsUpdate(this, EventArgs.Empty);

            OnrestarantOpenToggleEvent += Game1.player.restaurantManager.OnRestaurantOpenToggle;
            SaveManager.OnSaveFileLoadedEvent += OnSaveGameLoaded;
        }
        public override IActive SetActive(bool active)
        {
            restaurantOpeningHoursText.isActive = active;
            bestSellingItemsText.SetActive(active);
            warningSprite.SetActive(active?hasWarnings:false);
            warningText.SetActive(active?hasWarnings:false);
            customersThisWeekText.SetActive(active);
            averageCustomerSatisfactionText.SetActive(active);
            openRestaurantToggle.SetActive(active);
            arrowButtons.SetActive(active);
            closingArrows.SetActive(active);
            openRestaurantToggleText.SetActive(active);
            arrowsDisableScreen.SetActive(active? (!openRestaurantToggle.isToggled):(false));

            return base.SetActive(active);
        }
        private void OnSaveGameLoaded(Object o,SaveFileEventArgs e)
        {

            openRestaurantToggle.SetValue(e.saveFile.isServingCustomersToggleToggled);
            OnRestaurantStatsUpdate(this, EventArgs.Empty);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
        private void OnRestaurantOpenToggle(Object o,ToggleEventArgs e)
        {
            if (isActive)
            {
                arrowsDisableScreen.SetActive(!e.isToggled);
            }
            OnrestarantOpenToggleEvent?.Invoke(openRestaurantToggle, EventArgs.Empty);
        }
        private void OnOpeningHoursChanged(object o, ArrowButtonsEventArgs e)
        {
            if (e.name == "openingArrows")
            {
                Game1.player.restaurantManager.SetOpeningHours((int)e.value);
            }else
            {
                Game1.player.restaurantManager.SetClosingHours((int)e.value);
            }
        }
        public void OnRestaurantStatsUpdate(Object o,EventArgs e)
        {
            restaurantOpeningHoursText.text = $"open from:    {(Game1.player.restaurantManager.openingHourTemporary?? Game1.player.restaurantManager.openingHour).ToString().PadRight(3)}    to:{(Game1.player.restaurantManager.closingHourTemporary?? Game1.player.restaurantManager.closingHour).ToString().PadLeft(6)}";
            bestSellingItemsText.text = Game1.player.restaurantManager.GetBestSellingStatsAsString();
            customersThisWeekText.text = Game1.GetLocalizedText("Restaurant_option_3",Game1.player.restaurantManager.numberOfCustomersToday.ToString());
            averageCustomerSatisfactionText.text = Game1.GetLocalizedText("Restaurant_option_4", ((int)(Game1.player.restaurantManager.averageSatisfactionToday * 100)).ToString());
            for (int i = 0; i < satisfactionColorGradient.Length; i++)
            {
                if (Game1.player.restaurantManager.averageSatisfactionToday <= satisfactionColorGradient[i].percentage)
                {
                    averageCustomerSatisfactionText.color = satisfactionColorGradient [i].color;
                    return;
                }
            }
        }
        public override void Update(GameTime gameTime)
        {
            if (!isActive) { return; }
            if (openRestaurantToggle.isToggled)
            {
                if (Game1.player.restaurantManager.currentRestaurantMenu.IsEmpty())
                {
                    hasWarnings = true;
                    if (!warningSprite.isActive)
                    {
                        warningSprite.SetActive(true);
                        warningText.SetActive(true);
                    }
                }
                else
                {
                    hasWarnings = false;
                    warningSprite.SetActive(false);
                    warningText.SetActive(false);
                }

            }
            else
            {
                hasWarnings = false;
                warningSprite.SetActive(false);
                warningText.SetActive(false);
            }

                base.Update(gameTime);
        }
    }
}

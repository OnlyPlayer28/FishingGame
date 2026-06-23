using Core;
using Core.Audio;
using Core.Components;
using Core.Debug;
using Core.InventoryManagement;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.SaveSystem;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Newspaper
{
    internal class NewspaperMenu : IMenu
    {
        private Image backdrop;
        private Text titleText;
        private Text constantSectionTitleText;
        private Text dateText;
        private Text onSaleTitleText;
        private Text specialsText;
        private Button[] constantStockButtons;
        private Button[] onSaleStockButtons;
        private Button[] specialStockButtons;
        private Image newsDivider;
        private Image adDivider;
        private Image titleDivider;
        private Image border;
        private Text adText;
        private Text newsText;

        private NewspaperInventoryData newspaperData;

        private bool shouldRegenerateStock;
        private string[] adIDs;
        private string[] highSatisfactionIDs;
        private string[] lowSatisfactionIDs;
        private string[] highPricesIDs;

        private float[] discounts = new[] { .5f,.6f,.7f };
        private float currentDiscount;
        public NewspaperMenu(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {

            backdrop = new Image(new Rect(new Vector2(15,1), new Vector2(98, 126), new Color(231,213,179), new Color(231, 213, 179), layer - .0001f),isActive:false);
            border = new Image(new Rect(backdrop.position+Vector2.One, new Vector2(96,124), new Color(192, 148, 115), layer: backdrop.layer - .00001f), true, false);
            newsDivider = new Image(new Line(backdrop.position+new Vector2(4,77), new Vector2(90,1), new Color(192, 148, 115), layer - .001f),isActive:false);
            adDivider = new Image(new Line(backdrop.position + new Vector2(4, 110), new Vector2(90, 1), new Color(192, 148, 115), layer - .001f), isActive: false);
            titleDivider = new Image(new Line(backdrop.position+new Vector2(7, 11), new Vector2(84, 2), new Color(192, 148, 115), layer - .001f), isActive: false);
            titleText = new Text(new Vector2(55, 2), Game1.GetLocalizedText("NewspaperTitle"), ReferenceHolder.DarkBlue, Game1.Font_Big, layer: layer - .0001f);
            titleText.scale = 1.5f;
            constantSectionTitleText = new Text(new Vector2(25, 15), Game1.GetLocalizedText("NewspaperConstantStock"),ReferenceHolder.DarkBlue, Game1.Font_Big, layer: layer - .0001f);
            dateText = new Text(new Vector2(97,0), DayNightSystem.GetCurrentDate().ToString("EUDY", default), ReferenceHolder.DarkBlue, Game1.Font_Small, layer: layer - .0001f);
            onSaleTitleText = new Text(new Vector2(45, 40), Game1.GetLocalizedText("NewspaperSale"), ReferenceHolder.Red, Game1.Font_Big, layer: layer - .0001f);
            specialsText = new Text(new Vector2(35, 52), Game1.GetLocalizedText("NewspaperSpecial"), ReferenceHolder.Gold, Game1.Font_Big, layer: layer - .0001f);
            adText = new Text(backdrop.position + new Vector2(5, 112), Game1.GetLocalizedText("NewspaperAdNone"), ReferenceHolder.DarkBlue, Game1.Font_Big, layer: specialsText.layer);
            newsText = new Text(backdrop.position + new Vector2(5, 79), Game1.GetLocalizedText("NewspaperNews_LowSatisfaction1"), ReferenceHolder.DarkBlue, Game1.Font_Big, layer: specialsText.layer);

            newspaperData = FileWriter.ReadJson<NewspaperInventoryData>(Game1.contentManager.RootDirectory+"/Data/Settings/newspaper.json");

            SetupButtons(1, 7, 2, 10, new Color(192,148,115), new Vector2(8, 22), out constantStockButtons);
            SetupButtons(1, 2, 58, 12, ReferenceHolder.Red, new Vector2(8, 39), out onSaleStockButtons);
            SetupButtons(1, 2, 3, 10, new Color(218,134,62), new Vector2(37, 61), out specialStockButtons);

            canvas.CreateElementGroup("NewspaperMenu");
            canvas.AddElement("NewspaperMenu", titleText, constantSectionTitleText, dateText, onSaleTitleText, specialsText,adText,newsText);
            canvas.AddElement("NewspaperMenu", newsDivider, titleDivider, border, backdrop,adDivider);

            adIDs = Game1.currentLanguage.translations.Keys.Where(p => p.Contains("NewspaperAd_")).ToArray();
            highSatisfactionIDs = Game1.currentLanguage.translations.Keys.Where(p => p.Contains("NewspaperNews_HighSatisfaction")).ToArray();
            lowSatisfactionIDs = Game1.currentLanguage.translations.Keys.Where(p => p.Contains("NewspaperNews_LowSatisfaction")).ToArray();
            highPricesIDs = Game1.currentLanguage.translations.Keys.Where(p => p.Contains("NewspaperNews_HighPrices")).ToArray();

            RegenerateStock();
            GenerateAd();
            GenerateNewsArticle();

            SaveManager.OnSaveFileLoadedEvent += OnSaveLoaded;
        }
        private void OnSaveLoaded(Object o,SaveFileEventArgs e)
        {
            RegenerateStock();
            GenerateAd();
            GenerateNewsArticle();
        }
        private void RegenerateStock()
        {
            currentDiscount = 1 - discounts[ReferenceHolder.random.Next(0, discounts.Length)];
            onSaleTitleText.text = Game1.GetLocalizedText("NewspaperSale",("-")+((int)((1-currentDiscount)*100)).ToString());
            GenerateRegularStock();
            GenerateSpecialStock();
            GenerateOnSaleStock();
            DayNightSystem.OnNewDayEvent += OnNewDay;
        }
        private void GenerateAd()
        {
            if(Game1.player.hasPurchasedAdUpgrade)
            {
                adText.text = Game1.GetLocalizedText(adIDs[ReferenceHolder.random.Next(0, adIDs.Length)]);
            }
            else
            {
                adText.text = Game1.GetLocalizedText("NewspaperAdNone");
            }
        }
        private void GenerateNewsArticle()
        {
            if(Game1.player.restaurantManager.currentRestaurantMenu.menuItems.Any(p => p.price > Game1.player.restaurantManager.customerManager.maxPriceTolerance))
            {
                newsText.text = Game1.GetLocalizedText(highPricesIDs[ReferenceHolder.random.Next(0, highPricesIDs.Length)]);
            }else if (DayNightSystem.allDaysSum <2)
            {
                newsText.text = Game1.GetLocalizedText("NewspaperNews_BrandNewRestaurant");
            }
            else if(Game1.player.restaurantManager.averageSatisfactionLast7Days.Sum()/ Game1.player.restaurantManager.averageSatisfactionLast7Days.Count() >= 75f)
            {
                Game1.GetLocalizedText(highSatisfactionIDs[ReferenceHolder.random.Next(0, highSatisfactionIDs.Length)]);
            }
            else if(Game1.player.restaurantManager.averageSatisfactionLast7Days.Sum() / Game1.player.restaurantManager.averageSatisfactionLast7Days.Count() < 75f)
            {
                Game1.GetLocalizedText(lowSatisfactionIDs[ReferenceHolder.random.Next(0, lowSatisfactionIDs.Length)]);
            }
            

            
        }
        private void OnNewDay(Object o,EventArgs e)
        {
            shouldRegenerateStock = true;
        }
        private void GenerateRegularStock()
        {
            int[] generatedStock = newspaperData.GetRandomStock(newspaperData.GetStockCount(StockType.Constant), StockType.Constant, ReferenceHolder.random);
            for (int i = 0; i < generatedStock.Length; i++)
            {
                SetupButton(constantStockButtons[i], generatedStock[i]);
            }
        }
        private void GenerateSpecialStock()
        {
            int[] generatedStock = newspaperData.GetRandomStock(2, StockType.Special, ReferenceHolder.random);
            for (int i = 0; i < generatedStock.Length; i++)
            {
                SetupButton(specialStockButtons[i], generatedStock[i]);
            }
        }

        private void GenerateOnSaleStock()
        {
            int[] generatedStock = newspaperData.GetRandomStock(2, StockType.Special, ReferenceHolder.random);
            for (int i = 0; i < generatedStock.Length; i++)
            {
                SetupButton(onSaleStockButtons[i], generatedStock[i],true);
            }
        }
        private void SetupButton(Button button,int ID,bool isDiscounted = false)
        {
            button.SetButtonIcon(Game1.GetItem(ID).sprite, Game1.contentManager,Vector2.One,true);
            button.name = ID.ToString();
            button.SetButtonText(isDiscounted?((int)((Game1.GetItem(ID) as ISellable).price*currentDiscount)).ToString()+"g":(Game1.GetItem(ID) as ISellable).price.ToString() + "g", Color.Black, Game1.Font_Small);
            button.ModifyButonTextPosition(button.size-new Vector2(5,8));
            button.LoadContent(Game1.contentManager);
        }
        private void OnButtonClick(Object o,ButtonEventArgs e)
        {
            if(e.buttonRef.name == "") { return; }
            IAddableToInventory item = Game1.GetItem(Convert.ToInt16(e.buttonRef.name));
            int price = onSaleStockButtons.Contains(e.buttonRef) ?  (int)((item as ISellable).price * currentDiscount): (item as ISellable).price;
            if (Game1.player.money>= price)
            {
                Game1.player.totalMoneySpentOnNewspapaerPurchases += price;
                Game1.player.inventory.AddItem(item.ID, 1);
                Game1.player.GiveMoney(-price);
                AudioManager.PlayCue("cash_register");
            }
            else
            {
                AudioManager.PlayCue("error");
            }
        }
        private void SetupButtons(int rows,int buttonsPerRow, int buttonSpacing,int buttonWidth,Color color,Vector2 posOffset,out Button[] buttonArrayToAddTo)
        {
            buttonArrayToAddTo = new Button[rows*buttonsPerRow];
            int i = 0;
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < buttonsPerRow; x++)
                {
                    buttonArrayToAddTo[i] = new Button(Helper.GetRectFromVector2(this.backdrop.position+posOffset+new Vector2(x*(buttonWidth+buttonSpacing),y*(buttonWidth+buttonSpacing)),new Vector2(buttonWidth)),color,color*.5f,this.layer-.001f,isActive:false);
                    buttonArrayToAddTo[i].OnButtonClickEvent += OnButtonClick;
                    canvas.AddClickableElement(buttonArrayToAddTo[i]);
                    i++;
                }
            }
        }
        public override IActive SetActive(bool active)
        {
            if (active)
            {
                if (shouldRegenerateStock)
                {
                    shouldRegenerateStock = false;
                    RegenerateStock();
                    GenerateAd();
                    GenerateNewsArticle();
                    dateText.text = DayNightSystem.GetCurrentDate().ToString("EUDY", default);
                }
            }
            canvas.SetGroupElementsActive("NewspaperMenu",active);
            foreach (var item in constantStockButtons)
            {
                item?.SetActive(active);
            }
            foreach (var item in onSaleStockButtons)
            {
                item.SetActive(active);
            }
            foreach (var item in specialStockButtons)
            {
                item.SetActive(active);
            }

            return base.SetActive(active);
        }
    }
}

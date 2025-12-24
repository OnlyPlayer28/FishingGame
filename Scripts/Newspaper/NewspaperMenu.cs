using Core;
using Core.Audio;
using Core.Components;
using Core.Debug;
using Core.InventoryManagement;
using Core.UI;
using Core.UI.Elements;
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
        private Text saleDiscountSizeText;
        private Text specialsText;
        private Button[] constantStockButtons;
        private Button[] onSaleStockButtons;
        private Button[] specialStockButtons;
        private Image dateDivider;
        private Image titleDivider;

        private NewspaperInventoryData newspaperData;
        public NewspaperMenu(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            backdrop = new Image(new Rect(new Vector2(15,1), new Vector2(98, 126), new Color(231,213,179), new Color(231, 213, 179), layer - .0001f),isActive:false);
            dateDivider = new Image(new Line(new Vector2(17,5), new Vector2(94,1), new Color(37, 58, 94)*.8f, layer - .0001f),isActive:false);
            titleDivider = new Image(new Line(new Vector2(22, 19), new Vector2(86, 1), new Color(37, 58, 94)*.8f, layer - .0001f), isActive: false);
            titleText = new Text(new Vector2(42, 7), Game1.GetLocalizedText("NewspaperTitle"), new Color(37, 58, 94), Game1.Font_Big, layer: layer - .0001f);
            titleText.scale = 1.5f;
            constantSectionTitleText = new Text(new Vector2(25, 20), Game1.GetLocalizedText("NewspaperConstantStock"), new Color(37, 58, 94), Game1.Font_Big, layer: layer - .0001f);
            dateText = new Text(new Vector2(93, -1), DayNightSystem.GetCurrentDate().ToString("EUDY", default), new Color(37, 58, 94), Game1.Font_Small, layer: layer - .0001f);
            onSaleTitleText = new Text(new Vector2(30, 64), Game1.GetLocalizedText("NewspaperSale"), ReferenceHolder.Red, Game1.Font_Big, layer: layer - .0001f);
            saleDiscountSizeText = new Text(new Vector2(50, 60), Game1.GetLocalizedText("NewspaperSalePercentage","-50"), ReferenceHolder.Red, Game1.Font_Big, layer: layer - .0001f);
            specialsText = new Text(new Vector2(30, 80), Game1.GetLocalizedText("NewspaperSpecial"), ReferenceHolder.Gold, Game1.Font_Big, layer: layer - .0001f);

            newspaperData = FileWriter.ReadJson<NewspaperInventoryData>(Game1.contentManager.RootDirectory+"/Data/Settings/newspaper.json");

            SetupButtons(2, 5, 2, 14, ReferenceHolder.LightGray, new Vector2(26, 30), out constantStockButtons);
            SetupButtons(1, 1, 2, 15, ReferenceHolder.Red, new Vector2(79, 64), out onSaleStockButtons);
            SetupButtons(1, 2, 36, 16, ReferenceHolder.Gold, new Vector2(30, 90), out specialStockButtons);
            canvas.AddUIELement(backdrop);
            canvas.AddTextElement(titleText);
            canvas.AddTextElement(constantSectionTitleText);
            canvas.AddTextElement(dateText);
            canvas.AddTextElement(onSaleTitleText);
            canvas.AddTextElement(saleDiscountSizeText);
            canvas.AddTextElement(specialsText);
            canvas.AddUIELement(dateDivider);
            canvas.AddUIELement(titleDivider);

            RegenerateStock();
        }
        private void RegenerateStock()
        {
            GenerateRegularStock();
            GenerateSpecialStock();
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
        private void SetupButton(Button button,int ID)
        {
            button.SetButtonIcon(Game1.GetItem(ID).sprite, Game1.contentManager,Vector2.One,true);
            button.name = ID.ToString();
            button.SetButtonText((Game1.GetItem(ID) as ISellable).price.ToString() + "g", Color.Black, Game1.Font_Small);
            button.ModifyButonTextPosition(button.size-new Vector2(5,8));
            button.LoadContent(Game1.contentManager);
        }
        private void OnButtonClick(Object o,ButtonEventArgs e)
        {
            if(e.buttonRef.name == "") { return; }
            IAddableToInventory item = Game1.GetItem(Convert.ToInt16(e.buttonRef.name));
            if(Game1.player.money>= (item as ISellable).price)
            {
                Game1.player.inventory.AddItem(item.ID, 1);
                Game1.player.GiveMoney(-(item as ISellable).price);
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
                    buttonArrayToAddTo[i] = new Button(Helper.GetRectFromVector2(posOffset+new Vector2(x*(buttonWidth+buttonSpacing),y*(buttonWidth+buttonSpacing)),new Vector2(buttonWidth)),color,color*.5f,this.layer-.001f,isActive:false);
                    buttonArrayToAddTo[i].OnButtonClickEvent += OnButtonClick;
                    canvas.AddClickableElement(buttonArrayToAddTo[i]);
                    i++;
                }
            }
        }
        public override IActive SetActive(bool active)
        {
            if (active) { RegenerateStock();dateText.text = DayNightSystem.GetCurrentDate().ToString("EUDY", default); }
            backdrop.SetActive(active);
            titleText.SetActive(active);
            constantSectionTitleText.SetActive(active);
            dateText.SetActive(active);
            onSaleTitleText.SetActive(active);
            saleDiscountSizeText.SetActive(active);
            specialsText.SetActive(active);
            titleDivider.SetActive(active);
            dateDivider.SetActive(active);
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

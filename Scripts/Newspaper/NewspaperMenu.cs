using Core;
using Core.Components;
using Core.Debug;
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
        public NewspaperMenu(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            backdrop = new Image(new Rect(new Vector2(15,1), new Vector2(98, 126), ReferenceHolder.White, ReferenceHolder.White, layer - .0001f),isActive:false);
            titleText = new Text(new Vector2(42, 8), Game1.GetLocalizedText("NewspaperTitle"), new Color(0, 0, 0), Game1.Font_Big, layer: layer - .0001f);
            titleText.scale = 1.5f;
            constantSectionTitleText = new Text(new Vector2(25, 20), Game1.GetLocalizedText("NewspaperConstantStock"), new Color(0, 0, 0), Game1.Font_Big, layer: layer - .0001f);
            dateText = new Text(new Vector2(93, 0), DayNightSystem.GetCurrentDate().ToString("EUDY", default), Color.Black, Game1.Font_Small, layer: layer - .0001f);
            onSaleTitleText = new Text(new Vector2(30, 64), Game1.GetLocalizedText("NewspaperSale"), ReferenceHolder.Red, Game1.Font_Big, layer: layer - .0001f);
            saleDiscountSizeText = new Text(new Vector2(50, 60), Game1.GetLocalizedText("NewspaperSalePercentage","-50"), ReferenceHolder.Red, Game1.Font_Big, layer: layer - .0001f);
            specialsText = new Text(new Vector2(30, 80), Game1.GetLocalizedText("NewspaperSpecial"), ReferenceHolder.Gold, Game1.Font_Big, layer: layer - .0001f);

            SetupButtons(2, 5, 2, 14, ReferenceHolder.LightGray, new Vector2(26, 30), out constantStockButtons);
            SetupButtons(1, 1, 2, 15, ReferenceHolder.Red, new Vector2(79, 64), out onSaleStockButtons);
            canvas.AddUIELement(backdrop);
            canvas.AddTextElement(titleText);
            canvas.AddTextElement(constantSectionTitleText);
            canvas.AddTextElement(dateText);
            canvas.AddTextElement(onSaleTitleText);
            canvas.AddTextElement(saleDiscountSizeText);
            canvas.AddTextElement(specialsText);
        }
        private void SetupButtons(int rows,int buttonsPerRow, int buttonSpacing,int buttonWidth,Color color,Vector2 posOffset,out Button[] buttonArrayToAddTo)
        {
            buttonArrayToAddTo = new Button[rows*buttonsPerRow];
            int i = 0;
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < buttonsPerRow; x++)
                {
                    buttonArrayToAddTo[i] = new Button(Helper.GetRectFromVector2(posOffset+new Vector2(x*(buttonWidth+buttonSpacing),y*(buttonWidth+buttonSpacing)),new Vector2(buttonWidth)),color,Color.Transparent,this.layer-.001f,isActive:false);
                    canvas.AddClickableElement(buttonArrayToAddTo[i]);
                    i++;
                }
            }
        }
        public override IActive SetActive(bool active)
        {
            backdrop.SetActive(active);
            titleText.SetActive(active);
            constantSectionTitleText.SetActive(active);
            dateText.SetActive(active);
            onSaleTitleText.SetActive(active);
            saleDiscountSizeText.SetActive(active);
            specialsText.SetActive(active);
            foreach (var item in constantStockButtons)
            {
                item?.SetActive(active);
            }
            foreach (var item in onSaleStockButtons)
            {
                item.SetActive(active);
            }

            return base.SetActive(active);
        }
    }
}

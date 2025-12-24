using Core;
using Core.Components;
using Core.Debug;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.Crafting;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Fishing.Scripts.UI
{
    internal class CraftingGuideRow
    {
        private Image craftingResult;
        private Image[] itemsNeededForCrafting;
        private Text[] itemAmountsNeeded;
        private Image arrowSprite;

        public CraftingGuideRow(Sprite craftingResult, Sprite[] itemsNeededForCrafting, int[] itemAmountsNeeded, int spacing,int iconSize, Vector2 startingPos,Canvas canvas)
        {
            this.itemsNeededForCrafting = new Image[itemsNeededForCrafting.Length];
            this.itemAmountsNeeded = new Text[itemsNeededForCrafting.Length+1];
            this.craftingResult = new Image(craftingResult,true,false);
            this.craftingResult.objectToDraw.scale = Helper.FitSizeIntoBounds(this.craftingResult.size, new Vector2(iconSize)).X;
            this.craftingResult.position = startingPos;
            this.itemAmountsNeeded[0] = new Text(this.craftingResult.position+new Vector2(4,0), itemAmountsNeeded[0].ToString(), Color.White, Game1.Font_Small, "", layer: craftingResult.layer, isActive: false);
            arrowSprite = new Image(new Sprite(startingPos + new Vector2(iconSize + 2, 0), new Rectangle(24,37,3,5), "Art/UI/UI", layer: craftingResult.layer).SetColor(ReferenceHolder.DarkBrown),true,false);
            canvas.AddUIELement(this.craftingResult);
            canvas.AddTextElement(this.itemAmountsNeeded[0]);
            canvas.AddUIELement(arrowSprite);
            for (int i = 0; i < this.itemsNeededForCrafting.Length; i++)
            {
                this.itemsNeededForCrafting[i] = new Image(itemsNeededForCrafting[i],true,false);
                this.itemsNeededForCrafting[i].position = startingPos + new Vector2((iconSize + (5*spacing))  + (i* (iconSize+spacing)), 0);
                this.itemsNeededForCrafting[i].objectToDraw.scale = Helper.FitSizeIntoBounds(this.itemsNeededForCrafting[i].size, new Vector2(iconSize)).X;
                this.itemAmountsNeeded[i + 1] = new Text(this.itemsNeededForCrafting[i].position+new Vector2(-3,0), itemAmountsNeeded[i + 1].ToString(), Color.White, Game1.Font_Small, "", layer: craftingResult.layer, isActive: false);
                canvas.AddUIELement(this.itemsNeededForCrafting[i]);
                canvas.AddTextElement(this.itemAmountsNeeded[i + 1]);
            }
            LoadContent();
        }
        private void LoadContent()
        {
            craftingResult.LoadContent(Game1.contentManager);
            arrowSprite.LoadContent(Game1.contentManager);
            foreach (var item in itemsNeededForCrafting)
            {
                item.LoadContent(Game1.contentManager);
            }
        }
        public void AddPosition(Vector2 positionToAdd)
        {
            craftingResult.position += positionToAdd;
            arrowSprite.position += positionToAdd;
            foreach (var item in itemsNeededForCrafting)
            {
                item.position += positionToAdd;
            }
            foreach (var item in itemAmountsNeeded)
            {
                item.setPosition(item.GetWorldPosition() + positionToAdd);
            }
        }
        public float GetYPos() => craftingResult.position.Y;
        public void SetActive(bool active)
        {
            craftingResult.SetActive(active);
            arrowSprite.SetActive(active);
            foreach (var item in itemsNeededForCrafting)
            {
                item.SetActive(active);
            }
            foreach (var item in itemAmountsNeeded)
            {
                item.SetActive(active);
            }
        }
        public void RemoveElementsFromCanvas(Canvas canvas)
        {
            foreach (var item in itemsNeededForCrafting)
            {
                canvas.RemoveElement(item);
            }
            canvas.RemoveElement(craftingResult);
            canvas.RemoveElement(arrowSprite);
            foreach (var item in itemAmountsNeeded)
            {
                canvas.RemoveElement(item);
            }
        }
    }
    internal class CraftingGuideScreen : IMenu
    {
        private List<CraftingGuideRow> rows;

        private int rowsPerPage;
        private int iconSize;
        private int iconSpacing;

        private ArrowButtons movePageButtons;
        private List<CraftingRecipe> recipes;
        private Image[] dividers;

        private Image backdrop;

        public CraftingGuideScreen(Vector2 position,int width, int rowsPerPage, float layer, Canvas canvas,List<CraftingRecipe> recipes,int iconSize = 16,int iconSpacing = 2, string name = "defaultMenu") 
            : base(position, new Vector2(width,(iconSize+iconSpacing)*rowsPerPage), layer, canvas, name)
        {
            rows = new List<CraftingGuideRow>();
            this.recipes = recipes; 
            this.iconSize = iconSize;
            this.iconSpacing = iconSpacing;
            this.rowsPerPage = rowsPerPage;

            movePageButtons = new ArrowButtons(position+new Vector2(this.size.X-6,1),(int)size.Y-10, new Sprite(Vector2.Zero, new Rectangle(56, 29, 5, 4), "Art/UI/UI", layer: layer).SetSpriteEffects(SpriteEffects.FlipVertically),false,canvas,isVertical:true,valueIncrement:-1);
            movePageButtons.SetMinAndMaxValues(-recipes.Count, recipes.Count);
            movePageButtons.SetloopingValue(false);
            backdrop = new Image(new Rect(position, size, ReferenceHolder.Brown, true, layer+.0001f), false, false);

            canvas.AddUIELement(backdrop);
            canvas.AddUIELement(movePageButtons);

            backdrop.LoadContent(Game1.contentManager);
            movePageButtons.LoadContent(Game1.contentManager);

            GenerateRows();
            GenerateDividers();

            movePageButtons.OnValueChangedEvent += OnArrowButtonsPressed;
        }

        private void GenerateDividers()
        {
            dividers = new Image[rowsPerPage - 1];
            for (int i = 0; i < dividers.Length; i++)
            {
                dividers[i] = new Image(new Line(this.position + new Vector2(1, GetRowYOffset(i+1)-2), new Vector2(this.size.X - 2, 1), ReferenceHolder.DarkBrown, this.layer),true,isActive);
                canvas.AddUIELement(dividers[i]);
            }

        }
        public void SetNewCraftingRecipes(List<CraftingRecipe> recipes)
        {
            this.recipes = recipes;
            movePageButtons.SetMinAndMaxValues(-this.recipes.Count, this.recipes.Count);

            foreach (var item in rows)
            {
                item.RemoveElementsFromCanvas(canvas);
            }

            rows = new List<CraftingGuideRow>();
            movePageButtons.SetValue(0);
            GenerateRows();
        }
        
        private int GetRowYOffset(int index)=> ((iconSize + iconSpacing) * index);
        private void GenerateRows()
        {
            int i = 0;
            if(recipes.Count == 0) { return; }
            foreach (var item in recipes)
            {
                int[] amountText = new int[item.input.Count+1];
                Sprite[] itemsNeededForCrafting = new Sprite[item.input.Count];
                for (int y = 0; y < item.input.Count; y++)
                {
                    itemsNeededForCrafting[y] = new Sprite(Game1.GetItem(item.input[y].ID).sprite);
                }
                amountText[0] = item.output[0].amount;
                for (int x = 0; x < amountText.Length; x++)
                {
                    //TODO: add amount text
                    if(x == 0) { continue; }
                    amountText[x] = item.input[x-1].amount;
                }
                rows.Add(new CraftingGuideRow(new Sprite(Game1.GetItem(item.output.First().ID).sprite), itemsNeededForCrafting, amountText, iconSpacing, iconSize, this.position + new Vector2(0,GetRowYOffset(i)), canvas));
                
                if( i >= rowsPerPage)
                {
                    rows[i].SetActive(false);
                }
                else
                {
                    rows[i].SetActive(isActive);
                }
                i++;
            }
        }
        private void OnArrowButtonsPressed(Object o,ArrowButtonsEventArgs e)
        {
            if(e.value == e.lastValue) { return; }
            for (int i = 0; i < rows.Count; i++)
            {
                rows[i].AddPosition(new Vector2(0,(iconSize+iconSpacing)*(e.value < e.lastValue? -1:1)));
                 rows[i].SetActive((i +e.value >= rowsPerPage) || (e.value< 0&&i < -(e.value))?false:true);
            }

        }
        public override IActive SetActive(bool active)
        {
            movePageButtons.SetActive(active);
            backdrop.SetActive(active);
            rows.ForEach(row => row.SetActive(active));
            if (active) {
                for (int i = 0; i < rows.Count; i++)
                {
                    if (i >= rowsPerPage) { rows[i].SetActive(false); }
                    else { rows[i].SetActive(true); }
                }
            }
            else
            {
                rows.ForEach(row => row.SetActive(false));
            }
            foreach (var item in dividers)
            {
                item.SetActive(active);
            }
            return base.SetActive(active);
        }
    }
}

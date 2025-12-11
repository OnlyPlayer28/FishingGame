using Core;
using Core.Components;
using Core.Debug;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.Crafting;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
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

        public CraftingGuideRow(Sprite craftingResult, Sprite[] itemsNeededForCrafting, Text[] itemAmountsNeeded, int spacing,int iconSize, Vector2 startingPos,Canvas canvas)
        {
            this.itemsNeededForCrafting = new Image[itemsNeededForCrafting.Length];
            this.craftingResult = new Image(craftingResult,true,false);
            this.craftingResult.objectToDraw.scale = Helper.FitSizeIntoBounds(this.craftingResult.size, new Vector2(iconSize)).X;
            this.craftingResult.position = startingPos;
            canvas.AddUIELement(this.craftingResult);
            for (int i = 0; i < this.itemsNeededForCrafting.Length; i++)
            {
                this.itemsNeededForCrafting[i] = new Image(itemsNeededForCrafting[i],true,false);
                this.itemsNeededForCrafting[i].position = startingPos + new Vector2((iconSize + (5*spacing))  + (i* (iconSize+spacing)), 0);
                this.itemsNeededForCrafting[i].objectToDraw.scale = Helper.FitSizeIntoBounds(this.itemsNeededForCrafting[i].size, new Vector2(iconSize)).X;
                canvas.AddUIELement(this.itemsNeededForCrafting[i]);
            }
            this.itemAmountsNeeded = itemAmountsNeeded;
        }

        public void AddPosition(Vector2 positionToAdd)
        {
            craftingResult.position += positionToAdd;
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
            foreach (var item in itemsNeededForCrafting)
            {
                item.SetActive(active);
            }
            foreach (var item in itemAmountsNeeded)
            {
                item.SetActive(active);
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

            movePageButtons = new ArrowButtons(position+new Vector2(this.size.X,0),10, new Sprite(Vector2.Zero, new Rectangle(56, 29, 5, 4), "Art/UI/UI", layer: layer).SetSpriteEffects(SpriteEffects.FlipVertically),false,canvas,isVertical:true);
            movePageButtons.SetMinAndMaxValues(0, recipes.Count);
            movePageButtons.SetloopingValue(false);
            backdrop = new Image(new Rect(position, size, ReferenceHolder.Brown, true, layer+.0001f), false, false);

            canvas.AddUIELement(backdrop);
            canvas.AddUIELement(movePageButtons);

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
        private int GetRowYOffset(int index)=> ((iconSize + iconSpacing) * index);
        private void GenerateRows()
        {
            int i = 0;
            foreach (var item in recipes)
            {
                Text[] amountText = new Text[item.input.Count];
                Sprite[] itemsNeededForCrafting = new Sprite[item.input.Count];
                for (int y = 0; y < item.input.Count; y++)
                {
                    itemsNeededForCrafting[y] = new Sprite(Game1.GetItem(item.input[y].ID).sprite);
                }
                for (int x = 0; x < amountText.Length; x++)
                {
                    amountText[x] = new Text(Vector2.Zero, "", Color.White, Game1.Font_Small);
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

            //I just pass the egnerated images into a container, thats all.
        }
        private void OnArrowButtonsPressed(Object o,ArrowButtonsEventArgs e)
        {
            //also move them.
            // if we are at index 0: displacement is 0
            //              index 1: displacement is -16
            //              index 2: displacement is -32

            if(e.value == e.lastValue) { return; }
            for (int i = 0; i < rows.Count; i++)
            {
                rows[i].AddPosition(new Vector2(0,(iconSize+iconSpacing)*(e.value < e.lastValue? -1:1)));
                rows[i].SetActive(rows[i].GetYPos() >= this.size.Y ? false : true);
            }

        }
        public override IActive SetActive(bool active)
        {
            movePageButtons.SetActive(active);
            backdrop.SetActive(active);
            rows.ForEach(row => row.SetActive(active));
            foreach (var item in dividers)
            {
                    item.SetActive(active);
            }
            return base.SetActive(active);
        }
    }
}

using Core.Components;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.Crafting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI
{
    internal class CraftingGuideRow
    {
        private Sprite craftingResult;
        private Sprite[] itemsNeededForCrafting;
        private Text[] itemAmountsNeeded;

        public CraftingGuideRow(Sprite craftingResult, Sprite[] itemsNeededForCrafting, Text[] itemAmountsNeeded)
        {
            this.craftingResult = craftingResult;
            this.itemsNeededForCrafting = itemsNeededForCrafting;
            this.itemAmountsNeeded = itemAmountsNeeded;
        }
    }
    internal class CraftingGuideScreen
    {
        private List<CraftingGuideRow> rows;

        private int currentIndex = 0;
        private ArrowButtons movePageButtons;
        private List<CraftingRecipe> recipes;
        public CraftingGuideScreen(List<CraftingRecipe> recipes)
        {
            this.recipes = recipes;
            rows = new List<CraftingGuideRow>();
        }

        private void GenerateRows()
        {

        }
    }
}

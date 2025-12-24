using Core.InventoryManagement;
using Fishing.Core.Components;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Crafting
{
    public class CraftingRecipe
    {
        public List<InventoryItemHolder> input { get; set; }
        public List<InventoryItemHolder> output { get; set; }
        public int specialRequirements { get; set; }
        public CraftingRecipe(List<InventoryItemHolder>input, List<InventoryItemHolder> output, int specialRequirements)
        {
            this.output = output;
            this.input = input;
            this.specialRequirements = specialRequirements;
        }
        public CraftingRecipe()
        {
            input = new List<InventoryItemHolder>();
            output = new List<InventoryItemHolder>();
        }
        public void Craft(Inventory inventory,int amount=1)
        {
            //if (!CanCraft(inventory, amount)) { return; }
            for (int i = 0; i < amount; i++)
            {
                foreach (var item in output)
                {
                    inventory.AddItem(item.ID, item.amount);
                }
                foreach (var item in input)
                {
                    inventory.AddItem(item.ID, -item.amount);
                }
            }

        }
        public void Craft(Inventory inputInventory,Inventory outputInventory,int amount=1)
        {
            //if (!CanCraft(inventory, amount)) { return; }
            for (int i = 0; i < amount; i++)
            {
                foreach (var item in output)
                {
                    outputInventory.AddItem(item.ID, item.amount);
                }
                foreach (var item in input)
                {
                    inputInventory.AddItem(item.ID, -item.amount);
                }
            }

        }
        /// <summary>
        /// Checks if an item is craftable, if it is, returns true otherwise returns false
        /// </summary>
        /// <param name="inventory"></param>
        /// <param name="canCraft"></param>
        /// <param name="amount"></param>
        public bool CanCraft(Inventory inventory, int amount = 1)
        {
            foreach (var item in input)
            {
                if (inventory.GetItemAmount(item.ID) < item.amount)
                {
                    return false;
                }

            }
            return true;
        }
    }
}

using Core.Components;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.InventoryManagement
{
    public class InventoryEventArgs : EventArgs
    {
        public int ID;
        public int totalItemAmount;
        public bool decreasedItemAmount;
    }
    public struct InventoryItemHolder
    {
        public int ID { get; private set; }
        public int amount { get; private set; }
        public InventoryItemHolder(int ID, int amount)
        {
            this.ID = ID;
            this.amount = amount;
        }
    }
    public class Inventory :INameable
    {
        public string name { get; set ; }
        /// <summary>
        /// <see cref="int"/> is item amount; <see cref="IAddableToInventory"/> is the item ID
        /// </summary>
        public List<InventoryItemHolder> inventory { get; set; }

        public int maxStackSize { get; private set; } 

        public int totalItemAmount { get;private set; }

        public EventHandler<InventoryEventArgs> OnInventoryModifyEvent { get; set; }
        public Inventory(string name = "defaultInventory",int maxStackSIze = 99)
        {
            this.name = name;
            this.maxStackSize = maxStackSIze;
            inventory = new List<InventoryItemHolder> ();
            OnInventoryModifyEvent += OnInventoryModify;

        }
        public void LoadData(List<InventoryItemHolder> inventory)
        {
            for (int i = 0; i < this.inventory.Count; i++)
            {
                AddItem(this.inventory[i].ID, -this.inventory[i].amount);
            }
            this.inventory.Clear();
            foreach (InventoryItemHolder item in inventory)
            {
                AddItem(item.ID,item.amount);
            }
        }
        public void OnInventoryModify(Object sender, InventoryEventArgs e)
        {

            if (e.totalItemAmount <= 0)
            {
                inventory.Remove(inventory.First(p=>p.ID==e.ID));
            }

        }
        /// <summary> 
        /// Retrieves the first occurance of a specific item 
        /// </summary>
        /// <param name="ID"> ID of the desired item></param>
        /// <returns>A positive int if item was found, otherwise returns -1</returns>
        public int GetItemAmount(int ID)
        {
            return inventory.Any(p=>p.ID == ID)?inventory.Find(p=>p.ID ==ID).amount:-1;

        }

        public void MoveAllItemsToNewInventory(Inventory inventoryToMoveTo)
        {
            foreach (var item in inventory.ToArray())
            {
                inventoryToMoveTo.AddItem(item.ID, item.amount);
                AddItem(item.ID, -item.amount);
            }
            
        }
        public InventoryItemHolder GetItem(int ID)
        {
            return inventory.FirstOrDefault(p=>p.ID==ID);
        }
        public void AddItem( int itemIDtoAdd,int amount=1)
        {
            if(inventory.Any(p=>p.ID==itemIDtoAdd&&amount<0&&p.amount==0))
            {
                return;
            }
            totalItemAmount += amount;
            if(inventory.All(p=>p.ID != itemIDtoAdd))
            {
                inventory.Add(new InventoryItemHolder(itemIDtoAdd,amount));
                OnInventoryModifyEvent?.Invoke(this, new InventoryEventArgs { ID = itemIDtoAdd, totalItemAmount =amount ,decreasedItemAmount=false});
                return;
            }
            for (int i =0; i < inventory.Count;i++)
            {
                if (inventory[i].ID == itemIDtoAdd)
                {
                    inventory[i] = new InventoryItemHolder( inventory[i].ID, inventory[i].amount + amount);
                    OnInventoryModifyEvent?.Invoke(this, new InventoryEventArgs { ID = inventory[i].ID, totalItemAmount = inventory[i].amount ,decreasedItemAmount = amount<0?true:false });
                    return;
                }
            }


        }
        public static int GenerateLoot(params IAddableToInventory[] items)
        {
            float sumOfPropabilities = items.Sum(p => p.rarity)/**100*/;

            float randomValue = ReferenceHolder.random.Next(0, (int)(sumOfPropabilities));
            //randomValue /= 100;

            int IDToReturn = -1;
            items = items.OrderBy(p => p.rarity).ToArray();
            float currentRarity = 0;
            for (int i = 0; i < items.Length; i++)
            {
                currentRarity += items[i].rarity;
                if (currentRarity >= randomValue) { IDToReturn = items[i].ID; break; }
            }
            return IDToReturn;

        }
    }
}

using Core;
using Core.InventoryManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Restaurant
{
    public struct MenuItem
    {
        public int ID { get; set; }
        public int price { get; set; }

        public override string ToString() => $"{Game1.GetItem(ID).name}: {price}";
        public MenuItem()
        {
            ID = -1;
            price = -1;
        }
        public MenuItem(int ID, int price)
        {
            this.ID = ID ;
            this.price = price ;
        }
        public MenuItem(int ID=-1)
        {
            this.ID = ID;
            this.price = this.ID >=0?((ISellable)Game1.GetItem(this.ID)).price:0;
        }
        public MenuItem(MenuItem menuItem)
        {
            this.ID = menuItem.ID;
            this.price = menuItem.price;
        }

    }
    public class RestaurantMenu
    {
        public List<MenuItem> menuItems { get; private set; }

        private int maxSellableItems { get; set; }

        public RestaurantMenu(int maxSellableItems)
        {
            menuItems = new List<MenuItem>();
            this.maxSellableItems = maxSellableItems;
        }

        public RestaurantMenu AddMenuItem(int ID,int price = -1)
        {
            if(menuItems.Any(item => item.ID == ID)) { return this; }
            else
            {
                menuItems.Add(new MenuItem { ID = ID, price = price<0?((ISellable)Game1.GetItem(ID)).price:price });
                return this;
            }
        }
        public RestaurantMenu RemoveMenuItem(int ID)
        {
            foreach (var item in menuItems.ToArray())
            {
                if(item.ID == ID) { menuItems.Remove(item); }
            }
            return this;
        }
        public void ModifyItemPrice(int ID,int newPrice)
        {
            int index = menuItems.IndexOf(menuItems.Where(p => p.ID == ID).FirstOrDefault());
            menuItems[index] = new MenuItem (ID,newPrice);
        }


        public void PrintMenuToConsole()
        {
            string textToReturn=default;
            menuItems.ForEach(p => textToReturn += p.ToString()+"\n");

            System.Diagnostics.Debug.WriteLine(textToReturn);
        }
        public bool HasMenuItem(int ID)=>menuItems.Any(p=>p.ID == ID);
        public MenuItem GetMenuItem(int ID) 
        { 
            try
            {
                return menuItems.Where(p => p.ID == ID).First();
            }catch(Exception e)
            {
                return new MenuItem(-1, -1);
            }
        }
        public bool IsEmpty() => menuItems.Count() == 0;
        public MenuItem GetRandomMenuItem(int maxPrice = -1)
        {
            if (menuItems.Count == 0 || (maxPrice!=-1 &&menuItems.All(p => p.price > maxPrice))) { return new MenuItem {ID=-1,price=-1 }; }
            else
            {
                MenuItem[] objects = menuItems.Where(p=>p.price <=( maxPrice==-1?999999999999999:maxPrice)).ToArray();
                return objects[ReferenceHolder.random.Next(0,objects.Length)];
            }
        }
    }
}

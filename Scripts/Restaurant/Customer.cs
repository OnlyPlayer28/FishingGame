using Core;
using Core.Components;
using Core.Debug;
using Core.InventoryManagement;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.Restaurant.Customers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Restaurant
{
    public class CustomerReportEventArgs : EventArgs
    {
        public float satisfaction;
        public int foodOrderedID;
    }
    internal class Customer : IComponent
    {
        private float waitTime { get; set; }
        private MenuItem foodWanted { get; set; }
        private Rect customerSprite;

        private CustomerPersonality personality;

        public EventHandler OnCustomerLeaveEvent { get; set; }
        private bool hasReceivedFood { get; set; } = false;
        public Customer(Vector2 customerSpawnPosition,CustomerPersonality personality,RestaurantMenu menuToChooseFrom,ItemSelectionBar displayCounterToChooseFrom)
        {

            customerSprite = new Rect(customerSpawnPosition, new Vector2(28, 29), Color.Red, true, Layer.Entity);
            this.personality = personality;

            Order(menuToChooseFrom,displayCounterToChooseFrom);
            waitTime = this.personality.maxWaitTimeBeforeLeave;

    

        }
        private void Order(RestaurantMenu menuToChooseFrom, ItemSelectionBar displayCounterToChooseFrom)
        {
            if (personality.foodPreferences.Length>0&&!displayCounterToChooseFrom.IsEmpty())
            {
                foreach (var item in personality.foodPreferences)
                {
                    if (displayCounterToChooseFrom.HasItem(item)&&menuToChooseFrom.GetMenuItem(item).price>=(Game1.GetItem(item) as ISellable).price)
                    {
                        foodWanted = new MenuItem(item);
                        return;
                    }
                }
            }
            if (personality.foodPreferences.Length > 0)
            {
                foreach (var item in personality.foodPreferences)
                {
                    if (menuToChooseFrom.HasMenuItem(item))
                    {
                        foodWanted = menuToChooseFrom.GetMenuItem(item);
                        return;
                    }
                }
            }
            foodWanted =new MenuItem(menuToChooseFrom.GetRandomMenuItem());
            System.Diagnostics.Debug.WriteLine("->Ordered food: " + Game1.GetItem(menuToChooseFrom.GetRandomMenuItem().ID).name + " price: " + foodWanted.price);
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            customerSprite.Draw(spriteBatch);
        }

        public void LoadContent(ContentManager contentManager)
        {
        }
        public void ReceiveOrderedFood()
        {
            hasReceivedFood = true;
            Pay();
            OnCustomerLeaveEvent?.Invoke(this, new CustomerReportEventArgs() { satisfaction = 1/*CALCULATE SATISFACTION PROPERLY*/,foodOrderedID = foodWanted.ID});
        }
        private void Pay()
        {


        }
        public void Update(GameTime gameTime)
        {
            waitTime -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if(waitTime < 0&&!hasReceivedFood)
            {
                OnCustomerLeaveEvent?.Invoke(this,new CustomerReportEventArgs() { satisfaction = 0,foodOrderedID = foodWanted.ID});
            }
        }
    }
}

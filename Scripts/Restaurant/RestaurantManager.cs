using Core;
using Core.UI.Elements;
using Fishing.Scripts.Restaurant.Customers;
using Fishing.Scripts.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Restaurant
{
    public enum RestaurantState
    {
        NoCustomer,
        CustomerWaiting
    }
    public class RestaurantManager
    {

        #region General_Settings
        public string restaurantName { get; private set; }
        public int openingHour { get; set; }
        public int openingMinute { get; set; }
        public int closingHour { get; set; }
        public int closingMinute { get; set; }
        public int peakHour { get; private set; } = 7;
        public float peakHourMultiplier { get; private set; } = .2f;
        private int maxItemsPerMenu { get; set; } = 6;
        #endregion General_Settings
        #region Customer_Settings
        private int maxCostumersPerHour { get; set; } = 5;
        private int currentCustomerCountPerHour { get; set; }
        private int totalCustumersPerDay { get; set; }
        private float minTimeBetweenCustumers { get; set; } = 9;
        private Vector2 customerSpawnPosition = new Vector2(50, 45);
        #endregion Customer_Settings
        #region Restaurant_Stats
        public Dictionary<int, int> itemsSoldThisWeek { get; private set; }
        public int numberOfCustomersThisWeek { get; private set; }
        public float averageSatisfactionThisWeek { get; private set; } = 0f;
        #endregion Restaurant_Stats
        
        public bool isPeakHour { get; private set; } = false;
        private float customerTimer { get; set; }
        public bool isOpen { get; private set; } = true;
        private int moneyInTippingJar;
        private Customer currentCustomer { get; set; }
        public RestaurantMenu currentRestaurantMenu { get;private set; }
        public RestaurantState restaurantState { get; set; }
        private CustomerPersonality[] customerPersonalities;
        public EventHandler OnRestaurantOpenEvent { get; private set; }
        public EventHandler OnRestarantCloseEvent { get; private set; }
        public EventHandler OnCustomerSpawnEvent { get; private set; }
        public EventHandler OnTipGivenEvent { get;  set; }
        public EventHandler OnRestaurantStatChangeEvent { get;set; }

        public RestaurantManager(string name)
        {
            itemsSoldThisWeek = new Dictionary<int, int>();
            currentRestaurantMenu = new RestaurantMenu(maxItemsPerMenu);
            customerTimer = minTimeBetweenCustumers;
            restaurantName = name;
            DayNightSystem.OnHourPassEvent += OnHourPass;
            OnCustomerSpawnEvent+= OnCustomerSpawn;

            customerPersonalities = FileWriter.ReadJson<CustomerPersonality[]>(Game1.contentManager.RootDirectory + "/Data/Settings/personalities.json");
            itemsSoldThisWeek.Add(-1, 1);
        }
        public RestaurantManager SetRestaurantName (string name)
        {
            this.restaurantName = name;
            OnRestaurantStatChangeEvent?.Invoke(this, EventArgs.Empty);
            return this;
        }
        public RestaurantManager SetOpeningHours(int hour,int minute)
        {
            openingHour = hour;
            openingMinute = minute;
            OnRestaurantStatChangeEvent?.Invoke(this, EventArgs.Empty);
            return this;
        }
        public RestaurantManager SetClosingHours(int hour, int minute)
        {
            closingHour = hour;
            closingMinute = minute;
            OnRestaurantStatChangeEvent?.Invoke(this, EventArgs.Empty);
            return this;
        }
        public void GiveTip(int amount)
        {
            moneyInTippingJar += amount;
            OnTipGivenEvent?.Invoke(this, EventArgs.Empty);
        }
        public void EmptyTippingJar()
        {
            Game1.player.GiveMoney(moneyInTippingJar);
            moneyInTippingJar = 0;
        }
        public string GetBestSellingStatsAsString()
        {
            string stats = "best selling:";
            for (int i = 0; i < Math.Clamp(itemsSoldThisWeek.Count,0,3); i++)
            {
                stats += $"\n {i + 1}. {Game1.GetItem(itemsSoldThisWeek.Keys.ToArray()[i]).name}";
            }
            return stats;
        }
        private void OnCustomerSpawn(Object o,EventArgs e)
        {
            GenerateNextCustomerWaitTime();
            if (currentRestaurantMenu.IsEmpty()) { return; }
            ItemSelectionBar displayCounter = ((RestaurantScene)Game1.stateManager.currentScene).displayCounterScreen.inventoryBar;

            if(currentCustomerCountPerHour>=(isPeakHour?maxCostumersPerHour*(1+peakHourMultiplier):maxCostumersPerHour)) { return; }
            currentCustomerCountPerHour++;
            restaurantState = RestaurantState.CustomerWaiting;
            currentCustomer = new Customer(customerSpawnPosition, customerPersonalities[0],currentRestaurantMenu,displayCounter,((RestaurantScene)Game1.stateManager.GetGameState("restaurantScene")).uiCanvas);
            currentCustomer.OnCustomerLeaveEvent += OnCustomerLeave;
        }
        private void OnCustomerLeave(Object o,CustomerReportEventArgs e)
        {

            if (itemsSoldThisWeek.ContainsKey(-1)) itemsSoldThisWeek.Remove(-1);
            if (itemsSoldThisWeek.ContainsKey(e.foodOrderedID)) { itemsSoldThisWeek[e.foodOrderedID]++; } else { itemsSoldThisWeek.Add(e.foodOrderedID, 1);}
            averageSatisfactionThisWeek =numberOfCustomersThisWeek==0?e.satisfaction: (averageSatisfactionThisWeek+e.satisfaction)/2;
            itemsSoldThisWeek.OrderBy(p => p.Value);
            restaurantState = RestaurantState.NoCustomer;
            currentCustomer = null;
            numberOfCustomersThisWeek++;
            OnRestaurantStatChangeEvent?.Invoke(this, e);
        }
        private void GenerateNextCustomerWaitTime()
        {
            customerTimer = (isPeakHour?(1 - peakHourMultiplier):1) * (minTimeBetweenCustumers+( (float)currentCustomerCountPerHour/2)+ReferenceHolder.random.Next(1,4));
        }
        public void OnHourPass(Object o,DateEventArgs e)
        {
            totalCustumersPerDay += currentCustomerCountPerHour;
            currentCustomerCountPerHour = 0;
            if (e.date.hours == peakHour) { isPeakHour = true; } else { isPeakHour= false; }

            if((openingHour < closingHour&&(e.date.hours>= openingHour && e.date.hours<closingHour))||(openingHour>closingHour&&(e.date.hours>=openingHour||e.date.hours<closingHour))) { isOpen = true; }
            else {  isOpen = false; }

        }
        public void Update(GameTime gameTime)
        {
            if (Game1.stateManager.currentScene.GetType()== typeof(RestaurantScene)&&isOpen) 
            {
                if (restaurantState == RestaurantState.NoCustomer)
                {
                    customerTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if (customerTimer <= 0)
                    {
                        customerTimer = 100;
                        
                        OnCustomerSpawnEvent?.Invoke(this, EventArgs.Empty);
                    }
                }else
                {
                    currentCustomer?.Update(gameTime);
                }

            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (restaurantState == RestaurantState.CustomerWaiting&& Game1.stateManager.GetActiveGameState().GetType() == typeof(RestaurantScene) && isOpen)
            {
                currentCustomer?.Draw(spriteBatch);
            }
        }

    }
}

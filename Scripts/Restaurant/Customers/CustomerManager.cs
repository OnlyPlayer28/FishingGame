using Core;
using Core.Components;
using Core.UI;
using Fishing.Scripts.SaveSystem;
using Fishing.Scripts.Scenes;
using Fishing.Scripts.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Restaurant.Customers
{
    public class CustomerManager:IComponent
    {
        private Customer currentCustomer = null;

        public float minTimeBetweenCustumers { get; set; } = 6;
        private Vector2 customerSpawnPosition = new Vector2(50, 58);
        private bool canSpawnNewCustomers = false;
        private CustomerPersonality[] customerPersonalities;

        private float customerSpawnTimer;

        private DisplayCounterScreen displayCounter;
        public float maxPriceTolerance { get; private set; } = 2f;
        public CustomerManager()
        {
            customerSpawnTimer = minTimeBetweenCustumers;
            customerPersonalities = FileWriter.ReadJson<CustomerPersonality[]>(Game1.contentManager.RootDirectory + "/Data/Settings/personalities.json");
            customerPersonalities = customerPersonalities.OrderBy(p=>p.chanceToSpawn).ToArray();

            SaveManager.OnSaveFileLoadedEvent += OnSaveLoaded;
        }
        public void OnRestaurantOpen(Object o,EventArgs e)
        {
            if(currentCustomer == null) { canSpawnNewCustomers = true; }
        }
        public void OnRestaurantClose(Object o,EventArgs e)
        {
            canSpawnNewCustomers = false;
        }
        private CustomerPersonality GenerateCustomerPersonality()
        {
            float[] spawnChances = new float[customerPersonalities.Length];
            for (int i = 0; i < spawnChances.Length; i++)
            {
                spawnChances[i] = customerPersonalities[i].chanceToSpawn;
            }

            return customerPersonalities[Helper.GenerateRandomNumBasedOnRarity(spawnChances)];
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            if(Game1.stateManager.currentScene.GetType() != typeof(RestaurantScene)) { return; }
            currentCustomer?.Draw(spriteBatch);
        }

        public void LoadContent(ContentManager contentManager)
        {
        }
        private void SpawnNewCustomer()
        {
            GenerateNextCustomerWaitTime();
            if (Game1.player.restaurantManager.currentRestaurantMenu.IsEmpty()) { return; }

            if (Game1.player.restaurantManager.currentCustomerCountPerHour >= (Game1.player.restaurantManager.isPeakHour ? Game1.player.restaurantManager.maxCostumersPerHour * (1 + Game1.player.restaurantManager.peakHourMultiplier) : Game1.player.restaurantManager.maxCostumersPerHour)) { return; }
            Game1.player.restaurantManager.currentCustomerCountPerHour++;

            canSpawnNewCustomers = false;
            displayCounter = ((RestaurantScene)Game1.stateManager.currentScene).displayCounterScreen;

            currentCustomer = new Customer(customerSpawnPosition, GenerateCustomerPersonality(), Game1.player.restaurantManager.currentRestaurantMenu, displayCounter, ((RestaurantScene)Game1.stateManager.GetGameState("restaurantScene")).uiCanvas);
            currentCustomer.OnCustomerLeaveEvent += OnCustomerLeave;
        }
        private void GenerateNextCustomerWaitTime()
        {
            customerSpawnTimer = (Game1.player.restaurantManager.isPeakHour ? (1 - Game1.player.restaurantManager.peakHourMultiplier) : 1) * (minTimeBetweenCustumers + ((float)Game1.player.restaurantManager.currentCustomerCountPerHour / 2) + ReferenceHolder.random.Next(1, 4));
        }
        private void OnCustomerLeave(Object o,CustomerReportEventArgs e)
        {
            Game1.player.totalMealsServed += e.satisfaction == 0 ? 0 : 1;

            currentCustomer = null;
            canSpawnNewCustomers = Game1.player.restaurantManager.isOpen? true: false;

            if (Game1.player.restaurantManager.itemsSoldToday.ContainsKey(-1)) Game1.player.restaurantManager.itemsSoldToday.Remove(-1);
            if (Game1.player.restaurantManager.itemsSoldToday.ContainsKey(e.foodOrderedID)) { Game1.player.restaurantManager.itemsSoldToday[e.foodOrderedID]++; } else { Game1.player.restaurantManager.itemsSoldToday.Add(e.foodOrderedID, 1); }
            Game1.player.restaurantManager.averageSatisfactionToday = Game1.player.restaurantManager.numberOfCustomersToday == 0 ? e.satisfaction : (Game1.player.restaurantManager.averageSatisfactionToday + e.satisfaction) / 2;
            Game1.player.restaurantManager.itemsSoldToday.OrderBy(p => p.Value);

            Game1.player.restaurantManager.numberOfCustomersToday++;
            if (e.satisfaction != 0) { Game1.player.restaurantManager.profitsToday += Game1.player.restaurantManager.currentRestaurantMenu.GetMenuItem(e.foodOrderedID).price; }
            Game1.player.restaurantManager.OnRestaurantStatChangeEvent?.Invoke(this, e);
        }
        public void Update(GameTime gameTime)
        {
            if (Game1.stateManager.currentScene.GetType() == typeof(RestaurantScene)&&canSpawnNewCustomers)
            {
                customerSpawnTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if(customerSpawnTimer <= 0)
                {
                    SpawnNewCustomer();
                }
            }
            currentCustomer?.Update(gameTime);
        }

        private void OnSaveLoaded(Object o,SaveFileEventArgs e)
        {
            if (currentCustomer != null)
            {
                currentCustomer.RemoveCustomerUI();
            }
                currentCustomer = null;
            canSpawnNewCustomers = Game1.player.restaurantManager.isOpen ? true : false;
        }
    }
}

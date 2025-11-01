using Core;
using Core.Audio;
using Core.SceneManagement;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.NotificationSystem;
using Fishing.Scripts.Restaurant.Customers;
using Fishing.Scripts.Scenes;
using Fishing.Scripts.UI;
using Fishing.Scripts.UI.PauseScreenMenus;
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
        CustomerWaiting,
        PermanentlyClosed,
    }
    public class RestaurantManager
    {

        #region General_Settings
        public string restaurantName { get; private set; }
        public int openingHour { get; set; }
        public int closingHour { get; set; }
        public int peakHour { get; private set; } = 7;
        public float peakHourMultiplier { get; private set; } = .2f;
        private int maxItemsPerMenu { get; set; } = 6;
        public int? openingHourTemporary { get; private set; }
        public int? closingHourTemporary { get; private set; }
        #endregion General_Settings
        #region Customer_Settings
        private int maxCostumersPerHour { get; set; } = 5;
        private int currentCustomerCountPerHour { get; set; }
        private int totalCustumersPerDay;
        private float minTimeBetweenCustumers { get; set; } = 6;
        private Vector2 customerSpawnPosition = new Vector2(50, 58);
        #endregion Customer_Settings
        #region Restaurant_Stats
        public Dictionary<int, int> itemsSoldToday { get; private set; }
        public int numberOfCustomersToday { get; private set; } = 0;
        public float averageSatisfactionToday { get; private set; } = 0f;
        public int profitsToday { get; private set; }
        public int tipsToday { get; private set; }
        public int moneyBalanceBelowZeroInRow { get; private set; } = 0;
        public bool isFirstTimeMoneyBalanceBelowWarningThreshold { get; private set; } = true;
        #endregion Restaurant_Stats
        #region GameSettings
        public int taxPerCustomer { get; private set; } = 2;
        public int rent { get; private set; } = 41;
        public int bankrupcyMoneyThreshold { get; private set; } = -1000;
        public int daysUntilBankrupcyIfBelowMoneyThreshold { get; private set; } = 5;
        public int warningMoneyThreshold { get; private set; } = -250;
        public int bailoutMoney { get; private set; } = 300;

        #endregion GameSettings

        public bool isPeakHour { get; private set; } = false;
        public bool wasLastDayBelowWarningThreshold { get;private set; } = false;
        public int daysInARowBelowThreshold { get; private set; } = 0;
        private float customerTimer;
        public bool isOpen { get; private set; } = false;
        private bool isInResScene = false;
        private int moneyInTippingJar;
        private Customer currentCustomer;
        public RestaurantMenu currentRestaurantMenu { get;private set; }
        public RestaurantState restaurantState { get; set; }
        private CustomerPersonality[] customerPersonalities;

        #region Events
        public EventHandler OnRestaurantOpenEvent { get;  set; }
        public EventHandler OnRestarantCloseEvent { get;  set; }
        public EventHandler OnCustomerSpawnEvent { get; private set; }
        public EventHandler OnTipGivenEvent { get;  set; }
        public EventHandler OnRestaurantStatChangeEvent { get;set; }
        public EventHandler OnShiftEndEvent { get; set; }
        #endregion Events
        public RestaurantManager(string name)
        {
            itemsSoldToday = new Dictionary<int, int>();
            currentRestaurantMenu = new RestaurantMenu(maxItemsPerMenu);
            customerTimer = minTimeBetweenCustumers;
            restaurantName = name;
            DayNightSystem.OnHourPassEvent += OnHourPass;
            DayNightSystem.OnNewDayEvent += OnDayPass;
            OnShiftEndEvent += OnShiftEnd;
            OnCustomerSpawnEvent+= OnCustomerSpawn;

            customerPersonalities = FileWriter.ReadJson<CustomerPersonality[]>(Game1.contentManager.RootDirectory + "/Data/Settings/personalities.json");
            itemsSoldToday.Add(-1, 1);
            Game1.stateManager.OnSceneChangedEvent += OnGameSceneChanged;
            restaurantState = RestaurantState.PermanentlyClosed;
        }
        public void OnRestaurantOpenToggle(Object o,EventArgs e)
        {
            if((o as Toggle).GetValue())
            {
                restaurantState = RestaurantState.NoCustomer;
            }
            else
            {
                restaurantState = RestaurantState.PermanentlyClosed;

            }
        }
        private void OnGameSceneChanged(Object o,SceneEventArgs e) => isInResScene = e.currentScene is RestaurantScene ? true : false;
        public RestaurantManager SetRestaurantName (string name)
        {
            this.restaurantName = name;
            OnRestaurantStatChangeEvent?.Invoke(this, EventArgs.Empty);
            return this;
        }
        public RestaurantManager SetOpeningHours(int hour)
        {
            if (isOpen) { openingHourTemporary = hour; } else { openingHour = hour; }
            OnRestaurantStatChangeEvent?.Invoke(this, EventArgs.Empty);
            return this;
        }
        public RestaurantManager SetClosingHours(int hour)
        {
            if (isOpen) { closingHourTemporary = hour; } else { closingHour = hour; }
            OnRestaurantStatChangeEvent?.Invoke(this, EventArgs.Empty);
            return this;
        }
        public void GiveTip(int amount)
        {
            moneyInTippingJar += amount;
            tipsToday += amount;
            OnTipGivenEvent?.Invoke(this, EventArgs.Empty);
        }
        public void EmptyTippingJar()
        {
            if(moneyInTippingJar == 0) { return; }
            Game1.player.GiveMoney(moneyInTippingJar);
            profitsToday += moneyInTippingJar;
            moneyInTippingJar = 0;
            AudioManager.PlayCue("tip");
        }
        public string GetBestSellingStatsAsString()
        {
            string stats = Game1.GetLocalizedText("Restaurant_option_2");
            if(itemsSoldToday.Count == 0) { return stats; }
            for (int i = 0; i < Math.Clamp(itemsSoldToday.Count,0,3); i++)
            {
                stats += $"\n {i + 1}. {Game1.GetItem(itemsSoldToday.Keys.ToArray()[i]).name}";
            }
            return stats;
        }
        private void OnCustomerSpawn(Object o,EventArgs e)
        {
            GenerateNextCustomerWaitTime();
            if (currentRestaurantMenu.IsEmpty()) { return; }
            DisplayCounterScreen displayCounter = ((RestaurantScene)Game1.stateManager.currentScene).displayCounterScreen;

            if(currentCustomerCountPerHour>=(isPeakHour?maxCostumersPerHour*(1+peakHourMultiplier):maxCostumersPerHour)) { return; }
            currentCustomerCountPerHour++;
            restaurantState = RestaurantState.CustomerWaiting;
            currentCustomer = new Customer(customerSpawnPosition, customerPersonalities[0],currentRestaurantMenu,displayCounter,((RestaurantScene)Game1.stateManager.GetGameState("restaurantScene")).uiCanvas);
            currentCustomer.OnCustomerLeaveEvent += OnCustomerLeave;
        }
        private void OnCustomerLeave(Object o,CustomerReportEventArgs e)
        {

            if (itemsSoldToday.ContainsKey(-1)) itemsSoldToday.Remove(-1);
            if (itemsSoldToday.ContainsKey(e.foodOrderedID)) { itemsSoldToday[e.foodOrderedID]++; } else { itemsSoldToday.Add(e.foodOrderedID, 1);}
            averageSatisfactionToday =numberOfCustomersToday==0?e.satisfaction: (averageSatisfactionToday+e.satisfaction)/2;
            itemsSoldToday.OrderBy(p => p.Value);
            restaurantState = RestaurantState.NoCustomer;
            currentCustomer = null;
            numberOfCustomersToday++;
            if(e.satisfaction != 0) { profitsToday += currentRestaurantMenu.GetMenuItem(e.foodOrderedID).price; }
            OnRestaurantStatChangeEvent?.Invoke(this, e);
        }
        private void GenerateNextCustomerWaitTime()
        {
            customerTimer = (isPeakHour?(1 - peakHourMultiplier):1) * (minTimeBetweenCustumers+( (float)currentCustomerCountPerHour/2)+ReferenceHolder.random.Next(1,4));
        }
        private void OnShiftEnd(Object o,EventArgs e)
        {
            OnRestarantCloseEvent?.Invoke(this, EventArgs.Empty);

            openingHour = openingHourTemporary is null ? openingHour : (int)openingHourTemporary;
            closingHour = closingHourTemporary is null ? closingHour : (int)closingHourTemporary;

            openingHourTemporary = null;
            closingHourTemporary = null;
            
        }
        private void OnDayPass(Object o,DateEventArgs e)
        {
            int taxes = -(taxPerCustomer * numberOfCustomersToday);
            Game1.player.GiveMoney(-taxes);
            Game1.player.GiveMoney(-rent);

            int profitHolder = profitsToday;
            NotificationManager.AddNotification(new Notification(Game1.GetLocalizedText("NotificationTitle_ShiftEnded", (DayNightSystem.allDaysSum).ToString()), () => { Game1.stateManager.SetActiveAndPause(true, "shiftEndScene");(Game1.stateManager.currentScene as ShiftEndScene).SetSummaryText(e.date.day-1,profitHolder, taxes, rent,tipsToday); }));
            CheckForBankrupcy();

            averageSatisfactionToday = 0;
            itemsSoldToday.Clear();
            numberOfCustomersToday = 0;
            tipsToday = 0;
            profitsToday = 0;
        }
        private void CheckForBankrupcy()
        {
            if(Game1.player.money >= warningMoneyThreshold) { wasLastDayBelowWarningThreshold = false;return; }
            if (wasLastDayBelowWarningThreshold&& Game1.player.money <= warningMoneyThreshold) { daysInARowBelowThreshold++; wasLastDayBelowWarningThreshold = true; }

            if(Game1.player.money <= bankrupcyMoneyThreshold||daysInARowBelowThreshold >=daysUntilBankrupcyIfBelowMoneyThreshold)
            {
                //End game :(
                return;
            }
            if(isFirstTimeMoneyBalanceBelowWarningThreshold &&Game1.player.money <= warningMoneyThreshold)
            {
                //warning notification with money
                int bailoutAmount = -(Game1.player.money) + bailoutMoney;
                NotificationManager.AddNotification(new Notification(Game1.GetLocalizedText("NotificationTitleBailout"), () => { Game1.letterTemplate.OpenLetter(Game1.defaultCanvas, Game1.GetLocalizedText("BailoutTitle"), Game1.GetLocalizedText("BailoutText",bailoutAmount.ToString())); }));
                Game1.player.GiveMoney(bailoutAmount);

                isFirstTimeMoneyBalanceBelowWarningThreshold = false;
                wasLastDayBelowWarningThreshold = true;
                return;
            }
            else
            {
                //warning notification 
                NotificationManager.AddNotification(new Notification("NotificationTitleBankrupcyWarning", () => { Game1.letterTemplate.OpenLetter(Game1.defaultCanvas, "hi", "this isnt going well now, is it?\ndays in bankrupcy: "+daysInARowBelowThreshold); }));
                wasLastDayBelowWarningThreshold = true;
            }
        }
        public void OnHourPass(Object o,DateEventArgs e)
        {
            bool wasOpen = isOpen;
            totalCustumersPerDay += currentCustomerCountPerHour;
            currentCustomerCountPerHour = 0;
            if (e.date.hours == peakHour) { isPeakHour = true; } else { isPeakHour= false; }

            if(restaurantState != RestaurantState.PermanentlyClosed&&((openingHour < closingHour&&(e.date.hours>= openingHour && e.date.hours<closingHour))||(openingHour>closingHour&&(e.date.hours>=openingHour||e.date.hours<closingHour)))) { isOpen = true; }
            else {  isOpen = false; }

            if(e.date.hours == closingHour) { OnShiftEndEvent?.Invoke(this, EventArgs.Empty); OnRestarantCloseEvent?.Invoke(this, EventArgs.Empty); }
            if (!wasOpen && isOpen) { OnRestaurantOpenEvent?.Invoke(this, EventArgs.Empty); }
        }
        public void Update(GameTime gameTime)
        {
            if (restaurantState!=RestaurantState.PermanentlyClosed&&isOpen) 
            {
                if (isInResScene&&restaurantState == RestaurantState.NoCustomer)
                {
                    customerTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if (customerTimer <= 0)
                    {
                        customerTimer = 100;
                        
                        OnCustomerSpawnEvent?.Invoke(this, EventArgs.Empty);
                    }
                }

                currentCustomer?.Update(gameTime);
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            currentCustomer?.Draw(spriteBatch);
        }

    }
}

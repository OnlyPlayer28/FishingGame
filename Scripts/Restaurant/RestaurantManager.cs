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


namespace Fishing.Scripts.Restaurant
{
    public enum RestaurantState
    {
        NoCustomer,
        CustomerWaiting,
        PermanentlyClosed,
    }
    public struct RestaurantConfig
    {
        //TODO: this could be used to load default settings like timeBetweenCustomers etc.
        //I have no idea why that would be useful, but maybe it could be??
    }
    public class RestaurantManager
    {

        #region General_Settings
        public string restaurantName { get; private set; }
        public int openingHour { get; set; }
        public int closingHour { get; set; }
        public int peakHour { get; private set; } = 7;
        public float peakHourMultiplier { get; private set; } = .2f;
        private const int maxItemsPerMenu = 6;
        public int? openingHourTemporary { get;  set; }
        public int? closingHourTemporary { get;  set; }
        #endregion General_Settings
        #region Customer_Settings
        public int maxCostumersPerHour { get; set; } = 5;
        public int currentCustomerCountPerHour { get;  set; }
        public int totalCustumersPerDay { get; set; }
        #endregion Customer_Settings
        #region Restaurant_Stats
        public Dictionary<int, int> itemsSoldToday { get;  set; }
        public int numberOfCustomersToday { get;  set; } = 0;
        public float averageSatisfactionToday { get;  set; } = 0f;
        public int profitsToday { get;  set; }
        public int tipsToday { get;  set; }
        public int moneyBalanceBelowZeroInRow { get;  set; } = 0;
        public bool isFirstTimeMoneyBalanceBelowWarningThreshold { get;  set; } = true;
        #endregion Restaurant_Stats
        #region GameSettings
        public int taxPerCustomer { get;  set; } = 2;
        public int rent { get;  set; } = 41;
        public int bankrupcyMoneyThreshold { get; private set; } = -1000;
        public int daysUntilBankrupcyIfBelowMoneyThreshold { get; private set; } = 5;
        public int warningMoneyThreshold { get; private set; } = -250;
        public int bailoutMoney { get; private set; } = 300;

        #endregion GameSettings
        public bool isPeakHour { get;  set; } = false;
        public bool wasLastDayBelowWarningThreshold { get; set; } = false;
        public int daysInARowBelowThreshold { get;  set; } = 0;
        public bool isOpen { get; set; } = false;
        private bool isInResScene = false;
        private int moneyInTippingJar;
        public RestaurantMenu currentRestaurantMenu { get; set; }
        public RestaurantState restaurantState { get; set; }

        public CustomerManager customerManager { get;set; }
        public List<float> averageSatisfactionLast7Days { get;  set; } = new List<float>();
        private float lowSatisfactionThreshold = .2f;

        public static bool lowSatisfactionEndGame;
        public static bool lowCashBalanceEndGame;

        #region Events
        public EventHandler OnRestaurantOpenEvent { get;  set; }
        public EventHandler OnRestarantCloseEvent { get;  set; }
        public EventHandler OnTipGivenEvent { get;  set; }
        public EventHandler OnRestaurantStatChangeEvent { get;set; }
        public EventHandler OnShiftEndEvent { get; set; }
        #endregion Events

        public RestaurantManager(string name)
        {
            itemsSoldToday = new Dictionary<int, int>();
            currentRestaurantMenu = new RestaurantMenu(maxItemsPerMenu);
            restaurantName = name;
            customerManager = new CustomerManager();
            OnRestarantCloseEvent += customerManager.OnRestaurantClose;
            OnRestaurantOpenEvent += customerManager.OnRestaurantOpen;
            DayNightSystem.OnHourPassEvent += OnHourPass;
            DayNightSystem.OnNewDayEvent += OnDayPass;
            OnShiftEndEvent += OnShiftEnd;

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
        public int GetMoneyAmountInTippingJar() => moneyInTippingJar;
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
            CheckForLowSatisfaction();

            averageSatisfactionToday = 0;
            itemsSoldToday.Clear();
            numberOfCustomersToday = 0;
            tipsToday = 0;
            profitsToday = 0;
        }
        private void CheckForLowSatisfaction()
        {
            //TODO: add notifications if satisfaction is getting low.
            if(numberOfCustomersToday != 0) { averageSatisfactionLast7Days.Add(averageSatisfactionToday); }

            if(averageSatisfactionLast7Days.Count > 7) { averageSatisfactionLast7Days.Remove(averageSatisfactionLast7Days.First()); }
            else { return;  }

            float avgSatisfaction = averageSatisfactionLast7Days.Sum() / 7;
            if(avgSatisfaction <= lowSatisfactionThreshold)
            {
                // End game :(
                System.Diagnostics.Debug.WriteLine("game ended due to low satisfaction");
                lowSatisfactionEndGame = true;
                Game1.stateManager.SetActive(true, "gameOverScene");
            }
        }
        private void CheckForBankrupcy()
        {
            if(Game1.player.money >= warningMoneyThreshold) { wasLastDayBelowWarningThreshold = false;daysInARowBelowThreshold = 0 ; return; }
            if (wasLastDayBelowWarningThreshold&& Game1.player.money <= warningMoneyThreshold) { daysInARowBelowThreshold++; wasLastDayBelowWarningThreshold = true; }

            if(Game1.player.money <= bankrupcyMoneyThreshold||daysInARowBelowThreshold >=daysUntilBankrupcyIfBelowMoneyThreshold)
            {
                //End game :(
                lowCashBalanceEndGame = true;
                System.Diagnostics.Debug.WriteLine("EEEEEEEEEEEEEEEEND: " + lowCashBalanceEndGame);
                Game1.stateManager.SetActive(true, "gameOverScene");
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
                NotificationManager.AddNotification(new Notification(Game1.GetLocalizedText("NotificationTitleBankrupcyWarning"), () => { Game1.letterTemplate.OpenLetter(Game1.defaultCanvas, Game1.GetLocalizedText("BankrupcyWarningTitle"), Game1.GetLocalizedText("BankrupcyWarningText", daysInARowBelowThreshold.ToString())); }));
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
            customerManager.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            customerManager.Draw(spriteBatch);
        }

    }
}

using Core.InventoryManagement;
using Fishing.Scripts.Minigames;
using Fishing.Scripts.Restaurant;
using Fishing.Scripts.Restaurant.Customers;
using Fishing.Scripts.UI;
using Fishing.Scripts.Upgrades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.SaveSystem
{
    public class UserSettings
    {
        public float SFXVolume;
        public float musicVolume;
        public bool SFXToggle;
        public bool musicToggle;
        public string language;
        public bool isTutorialEnabled;
    }
    public class SaveFile
    {
        public required string gameVersion;
        public required List<InventoryItemHolder> inventory;
        public required int money;
        public required DateHolder date;
        public required int totalDaysSinceStart;
        public required Dictionary<string, int> upgradesContainer;
        public required string restaurantName;
        public required int openingHour;
        public required int closingHour;
        public required int peakHour;
        public required float peakHourMultiplier;
        public required int? openingHourTemporary;
        public required int? closingHourTemporary;
        public required int maxCostumersPerHour;
        public required int currentCustomerCountPerHour;
        public required int totalCustumersPerDay;
        public required Dictionary<int, int> itemsSoldToday;
        public required int numberOfCustomersToday;
        public required float averageSatisfactionToday;
        public required int profitsToday;
        public required int tipsToday;
        public required int moneyBalanceBelowZeroInRow;
        public required bool isFirstTimeMoneyBalanceBelowWarningThreshold;
        public required int taxPerCustomer;
        public required int rent;
        public required bool isPeakHour;
        public required bool wasLastDayBelowWarningThreshold;
        public required int daysInARowBelowThreshold;
        public required bool isOpen;
        public required int moneyInTippingJar;
        public required RestaurantMenu currentRestaurantMenu;
        public required RestaurantState restaurantState;
        public required List<float> averageSatisfactionLast7Days;
        public required List<InventoryItemHolder> craftingAreaContent;
        public required int[] ovenContent = new int[3];
        public required int slicingAreaContent;
        public required int[] displayCounterContent = new int[3];
        public required int fryerContent;
        public required float fryingTimeRemaining;
        public required float ovenTimeRemaining;
        public required OvenState ovenState;
        public required string currentSceneName;
        public required FryingStage fryingStage;
        public required bool hasAdUpgradeBeenPurchased;
        public required float minTimeBetweenCustumers;
        public required float fishingRodCatchRadius;
        public required bool isServingCustomersToggleToggled;
        public required int totalMealsServed;
        public required int totalMoneyEarned;
        public required int totalFishCaught;
        public required int totalMoneySpentOnNewspapaerPurchases;
        public required int totalSquidCaught;
    }
}

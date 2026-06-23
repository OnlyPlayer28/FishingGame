using Core;
using Core.Audio;
using Core.Debug;
using Core.InventoryManagement;
using Fishing.Scripts.Restaurant;
using Fishing.Scripts.Scenes;
using Fishing.Scripts.UI.PauseScreenMenus;
using Fishing.Scripts.Upgrades;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.SaveSystem
{
    public class SaveFileEventArgs : EventArgs
    {
        public SaveFile saveFile;
    }
    internal static class SaveManager
    {
        public static EventHandler<SaveFileEventArgs> OnSaveFileLoadedEvent { get; set; }
        public static EventHandler OnSaveFileCreatedEvent { get; set; }
        public static EventHandler OnSaveFileDeletedEvent { get; set; }
        public static DateTime? lastTimeSaveWasLoaded { get; private set; } = null;
        static SaveManager()
        {
            OnSaveFileLoadedEvent += LoadSaveDataIntoGame;
        }
        public static string GetSavePathFolder()
        {
            //TODO: handle different operating systems?
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FishingGame", "Saves");
        }
        public static void DeleteSave(string path)
        {
            File.Delete(path+".json");
            System.Diagnostics.Debug.WriteLine("Deleted save: " + path);
            OnSaveFileDeletedEvent?.Invoke(default, EventArgs.Empty);
        }
        public static void SaveGame(string saveName = "save")
        {
            System.IO.Directory.CreateDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FishingGame", "Saves"));
            string savePath = Path.Combine(GetSavePathFolder(),$"{saveName}.json");
            SaveFile saveFile = new SaveFile()
            {
                gameVersion = Game1.gameVersion,
                inventory = Game1.player.inventory.inventory,
                money = Game1.player.money,
                date = DayNightSystem.GetCurrentDate(),
                totalDaysSinceStart = DayNightSystem.allDaysSum,
                upgradesContainer = Upgrades.UpgradesManager.SaveUpgrades(),
                restaurantName = Game1.player.restaurantManager.restaurantName,
                openingHour = Game1.player.restaurantManager.openingHour,
                closingHour = Game1.player.restaurantManager.closingHour,
                peakHour = Game1.player.restaurantManager.peakHour,
                peakHourMultiplier = Game1.player.restaurantManager.peakHourMultiplier,
                openingHourTemporary = Game1.player.restaurantManager.openingHourTemporary,
                closingHourTemporary = Game1.player.restaurantManager.closingHourTemporary,
                maxCostumersPerHour = Game1.player.restaurantManager.maxCostumersPerHour,
                currentCustomerCountPerHour = Game1.player.restaurantManager.currentCustomerCountPerHour,
                totalCustumersPerDay = Game1.player.restaurantManager.totalCustumersPerDay,
                itemsSoldToday = Game1.player.restaurantManager.itemsSoldToday,
                numberOfCustomersToday = Game1.player.restaurantManager.numberOfCustomersToday,
                averageSatisfactionToday = Game1.player.restaurantManager.averageSatisfactionToday,
                profitsToday = Game1.player.restaurantManager.profitsToday,
                tipsToday = Game1.player.restaurantManager.tipsToday,
                moneyBalanceBelowZeroInRow = Game1.player.restaurantManager.moneyBalanceBelowZeroInRow,
                isFirstTimeMoneyBalanceBelowWarningThreshold = Game1.player.restaurantManager.isFirstTimeMoneyBalanceBelowWarningThreshold,
                taxPerCustomer = Game1.player.restaurantManager.taxPerCustomer,
                rent = Game1.player.restaurantManager.rent,
                isPeakHour = Game1.player.restaurantManager.isPeakHour,
                wasLastDayBelowWarningThreshold = Game1.player.restaurantManager.wasLastDayBelowWarningThreshold,
                daysInARowBelowThreshold = Game1.player.restaurantManager.daysInARowBelowThreshold,
                isOpen = Game1.player.restaurantManager.isOpen,
                moneyInTippingJar = Game1.player.restaurantManager.GetMoneyAmountInTippingJar(),
                currentRestaurantMenu = Game1.player.restaurantManager.currentRestaurantMenu,
                restaurantState = Game1.player.restaurantManager.restaurantState,
                averageSatisfactionLast7Days = Game1.player.restaurantManager.averageSatisfactionLast7Days,
                craftingAreaContent = Game1.stateManager.GetGameState<RestaurantScene>().cuttingBoardScreen.GetCraftingAreaInventoryContent(),
                slicingAreaContent = 0,
                ovenContent = Game1.stateManager.GetGameState<RestaurantScene>().ovenScreen.GetCurrentItemsInOven(),
                ovenTimeRemaining = Game1.stateManager.GetGameState<RestaurantScene>().ovenScreen.GetCurrentBakeTime(),
                ovenState = Game1.stateManager.GetGameState<RestaurantScene>().ovenScreen.currentOvenState,
                displayCounterContent = Game1.stateManager.GetGameState<RestaurantScene>().displayCounterScreen.GetItemsStoredInDisplayCounter(),
                fryerContent = Game1.stateManager.GetGameState<RestaurantScene>().fryerScreen.minigame.GetCurrentItemBeingFried(),
                fryingTimeRemaining = Game1.stateManager.GetGameState<RestaurantScene>().fryerScreen.minigame.GetCurrentFryingProgress(),
                fryingStage = Game1.stateManager.GetGameState<RestaurantScene>().fryerScreen.minigame.fryingStage,
                currentSceneName = Game1.stateManager.currentScene.GetType() == typeof(PauseScene) ? Game1.stateManager.gameStates.FirstOrDefault(p => p.isDrawing).name : Game1.stateManager.GetActiveGameState().name,
                hasAdUpgradeBeenPurchased = Game1.player.hasPurchasedAdUpgrade,
                minTimeBetweenCustumers = Game1.player.restaurantManager.customerManager.minTimeBetweenCustumers,
                fishingRodCatchRadius = Game1.player.fishingRodCatchRadius,
                isServingCustomersToggleToggled = Game1.stateManager.GetGameState<PauseScene>().GetServingCustomersToggleState(),
                totalFishCaught = Game1.player.totalFishCaught,
                totalMealsServed = Game1.player.totalMealsServed,
                totalMoneyEarned = Game1.player.totalMoneyEarned,
                totalMoneySpentOnNewspapaerPurchases = Game1.player.totalMoneySpentOnNewspapaerPurchases,
                totalSquidCaught = Game1.player.totalSquidCaught,
            };

            FileWriter.WriteJson(saveFile, savePath, false, System.IO.FileAttributes.Normal,formatting:Newtonsoft.Json.Formatting.None);
            OnSaveFileCreatedEvent?.Invoke(default, EventArgs.Empty);
        }
        public static void SaveUserSettings()
        {
            System.IO.Directory.CreateDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FishingGame", "Settings"));
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FishingGame", "Settings", "settings.json");

            FileWriter.WriteJson(new UserSettings
            {
                SFXVolume = AudioManager.sfxVolume,
                musicVolume = AudioManager.musicVolume,
                SFXToggle = AudioManager.isSoundEnabled,
                musicToggle = AudioManager.isMusicEnabled,
                language = Game1.languageAbrToSave,
                isTutorialEnabled = Game1.player.isTutorialEnabled,
            },
                path,false
            );
        }
        public static UserSettings LoadUserSettings()
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FishingGame", "Settings", "settings.json");
            return FileWriter.ReadJson<UserSettings>(path, false);
        }
        public static void LoadGame(string saveName)
        {
            string savePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FishingGame", "Saves",saveName+ ".json");
            lastTimeSaveWasLoaded = DateTime.Now;
            try
            {
                OnSaveFileLoadedEvent?.Invoke(default, new SaveFileEventArgs { saveFile = FileWriter.ReadJson<SaveFile>(savePath, false) });
            }
            catch (Exception e)
            {
                throw new Exception("Failed to load save file:\n"+e);
            }
        }
        private static void LoadLatestVersion(SaveFileEventArgs e)
        {
            Game1.player.inventory.LoadData(e.saveFile.inventory);
            Game1.player.GiveMoney(-Game1.player.money);
            Game1.player.GiveMoney(e.saveFile.money);
            DayNightSystem.SetTime((int)e.saveFile.date.hours, e.saveFile.date.minutes);
            DayNightSystem.SetDate(e.saveFile.date.day, e.saveFile.date.month, e.saveFile.date.year);
            DayNightSystem.allDaysSum = e.saveFile.totalDaysSinceStart;
            UpgradesManager.OnSaveFileLoaded(default,e);

            Game1.player.restaurantManager.SetRestaurantName(e.saveFile.restaurantName);
            Game1.player.restaurantManager.SetOpeningHours(e.saveFile.openingHour);
            Game1.player.restaurantManager.SetClosingHours(e.saveFile.closingHour);
            Game1.player.restaurantManager.openingHourTemporary = e.saveFile.openingHourTemporary;
            Game1.player.restaurantManager.closingHourTemporary = e.saveFile.closingHourTemporary;
            Game1.player.restaurantManager.maxCostumersPerHour = e.saveFile.maxCostumersPerHour;
            Game1.player.restaurantManager.currentCustomerCountPerHour = e.saveFile.currentCustomerCountPerHour;
            Game1.player.restaurantManager.totalCustumersPerDay = e.saveFile.totalCustumersPerDay;
            Game1.player.restaurantManager.itemsSoldToday = e.saveFile.itemsSoldToday;
            Game1.player.restaurantManager.numberOfCustomersToday = e.saveFile.numberOfCustomersToday;
            Game1.player.restaurantManager.averageSatisfactionToday = e.saveFile.averageSatisfactionToday;
            Game1.player.restaurantManager.profitsToday = e.saveFile.profitsToday;
            Game1.player.restaurantManager.GiveTip(e.saveFile.moneyInTippingJar);
            Game1.player.restaurantManager.tipsToday = e.saveFile.tipsToday;
            Game1.player.restaurantManager.moneyBalanceBelowZeroInRow = e.saveFile.moneyBalanceBelowZeroInRow;
            Game1.player.restaurantManager.isFirstTimeMoneyBalanceBelowWarningThreshold = e.saveFile.isFirstTimeMoneyBalanceBelowWarningThreshold;
            Game1.player.restaurantManager.taxPerCustomer = e.saveFile.taxPerCustomer;
            Game1.player.restaurantManager.rent = e.saveFile.rent;
            Game1.player.restaurantManager.isPeakHour = e.saveFile.isPeakHour;
            Game1.player.restaurantManager.wasLastDayBelowWarningThreshold = e.saveFile.wasLastDayBelowWarningThreshold;
            Game1.player.restaurantManager.daysInARowBelowThreshold = e.saveFile.daysInARowBelowThreshold;
            Game1.player.restaurantManager.isOpen = e.saveFile.isOpen;
            foreach (var item in Game1.player.restaurantManager.currentRestaurantMenu.menuItems.ToArray())
            {
                Game1.player.restaurantManager.currentRestaurantMenu.RemoveMenuItem(item.ID);
            }
            foreach (var item in e.saveFile.currentRestaurantMenu.menuItems)
            {
                Game1.player.restaurantManager.currentRestaurantMenu.AddMenuItem(item.ID, item.price);
            }
            Game1.player.restaurantManager.restaurantState = e.saveFile.restaurantState;
            Game1.player.restaurantManager.averageSatisfactionLast7Days = e.saveFile.averageSatisfactionLast7Days;
            Game1.player.restaurantManager.customerManager.minTimeBetweenCustumers = e.saveFile.minTimeBetweenCustumers;
            Game1.player.DeleteOldAchievmentData();
            Game1.player.fishingRodCatchRadius = e.saveFile.fishingRodCatchRadius;
            Game1.player.totalSquidCaught = e.saveFile.totalSquidCaught;
            Game1.player.totalFishCaught = e.saveFile.totalFishCaught;
            Game1.player.totalMealsServed = e.saveFile.totalMealsServed;
            Game1.player.totalMoneyEarned = e.saveFile.totalMoneyEarned;
            Game1.player.totalMoneySpentOnNewspapaerPurchases = e.saveFile.totalMoneySpentOnNewspapaerPurchases;

            //peakHour = Game1.player.restaurantManager.peakHour,
            //peakHourMultiplier = Game1.player.restaurantManager.peakHourMultiplier,
        }
        private static void LoadSaveDataIntoGame(Object o,SaveFileEventArgs e)
        {
            if(e.saveFile.gameVersion != Game1.gameVersion)
            {
                //TODO: convert save files
                System.Diagnostics.Debug.WriteLine("game version and save version don't match up");
            }
            else
            {
                LoadLatestVersion(e);
            }
        }
    }
}

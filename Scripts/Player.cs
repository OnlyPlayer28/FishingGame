using Core.Audio;
using Core.Cameras;
using Core.InventoryManagement;
using Fishing.Scripts.Achievments;
using Fishing.Scripts.Minigames;
using Fishing.Scripts.Restaurant;
using Fishing.Scripts.SaveSystem;
using Fishing.Scripts.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts
{
    public class AchievmentEventArgs : EventArgs
    {
        public IAchievment achievment;
    }
    public class Player
    {
        public float fishHookReactionTime { get; private set; } = 1.5f;
        Random random = new Random();

        public int money { get;private set; } = 0;
        public Inventory inventory { get; set; }

        public RestaurantManager restaurantManager { get; set; }
        public EventHandler OnMoneyGivenToPlayerEvent { get; set; }
        public bool hasPurchasedAdUpgrade { get; set; }
        public float fishingRodCatchRadius { get; set; } = 1.5f;
        public bool isTutorialEnabled { get; set; }
        public EventHandler OnTutorialEnabledStateChangedEvent { get; set; }

        public Dictionary<Type,Tuple<IAchievment,bool>> achievments { get;private set;} = new Dictionary<Type, Tuple<IAchievment,bool>>()
        {
            {typeof(BigSpender),new Tuple<IAchievment, bool>( new BigSpender(),false) },
            { typeof(FishyBusiness),new Tuple < IAchievment, bool >(new FishyBusiness(), false)},
            { typeof(MasterAngler),new Tuple < IAchievment, bool >(new MasterAngler(), false)},
            { typeof(IDontNeedTips),new Tuple < IAchievment, bool >(new IDontNeedTips(), false)}
        };

        #region achievmentTracking
        private int _totalMealsServed;
        private int _totalMoneyEarned;
        private int _totalFishCaught;
        private int _totalMoneySpentOnNewspapaerPurchases;
        private int _totalSquidCaught;
        public int totalMealsServed { get { return _totalMealsServed; } set { _totalMealsServed = value; CheckForAchievmentProgress(); } }
        public int totalMoneyEarned { get { return _totalMoneyEarned; } set { _totalMoneyEarned = value; CheckForAchievmentProgress(); } }
        public int totalFishCaught { get { return _totalFishCaught; } set { _totalFishCaught = value; CheckForAchievmentProgress(); } }
        public int totalMoneySpentOnNewspapaerPurchases { get { return _totalMoneySpentOnNewspapaerPurchases; } set { _totalMoneySpentOnNewspapaerPurchases = value; CheckForAchievmentProgress(); } }
        public int totalSquidCaught { get { return _totalSquidCaught; } set { _totalSquidCaught = value; CheckForAchievmentProgress(); } }
        #endregion achievmentTracking

        public EventHandler<AchievmentEventArgs> OnAchievmentUpdatedEvent { get; set; }
        public Player()
        {
            inventory = new Inventory();
            restaurantManager = new RestaurantManager("default restaurant").SetOpeningHours(6).SetClosingHours(21);
        }
        public void SetTutorialEnabled(bool tutorialEnabled) { isTutorialEnabled = tutorialEnabled; OnTutorialEnabledStateChangedEvent?.Invoke(this, EventArgs.Empty); }
        public float CalculateCurrentFishCatchTime(Vector2 minAndMax)
        {
            return (float)random.Next((int)minAndMax.X,(int)minAndMax.Y);
        }
        public void GiveMoney(int amount){
            if(amount >0)
                totalMoneyEarned += amount;
            money += amount;
            OnMoneyGivenToPlayerEvent?.Invoke(this, EventArgs.Empty);
        }
        private void FadeOutFishingMinigame()
        {

        }
        public void OnFishCatch(Object sender,FishingMinigameEventArgs e)
        {
            totalFishCaught++;
            if(e.fishID == 2|| e.fishID == 3) { totalSquidCaught++; }
            Game1.stateManager.GetGameState<FishingScene>().boat.fishingState = FishingState.FishingResults;
            Game1.stateManager.GetGameState<FishingScene>().fishingResultsScreen.SetFish(e.fishID).SetActive(true);
        }
        public void OnFishingFailed(Object o,EventArgs e)
        {
            (Game1.stateManager.GetActiveGameState() as FishingScene).boat.fishingState = FishingState.Ascending;
        }
        public void OnFishHook(Object sender,FishHookEventArgs e)
        {
            e.fishingMinigame.OnFishCatchEvent += OnFishCatch;
        }
        public void Update(GameTime gameTime)
        {
            Game1.player.restaurantManager.Update(gameTime);
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            restaurantManager.Draw(spriteBatch);
        }
        public void DeleteOldAchievmentData()
        {
            foreach (var item in achievments.Keys.ToArray())
            {
                achievments[item] = new Tuple<IAchievment, bool>(achievments[item].Item1,false);
            }
            OnAchievmentUpdatedEvent?.Invoke(this, new AchievmentEventArgs { achievment = null });
        }
        private void UnlockAchievment<T>(bool playSound) where T : IAchievment
        {

            achievments[typeof(T)] = new Tuple<IAchievment, bool>(achievments[typeof(T)].Item1, true);
            if (playSound)
                AudioManager.PlayCue("achievment");

            OnAchievmentUpdatedEvent?.Invoke(this, new AchievmentEventArgs { achievment = achievments.Values.First(p => p.Item1.GetType().Name == typeof(T).Name).Item1});
        }
        public void CheckForAchievmentProgress()
        {
            bool playSoundOnUnlocking = true;
            if(SaveManager.lastTimeSaveWasLoaded!= null&&(DateTime.Now-SaveManager.lastTimeSaveWasLoaded) <= new TimeSpan(0, 0, 2)) { playSoundOnUnlocking = false; }
            if(achievments[typeof(BigSpender)].Item2==false&& totalMoneySpentOnNewspapaerPurchases >= 1000) { UnlockAchievment<BigSpender>(playSoundOnUnlocking); }
            if(achievments[typeof(FishyBusiness)].Item2 == false && totalFishCaught >= 40) { UnlockAchievment<FishyBusiness>(playSoundOnUnlocking); }
            if (achievments[typeof(MasterAngler)].Item2 == false && totalSquidCaught >= 5) { UnlockAchievment<MasterAngler>(playSoundOnUnlocking); }
            if (achievments[typeof(IDontNeedTips)].Item2 == false && Game1.player.restaurantManager.GetMoneyAmountInTippingJar() >= 500) { UnlockAchievment<IDontNeedTips>(playSoundOnUnlocking); }

        }
    }
}

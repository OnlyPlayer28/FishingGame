using Core.Cameras;
using Core.InventoryManagement;
using Fishing.Scripts.Minigames;
using Fishing.Scripts.Restaurant;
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
    public class Player
    {
        public int fishingLevel { get; set; } = 0;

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
            money += amount;
            OnMoneyGivenToPlayerEvent?.Invoke(this, EventArgs.Empty);
        }
        private void FadeOutFishingMinigame()
        {

        }
        public void OnFishCatch(Object sender,FishingMinigameEventArgs e)
        {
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
    }
}

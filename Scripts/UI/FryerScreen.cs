using Core.UI;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Components;
using Core.UI.Elements;
using Fishing.Core.Components;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Core.Debug;
using Core;
using Core.Effects;
using Core.Audio;
using Fishing.Scripts.Crafting;
using Core.InventoryManagement;
using Fishing.Scripts.Minigames;
namespace Fishing.Scripts.UI
{
    internal class FryerScreen : IMenu
    {
        private Image backdrop;
        private Image backdropDark;
        private Text tutorialText;
        public FryingMinigame minigame { get; private set; }

        public FryerScreen(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            minigame = new FryingMinigame(position, size, layer, canvas, "fryingMinigameMenu");
            backdrop = new Image(new Rect(position, size, Helper.HexToRgb("#a8b5b2"), true, layer).SetFillColor(Helper.HexToRgb("#c7cfcc")),isActive=false);
            backdrop.SetActive(false);
            backdropDark = new Image(new Rect(Vector2.Zero, new Vector2(128), Color.Black * .8f, true, Layer.Overlay - .0001f), isActive: false, ignoreMouseInput: true);
            tutorialText = new Text(new Vector2(0, this.position.Y+this.size.Y+2), "", Color.White, Game1.Font_Big, layer: layer);

            canvas.AddElement("FryerScreen", backdrop, backdropDark);
            canvas.AddElement("FryerScreen", tutorialText);

            minigame.OnFryerStateChangedEvent += OnFryerStateChanged;
        }
        private void OnFryerStateChanged(Object o,EventArgs e)
        {
            string stringID = "";
            switch (minigame.fryingStage)
            {
                case FryingStage.None:
                    stringID = "TutorialFryingMinigameAddItems";
                    break;
                case FryingStage.Frying:
                    stringID ="TutorialFryingMinigameFrying";
                    break;
                case FryingStage.Burning:
                    stringID = "TutorialFryingMinigameTakeItemsOut";
                    break;
                default:
                    break;
            }
            tutorialText.text = Game1.GetLocalizedText(stringID);
            tutorialText.setPosition(new Vector2(Helper.GetCenteredPosAlongXAxis(Game1.GetLocalizedTextLength(stringID),128), tutorialText.GetWorldPosition().Y));
        }
        public override void LoadContent(ContentManager contentManager)
        {
            minigame.LoadContent(contentManager);
            base.LoadContent(contentManager);
        }
        public override IActive SetActive(bool active)
        {
            minigame.SetActive(active);
            canvas.SetGroupElementsActive("FryerScreen", active);
            if (active) tutorialText.SetActive(Game1.player.isTutorialEnabled);
            return base.SetActive(active);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            minigame.Draw(spriteBatch);
            backdrop.Draw(spriteBatch);
            base.Draw(spriteBatch);
        }
        public override void Update(GameTime gameTime)
        {
            minigame.Update(gameTime);
            backdrop.Update(gameTime);
                base.Update(gameTime);
        }
    }
}

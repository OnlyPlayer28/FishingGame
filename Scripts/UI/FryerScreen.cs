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
        public FryingMinigame minigame { get; private set; }

        public FryerScreen(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            minigame = new FryingMinigame(position, size, layer, canvas, "fryingMinigameMenu");
            backdrop = new Image(new Rect(position, size, Helper.HexToRgb("#a8b5b2"), true, layer).SetFillColor(Helper.HexToRgb("#c7cfcc")),isActive=false);
            backdrop.SetActive(false);
            backdropDark = new Image(new Rect(Vector2.Zero, new Vector2(128), Color.Black * .8f, true, Layer.Overlay - .0001f), isActive: false, ignoreMouseInput: true);

            canvas.AddUIELement(backdrop);
            canvas.AddUIELement(backdropDark);
        }
        public override void LoadContent(ContentManager contentManager)
        {
            minigame.LoadContent(contentManager);
            base.LoadContent(contentManager);
        }
        public override IActive SetActive(bool active)
        {
            minigame.SetActive(active);
            backdrop.SetActive(active);
            backdropDark.SetActive(active);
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

using Core;
using Core.Components;
using Core.Debug;
using Core.UI;
using Core.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Fishing.Scripts.UI
{
    public class CuttingBoardScreen : IMenu
    {
        private Image cuttingBoardSprite;
        public CuttingBoardScreen(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            cuttingBoardSprite = new Image(new Rect(position, size, Helper.HexToRgb("#61748d"), true, layer).SetFillColor(Helper.HexToRgb("#8694ad")), false,false);

            canvas.AddUIELement(cuttingBoardSprite);
            LoadContent(Game1.contentManager);
        }
        public override IActive SetActive(bool active)
        {
            cuttingBoardSprite.SetActive(active);
            return base.SetActive(active);
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
        public override void LoadContent(ContentManager contentManager)
        {
            
        }
    }
}

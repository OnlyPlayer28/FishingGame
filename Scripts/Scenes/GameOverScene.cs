using Core;
using Core.Debug;
using Core.SceneManagement;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.Restaurant;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Scenes
{
    internal class GameOverScene : IScene
    {
        private Canvas canvas;
        private Button exitButton;
        private Text gameOverReason;
        private Text titleText;
        public GameOverScene(string name, bool isActive = false, bool isDrawing = false) 
            : base(name, isActive, isDrawing)
        {
            canvas = new Canvas("canvas", isActive);
            titleText = new Text(new Vector2(40), Game1.GetLocalizedText("GameOverTitle"), ReferenceHolder.Red, Game1.Font_Big, layer: Layer.UI, isActive: true);
            titleText.scale = 2;
            gameOverReason = new Text(new Vector2(28, 50),"", ReferenceHolder.White, Game1.Font_Big, layer: Layer.UI, isActive: true);
            exitButton = new Button(new Rectangle(55,80,20,10),Color.DarkGray,Color.Gray,Layer.UI,"exitButton").SetButtonText(Game1.GetLocalizedText("Exit"),Color.White,Game1.Font_Big);
            exitButton.onButtonClickAction = () => { Game1.exitGameEvent?.Invoke(this, EventArgs.Empty); };

            canvas.AddElement("None",titleText,gameOverReason);
            canvas.AddElement("None", exitButton);
            components.Add(new Line(Vector2.Zero, new Vector2(128), Color.Black, Layer.Backdrop));
        }
        public override IScene SetActive(bool active)
        {
            canvas.SetActive(active);
            gameOverReason.text = GetGameOverReason();
            return base.SetActive(active);
        }
        private string GetGameOverReason()
        {
            if (RestaurantManager.lowCashBalanceEndGame) { return Game1.GetLocalizedText("GameOverReasonLowCashBalance"); }
            else if (RestaurantManager.lowSatisfactionEndGame) { return Game1.GetLocalizedText("GameOverReasonLowSatisfaction"); }
            else return "???";
        }
        public override void LoadContent(ContentManager contentManager)
        {
            canvas.LoadContent(contentManager);
            base.LoadContent(contentManager);
        }
        public override void DrawText(SpriteBatch spriteBatch)
        {
            canvas.DrawText(spriteBatch);
        }
        public override void Update(GameTime gameTime)
        {
            canvas.Update(gameTime);
            base.Update(gameTime);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
        public override void DrawUI(SpriteBatch spriteBatch)
        {
            canvas.Draw(spriteBatch);
        }
    }
}

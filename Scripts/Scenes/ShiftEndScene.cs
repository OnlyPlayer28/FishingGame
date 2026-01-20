using Core;
using Core.Debug;
using Core.SceneManagement;
using Core.UI;
using Core.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Scenes
{
    class ShiftEndScene : IScene
    {
        private Canvas canvas;
        private Button continueButton;
        private Rect backdrop;
        private Text profitsText;
        private Text profitsTextData;
        public ShiftEndScene(string name, bool isActive = false, bool isDrawing = false) 
            : base(name, isActive, isDrawing)
        {
            canvas = new Canvas("canvas", false);
            continueButton = new Button(new Vector2(54,100),new Vector2(23,10),Layer.AlwaysOnTop,"continueButton",false,"click")
                .SetButtonText("continue",Color.White,Game1.Font_Big).SetSimpleSprite(ReferenceHolder.DarkBrown,ReferenceHolder.Brown);
            profitsText = new Text(new Vector2(26,12), "", Color.Wheat, Game1.Font_Big, layer: Layer.AlwaysOnTop);
            profitsTextData = new Text(new Vector2(85, 30), "", Color.Wheat, Game1.Font_Big, layer: Layer.AlwaysOnTop);
            canvas.AddTextElement(profitsText);
            canvas.AddTextElement(profitsTextData);

            backdrop = new Rect(new Vector2(24, 9), new Vector2(80, 110), Helper.HexToRgb("#542424"), true, Layer.UI).SetFillColor(Helper.HexToRgb("#6e3b34"));

            continueButton.OnButtonClickEvent += OnButtonClick;
            canvas.AddClickableElement(continueButton);

            profitsText.text = /*$"rent:\ntaxes:\nprofits:\ntips:\n--------------------------------\ntotal:"*/"";

        }
        public override IScene SetDrawing(bool drawing)
        {
            canvas.SetDrawing(drawing);
            return base.SetDrawing(drawing);
        }
        public override IScene SetActive(bool active)
        {
            
            canvas.isActive = active;
            continueButton.SetActive(active);
            profitsText.SetActive(active);
            profitsTextData.SetActive(active);
            if (active) { UpdateProfitsText(); }
            if (active) { Game1.disableHUDGloballyEvent?.Invoke(this, EventArgs.Empty); }
            else { Game1.enableHUDGloballyEvent?.Invoke(this, EventArgs.Empty); }
           
            return base.SetActive(active);
        }
        private void UpdateProfitsText()
        {
            return;
            int total = Game1.player.restaurantManager.profitsToday + Game1.player.restaurantManager.tipsToday - (Game1.player.restaurantManager.rent + (Game1.player.restaurantManager.taxPerCustomer * Game1.player.restaurantManager.numberOfCustomersToday));
            profitsTextData.text = 
                $"-{Game1.player.restaurantManager.rent}" +
                $"\n-{Game1.player.restaurantManager.taxPerCustomer * Game1.player.restaurantManager.numberOfCustomersToday}" +
                $"\n+{Game1.player.restaurantManager.profitsToday}" +
                $"\n+{Game1.player.restaurantManager.tipsToday}"+
                $"\n\n{total}";
        }
        public void OnButtonClick(Object o,ButtonEventArgs e)
        {
            if(e.buttonRef.name == "continueButton")
            {
                Game1.stateManager.SetActiveAndPause(false, "shiftEndScene");
            }
        }

        public void SetSummaryText(int day,int earnings,int taxes,int rent,int tips)
        {
            int income = earnings;
            System.Diagnostics.Debug.WriteLine("earing today are: " + income);
            profitsText.text = "";
            profitsText.text += Game1.GetLocalizedText("NewDayScreen_Title", day.ToString());
            string @object = Game1.GetLocalizedText("NewDayScreen_Summary", new string[] { (income).ToString(), taxes.ToString(), rent.ToString(), (income - taxes - rent).ToString() });
            foreach (var item in @object.Split('\n'))
            {
                string[] splitText = item.Split(':');
                
                profitsText.text += String.Format("{0,-30} {1,-6}", "\n" + splitText[0], splitText.Length == 1 ? "" : splitText[1]);
            }
        }
        public override void Update(GameTime gameTime)
        {
            canvas.Update(gameTime);
            base.Update(gameTime);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            backdrop.Draw(spriteBatch);
            base.Draw(spriteBatch);
        }
        public override void DrawText(SpriteBatch spriteBatch)
        {
            canvas.DrawText(spriteBatch);
        }

        public override void DrawUI(SpriteBatch spriteBatch)
        {
            canvas.Draw(spriteBatch);
        }
    }
}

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
namespace Fishing.Scripts.UI
{
     struct FryingRecipe
    {
        public FryingRecipe(int input,int output)
        {
            this.input = input;
            this.output = output;
        }
        public int input;
        public int output;
    }
    internal class FrierScreen : IMenu
    {
        private ItemSelectionBar inventoryBar;
        private Image backdrop;
        private Image mesh;
        private ProgressBar fryingProgress;

        private float fryingTime = 5f;

        public bool isFrying { get; private set; }
        public EventHandler OnFryingEndEvent { get; set; }

        private int? currentItemBeingFried=null;
        public FryingRecipe[] recipes;
        public FrierScreen(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            backdrop = new Image(new Rect(position, size, Helper.HexToRgb("#a8b5b2"), true, layer).SetFillColor(Helper.HexToRgb("#c7cfcc")),isActive=false);
            backdrop.SetActive(false);
            mesh = new Image(new Sprite(position + new Vector2((size.X/4),10), new Rectangle(28, 54, 57, 30), "Art/UI/UI", layer: layer - .00001f),true,false);
            inventoryBar = new ItemSelectionBar(position + new Vector2(11, size.Y-25), "bar", layer - .001f, 5, 2, Tags.Friable, Game1.player.inventory,
                new Sprite(position, new Rectangle(56, 17, 12, 12), "Art/UI/UI", "", layer - .001f), Game1.contentManager, Game1.Font_24, canvas, false);

            fryingProgress = new ProgressBar(position+new Vector2((size.X/4)+6,45), new Vector2(34, 7), Helper.HexToRgb("#c09473"), Helper.HexToRgb("#ad7757"), Helper.HexToRgb("#e8c170"), false, layer: layer - .001f);
            fryingProgress.SetMaxAndMinValues(0, 5);
            fryingProgress.SetValue(5);
            canvas.AddUIELement(inventoryBar);
            canvas.AddUIELement(mesh);
            canvas.AddUIELement(backdrop);
            canvas.AddUIELement(fryingProgress);

            inventoryBar.OnSelectionMadeEvent += OnFrierTurnedOn;
            OnFryingEndEvent += OnFryingEnd;

        }
        public override void LoadContent(ContentManager contentManager)
        {
            recipes = FileWriter.ReadJson<FryingRecipe[]>(contentManager.RootDirectory + "/Data/Crafting/frierRecipes.json");

            inventoryBar.LoadContent(contentManager);
            base.LoadContent(contentManager);
        }
        public void OnFrierTurnedOn(Object o,ItemSelectionBarEventArgs e)
        {
            if (!isFrying)
            {
                currentItemBeingFried = e.ID;
                Game1.player.inventory.AddItem(Game1.GetItem((int)currentItemBeingFried), -1);
                isFrying = true;
            }
        }
        private void OnFryingEnd(Object o,EventArgs e)
        {
            fryingProgress.SetValue(fryingTime);
            isFrying = false;
            Game1.player.inventory.AddItem(Game1.GetItem(recipes.Where(p => p.input == currentItemBeingFried).First().output));
        }
        public override IActive SetActive(bool active)
        {
            fryingProgress.SetActive(active);
            mesh.SetActive(active);
            backdrop.SetActive(active);
            inventoryBar.SetActive(active);
            return base.SetActive(active);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            backdrop.Draw(spriteBatch);
            inventoryBar.Draw(spriteBatch);
            base.Draw(spriteBatch);
        }
        public override void Update(GameTime gameTime)
        {
            backdrop.Update(gameTime);
            inventoryBar.Update(gameTime);
            if (isFrying)
            {
                fryingProgress.DecreaseValue((float)gameTime.ElapsedGameTime.TotalSeconds);
                if (fryingProgress.GetValue()<=0) {OnFryingEndEvent?.Invoke(this,EventArgs.Empty); }
            }
            base.Update(gameTime);
        }
    }
}

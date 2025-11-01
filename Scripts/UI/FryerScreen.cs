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
namespace Fishing.Scripts.UI
{

    enum FryingStage
    {
        None,
        Frying,
        Burning
    }
    internal class FryerScreen : IMenu
    {
        private ItemSelectionBar inventoryBar;
        private Image backdrop;
        private Image mesh;
        private ProgressBar fryingProgress;
        private Image backdropDark;

        private float fryingTime = 6.5f;
        private float timeUntilBurned = 4f;
        private FryingStage fryingStage;
        public bool isFrying { get; private set; }

        public EventHandler OnFryingEndEvent { get; set; }
        public EventHandler OnBurningStartEvent { get; set; }
        public EventHandler OnFryingStartEvent { get; set; }

        public List<CraftingRecipe> recipes;
        private Inventory frierInventory;
        public FryerScreen(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            frierInventory = new Inventory("frierInventory");
            backdrop = new Image(new Rect(position, size, Helper.HexToRgb("#a8b5b2"), true, layer).SetFillColor(Helper.HexToRgb("#c7cfcc")),isActive=false);
            backdrop.SetActive(false);
            backdropDark = new Image(new Rect(Vector2.Zero, new Vector2(128), Color.Black * .5f, true, Layer.Overlay - .0001f), isActive: false, ignoreMouseInput: true);
            mesh = new Image(new Sprite(position + new Vector2((size.X/4),10)+new Vector2(28,15), new Rectangle(28, 54, 57, 30), "Art/UI/UI", layer: layer - .00001f),true,false);
            ((Sprite)mesh.objectToDraw).SetOrigin(Origin.Center);
            inventoryBar = new ItemSelectionBar(position + new Vector2(11, size.Y-25), "bar", layer - .001f, 5, 2, Tags.Friable, Game1.player.inventory,
                new Sprite(position, new Rectangle(56, 17, 12, 12), "Art/UI/UI", "", layer - .001f), Game1.contentManager, Game1.Font_Big, canvas, false);

            fryingProgress = new ProgressBar(position+new Vector2((size.X/4)+6,45), new Vector2(34, 7), Helper.HexToRgb("#c09473"), Helper.HexToRgb("#ad7757"), Helper.HexToRgb("#e8c170"), false, layer: layer - .001f);
            fryingProgress.SetMaxAndMinValues(0, fryingTime);
            fryingProgress.SetValue(fryingTime);
            canvas.AddUIELement(inventoryBar);
            canvas.AddUIELement(mesh);
            canvas.AddUIELement(backdrop);
            canvas.AddUIELement(fryingProgress);
            canvas.AddUIELement(backdropDark);

            inventoryBar.OnSelectionMadeEvent += OnFryerTurnedOn;
            OnFryingEndEvent += OnFryingEnd;
            OnBurningStartEvent += OnBurningStart;
            InputManager.OnMouseClickEvent += OnMouseButtonClicked;

        }
        public override void LoadContent(ContentManager contentManager)
        {
            recipes = FileWriter.ReadJson<List<CraftingRecipe>>(contentManager.RootDirectory + "/Data/Crafting/frierRecipes.json");

            inventoryBar.LoadContent(contentManager);
            base.LoadContent(contentManager);
        }
        private void AwardItemsToPlayerAfterFrying()
        {
            for (int i = 0; i < frierInventory.inventory.Count; i++)
            {
                CraftingRecipe recipe = recipes.First(p => p.CanCraft(frierInventory));
                recipe.Craft(frierInventory, Game1.player.inventory);
            }
  
        }
        private void OnMouseButtonClicked(Object o,MouseInputEventArgs e)
        {
            if (!isActive) { return; }
            if(e.mouseButton == MouseButton.Left&&InputManager.GetMouseRect().Intersects(((Sprite)mesh.objectToDraw).GetCollisionRect()))
            {
                if (fryingStage == FryingStage.Burning)
                {
                    ((Sprite)mesh.objectToDraw).StopAllEffects();
                    AwardItemsToPlayerAfterFrying();
                    OnFryingEndEvent?.Invoke(this, EventArgs.Empty);
                    ((Sprite)mesh.objectToDraw).AddEffect( new Scale(1.15f, .095f, mesh.objectToDraw));
                }
            }
        }
        public void OnFryerTurnedOn(Object o,ItemSelectionBarEventArgs e)
        {
            if (fryingStage ==FryingStage.None)
            {
                AudioManager.PlayCue("sizzle");
                ((Sprite)mesh.objectToDraw).AddEffect(new Shake(.02f,fryingTime, mesh.objectToDraw));
                frierInventory.AddItem(e.ID);
                Game1.player.inventory.AddItem(e.ID,-1);
                fryingStage = FryingStage.Frying;

                OnFryingStartEvent?.Invoke(this, EventArgs.Empty);
            }
        }
        private void OnFryingEnd(Object o,EventArgs e)
        {
            ((Sprite)mesh.objectToDraw).StopAllEffects();
            AudioManager.StopCue("sizzle");
            fryingProgress.SetMaxAndMinValues(0, fryingTime);
            fryingProgress.SetValue(fryingTime);
            fryingStage = FryingStage.None;
            fryingProgress.SetFillColor(Helper.HexToRgb("#e8c170"));
        }
        private void OnBurningStart(Object o,EventArgs e)
        {
            AudioManager.StopCue("sizzle");
            AudioManager.PlayCue("frying_ended");
            AudioManager.PlayCue("sizzle");
            ((Sprite)mesh.objectToDraw).AddEffect(new Shake(.02f, timeUntilBurned, mesh.objectToDraw));
            fryingProgress.SetMaxAndMinValues(0, timeUntilBurned);
            fryingProgress.SetValue(timeUntilBurned);
            fryingStage = FryingStage.Burning;
            fryingProgress.SetFillColor(Helper.HexToRgb("#a53030"));
        }
        public override IActive SetActive(bool active)
        {
            fryingProgress.SetActive(active);
            mesh.SetActive(active);
            backdrop.SetActive(active);
            inventoryBar.SetActive(active);
            backdropDark.SetActive(active);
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
            if (fryingStage == FryingStage.Frying)
            {
                fryingProgress.DecreaseValue((float)gameTime.ElapsedGameTime.TotalSeconds);
                if (fryingProgress.GetValue()<=0) {OnBurningStartEvent?.Invoke(this,EventArgs.Empty); }
            }else if(fryingStage == FryingStage.Burning)
            {
                fryingProgress.DecreaseValue((float)gameTime.ElapsedGameTime.TotalSeconds);
                if (fryingProgress.GetValue() <= 0) { OnFryingEndEvent?.Invoke(this, EventArgs.Empty); }
            }
                base.Update(gameTime);
        }
    }
}

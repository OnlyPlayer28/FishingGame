using Core;
using Core.Audio;
using Core.Components;
using Core.Debug;
using Core.Effects;
using Core.InventoryManagement;
using Core.UI;
using Core.UI.Elements;
using Fishing.Core.Components;
using Fishing.Scripts.Crafting;
using Fishing.Scripts.SaveSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Minigames
{
    public enum FryingStage
    {
        None,
        Frying,
        Burning
    }
    internal class FryingMinigame : IMenu
    {
        private float fryingTime = 10f;
        private float timeUntilBurned = 4f;
        private float minigameTimeBonus = 1.5f;
        private float cursorSpeed = 30f;
        public FryingStage fryingStage { get;private set; }

        public List<CraftingRecipe> recipes;
        private Inventory frierInventory;
        private Vector2 progressBarRelativePos;
        private Vector2 defaultMeshPosition;
        #region UI
        private ItemSelectionBar inventoryBar;
        private Image mesh;
        private ProgressBar fryingProgress;
        private Image timingMinigameBackdrop;
        private Image timingMinigameHitArea;
        private Image minigameCursor;
        #endregion UI

        #region Events
        public EventHandler OnFryerStateChangedEvent { get; set; }
        public EventHandler OnFryingEndEvent { get; set; }
        public EventHandler OnBurningStartEvent { get; set; }
        public EventHandler OnFryingStartEvent { get; set; }
        #endregion Events

        public FryingMinigame(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu")
            : base(position, size, layer, canvas, name)
        {
            frierInventory = new Inventory("frierInventory");
            defaultMeshPosition = position + new Vector2((size.X / 4), 10) + new Vector2(28, 15);
            mesh = new Image(new Sprite(defaultMeshPosition, new Rectangle(28, 54, 57, 30), "Art/UI/UI", layer: layer - .00001f), true, false);
            ((Sprite)mesh.objectToDraw).SetOrigin(Origin.Center);

            inventoryBar = new ItemSelectionBar(position + new Vector2(11, size.Y - 25), "bar", layer - .001f, 5, 2, Tags.Friable, Game1.player.inventory,
                new Sprite(position, new Rectangle(56, 17, 12, 12), "Art/UI/UI", "", layer - .001f), Game1.contentManager, Game1.Font_Big, canvas, false);

            fryingProgress = new ProgressBar(position + new Vector2((size.X / 4) + 6, 45), new Vector2(34, 7), Helper.HexToRgb("#c09473"), Helper.HexToRgb("#ad7757"), Helper.HexToRgb("#e8c170"), false, layer: layer - .001f);
            fryingProgress.SetMaxAndMinValues(0, fryingTime);
            fryingProgress.SetValue(fryingTime);
            progressBarRelativePos = new Vector2((fryingProgress.position.X-mesh.position.X), fryingProgress.position.Y - (mesh.position.Y));
            timingMinigameBackdrop = new Image(new Line(fryingProgress.position, fryingProgress.size+new Vector2(0,-2), new Color(129,151,150), layer: layer - .00001f), true, false);
            timingMinigameHitArea = new Image(new Line(fryingProgress.position+new Vector2(0,0), new Vector2(5,fryingProgress.size.Y-2), new Color(223, 132, 165), layer: layer - .0001f), true, false);
            minigameCursor = new Image(new Line(timingMinigameHitArea.position+new Vector2(20,0), new Vector2(1, timingMinigameHitArea.size.Y), Color.Red, timingMinigameHitArea.layer - .0001f), false, false);

            canvas.AddElement("None", inventoryBar as IUIElement, mesh, fryingProgress, timingMinigameBackdrop, timingMinigameHitArea, minigameCursor);

            inventoryBar.OnSelectionMadeEvent += OnFryerTurnedOn;
            OnFryingEndEvent += OnFryingEnd;
            OnBurningStartEvent += OnBurningStart;
            InputManager.OnMouseClickEvent += OnMouseButtonClicked;
            SaveManager.OnSaveFileLoadedEvent+= OnSaveFileLoaded;

            CalculateNewHitAreaPosition();
            minigameCursor.position = timingMinigameHitArea.position+new Vector2(timingMinigameHitArea.size.X+2,0);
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
        private void OnMouseButtonClicked(Object o, MouseInputEventArgs e)
        {
            if (!isActive) { return; }
            if (e.mouseButton == MouseButton.Left )
            {
                if (fryingStage == FryingStage.Burning&& InputManager.GetMouseRect().Intersects(((Sprite)mesh.objectToDraw).GetCollisionRect()))
                {
                    ((Sprite)mesh.objectToDraw).StopAllEffects();
                    AwardItemsToPlayerAfterFrying();
                    OnFryingEndEvent?.Invoke(this, EventArgs.Empty);
                    ((Sprite)mesh.objectToDraw).AddEffect(new Scale(1.15f, .095f, mesh.objectToDraw));
                }
                if(fryingStage == FryingStage.Frying && minigameCursor.GetCollisionBox().Intersects(timingMinigameHitArea.GetCollisionBox()))
                {
                    fryingProgress.DecreaseValue(minigameTimeBonus);
                    CalculateNewHitAreaPosition();
                    ((Sprite)mesh.objectToDraw).AddEffect(new Shake(.1f, .05f, mesh.objectToDraw));
                    ((Sprite)mesh.objectToDraw).AddEffect(new Scale(1.05f, .095f, mesh.objectToDraw));
                    AudioManager.PlayCue("intense_sizzle");
                }
            }
        }
        public void OnFryerTurnedOn(Object o, ItemSelectionBarEventArgs e)
        {
            if (fryingStage == FryingStage.None)
            {
                StartFryingProcess();
                frierInventory.AddItem(e.ID);
                Game1.player.inventory.AddItem(e.ID, -1);
            }
        }
        private void StartFryingProcess()
        {
            StartTimingMinigame();
            AudioManager.PlayCue("sizzle");
            ((Sprite)mesh.objectToDraw).AddEffect(new Shake(.02f, fryingProgress.GetValue(), mesh.objectToDraw));
            fryingStage = FryingStage.Frying;

            OnFryingStartEvent?.Invoke(this, EventArgs.Empty);
            OnFryerStateChangedEvent?.Invoke(this, EventArgs.Empty);
        }
        private void OnFryingEnd(Object o, EventArgs e)
        {
            ((Sprite)mesh.objectToDraw).StopAllEffects();
            AudioManager.StopCue("sizzle");
            fryingProgress.SetMaxAndMinValues(0, fryingTime);
            fryingProgress.SetValue(fryingTime);
            fryingStage = FryingStage.None;
            fryingProgress.SetFillColor(Helper.HexToRgb("#e8c170"));
        }
        private void OnBurningStart(Object o, EventArgs e)
        {
            StartBurning();
        }
        private void StartBurning()
        {
            EndTimingMinigame();
            AudioManager.StopCue("sizzle");
            AudioManager.PlayCue("frying_ended");
            AudioManager.PlayCue("sizzle");
            ((Sprite)mesh.objectToDraw).AddEffect(new Shake(.02f, timeUntilBurned, mesh.objectToDraw));
            fryingProgress.SetMaxAndMinValues(0, timeUntilBurned);
            fryingProgress.SetValue(timeUntilBurned);
            fryingStage = FryingStage.Burning;
            fryingProgress.SetFillColor(Helper.HexToRgb("#a53030"));

            OnFryerStateChangedEvent?.Invoke(this, EventArgs.Empty);
        }
        private void StartTimingMinigame()
        {
            MoveUI(-1);
        }
        private void EndTimingMinigame()
        {
            MoveUI(1);
        }
        private void MoveUI(int direction)
        {
            if(direction == -1)
            {
                mesh.objectToDraw.position = defaultMeshPosition;
            }
            if (direction == -1||(direction == 1&& mesh.objectToDraw.position.Y < defaultMeshPosition.Y))
            {
                mesh.objectToDraw.AddEffect(new Move(new Vector2(0, direction), .25f, mesh.objectToDraw, 40, goBackToOriginalState: false));
            }
            if (isActive)
            {
                timingMinigameBackdrop.SetActive(!timingMinigameBackdrop.isActive);
                timingMinigameHitArea.SetActive(timingMinigameBackdrop.isActive);
                minigameCursor.SetActive(!minigameCursor.isActive);
            }
        }
        public override IActive SetActive(bool active)
        {

            OnFryerStateChangedEvent?.Invoke(this, EventArgs.Empty);
            fryingProgress.SetActive(active);
            mesh.SetActive(active);
            inventoryBar.SetActive(active);
            timingMinigameBackdrop.SetActive(!active ? false : fryingStage == FryingStage.Frying ? true : false);
            timingMinigameHitArea.SetActive(!active ? false : fryingStage == FryingStage.Frying ? true : false);
            minigameCursor.SetActive(!active ? false : fryingStage == FryingStage.Frying ? true : false);
            return base.SetActive(active);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            inventoryBar.Draw(spriteBatch);
            base.Draw(spriteBatch);
        }
        public override void Update(GameTime gameTime)
        {
            inventoryBar.Update(gameTime);

            switch (fryingStage)
            {
                case FryingStage.Frying:
                    fryingProgress.DecreaseValue((float)gameTime.ElapsedGameTime.TotalSeconds);
                    fryingProgress.SetPosition(mesh.objectToDraw.position+progressBarRelativePos);
                    UpdateCursor(gameTime);
                    if (fryingProgress.GetValue() <= 0) { OnBurningStartEvent?.Invoke(this, EventArgs.Empty); }
                    break;
                case FryingStage.Burning:
                    fryingProgress.SetPosition(mesh.objectToDraw.position + progressBarRelativePos);
                    fryingProgress.DecreaseValue((float)gameTime.ElapsedGameTime.TotalSeconds);
                    if (fryingProgress.GetValue() <= 0) { OnFryingEndEvent?.Invoke(this, EventArgs.Empty);AudioManager.PlayCue("frying_failed"); }
                    break;
                default:
                    break;
            }

            base.Update(gameTime);
        }
        private int direction = 1;
        private void CalculateNewHitAreaPosition()
        {
            timingMinigameHitArea.position = new Vector2(ReferenceHolder.random.Next((int)(timingMinigameBackdrop.position.X),(int)(timingMinigameBackdrop.position.X+timingMinigameBackdrop.size.X-timingMinigameHitArea.size.X)+1), timingMinigameBackdrop.position.Y);
        }
        private void UpdateCursor(GameTime gameTime)
        {
            minigameCursor.position += new Vector2(direction*cursorSpeed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
            if(minigameCursor.position.X >= timingMinigameBackdrop.size.X + timingMinigameBackdrop.position.X) { direction = -1; }
            else if (minigameCursor.position.X <= timingMinigameBackdrop.position.X) { direction = 1; }
        }
        public int GetCurrentItemBeingFried() => fryingStage == FryingStage.None?-1: frierInventory.inventory.First().ID;
        public float GetCurrentFryingProgress() => fryingProgress.GetValue();

        private void OnSaveFileLoaded(Object o,SaveFileEventArgs e)
        {
            if(e.saveFile.fryerContent == -1) { return; }
            fryingProgress.SetValue( e.saveFile.fryingTimeRemaining);
            if (e.saveFile.fryingStage == FryingStage.Frying)
            {
                StartFryingProcess();
                frierInventory.AddItem(e.saveFile.fryerContent);
            }else if(e.saveFile.fryingStage == FryingStage.Burning)
            {
                //don't load the burning timer, it would be extremely annoying to load into the game and immediately lose the current item being fried
                OnBurningStartEvent?.Invoke(this, EventArgs.Empty);
                frierInventory.AddItem(e.saveFile.fryerContent);
            }

        }
    }
}

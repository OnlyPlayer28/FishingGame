using Core;
using Core.Components;
using Core.Debug;
using Core.InventoryManagement;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.Minigames;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Fishing.Scripts.UI
{
    enum CuttingBoardScreenMenu
    {
        SlicingMenu,
        CraftingMenu
    }
    public class CuttingBoardScreen : IMenu
    {
        private Image cuttingBoardSprite;
        private Button slicingMinigameButton;
        private Button craftingMinigameButton;
        private Text currentMenuText;
        private Text tutorialText;
        private Image backdropDark;
        private Button getCraftingGuideButton;
        private CraftingGuideScreen craftingGuide;

        private SlicingMinigame slicingMinigame;
        private CraftingMinigame craftingMinigame;

        private CuttingBoardScreenMenu currentMenu;
        public CuttingBoardScreen(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            slicingMinigame =new SlicingMinigame(position, size, layer, canvas, name);
            craftingMinigame= new CraftingMinigame(position,size, layer, canvas, name);

            cuttingBoardSprite = new Image(new Rect(position, size, ReferenceHolder.DarkGray,ReferenceHolder.LightGray, layer), false,false);
            slicingMinigameButton = new Button(new Sprite(new Vector2(position.X + cuttingBoardSprite.size.X, position.Y + (cuttingBoardSprite.size.Y / 2) - 3), new Rectangle(122, 69, 6, 6), "ART/UI/UI", "slicingMinigame", layer: layer), false, "click");
            craftingMinigameButton = new Button(new Sprite(new Vector2(position.X + cuttingBoardSprite.size.X,6+ position.Y + (cuttingBoardSprite.size.Y / 2) - 3), new Rectangle(122, 75, 6, 6), "ART/UI/UI", "craftingMinigame", layer: layer), false, "click");
            getCraftingGuideButton = new Button(new Sprite(this.position+new Vector2(this.size.X-6, 2), new Rectangle(5, 44, 4, 7), "Art/UI/UI", layer: layer-.0001f,name:"craftingGuide").SetScale(.5f),false,"click");
            currentMenuText = new Text(position + new Vector2(size.X / 4, 1), Game1.GetLocalizedText("CuttingBoardScreen_CuttingBoard"),Color.White,Game1.Font_Big,layer:layer-.0001f);
            backdropDark = new Image(new Rect(Vector2.Zero, new Vector2(128), Color.Black * .8f, true, Layer.Overlay - .0001f), isActive: false, ignoreMouseInput: true);
            craftingGuide = new CraftingGuideScreen(position+new Vector2(10,10), 50, 5, layer-.001f, canvas, new List<Crafting.CraftingRecipe>(),6);
            tutorialText = new Text(new Vector2(0,this.position.Y-7),Game1.GetLocalizedText("TutorialSlicingMinigame"),Color.White,Game1.Font_Big,layer:currentMenuText.layer);

            canvas.AddElement("CuttingBoardMenu", cuttingBoardSprite, backdropDark);
            canvas.AddElement("CuttingBoardMenu", slicingMinigameButton, craftingMinigameButton, getCraftingGuideButton);
            canvas.AddElement("CuttingBoardMenu", currentMenuText,tutorialText);

            canvas.AddUIELement(craftingGuide);

            LoadContent(Game1.contentManager);

            slicingMinigameButton.OnButtonClickEvent += OnButtonClick;
            craftingMinigameButton.OnButtonClickEvent += OnButtonClick;
            getCraftingGuideButton.OnButtonClickEvent+= OnButtonClick;
        }
        public override IActive SetActive(bool active)
        {
            canvas.SetGroupElementsActive("CuttingBoardMenu", active);
            if(active)tutorialText.SetActive(Game1.player.isTutorialEnabled);
            craftingGuide.SetActive(false);
            craftingMinigame.SetActive(false);
            slicingMinigame.SetActive(active);
            return base.SetActive(active);
        }
        private void OnButtonClick(Object o,ButtonEventArgs e)
        {
            switch (e.buttonRef.name)
            {
                case "slicingMinigame":
                    slicingMinigame.SetActive(true);
                    craftingMinigame.SetActive(false);
                    currentMenuText.text = Game1.GetLocalizedText("CuttingBoardScreen_CuttingBoard");
                    currentMenu = CuttingBoardScreenMenu.SlicingMenu;
                    ResetGuide(false, true);
                    break;
                case "craftingMinigame":
                    slicingMinigame.SetActive(false);
                    craftingMinigame.SetActive(true);
                    currentMenuText.text = Game1.GetLocalizedText("CuttingBoardScreen_Crafting");
                    currentMenu = CuttingBoardScreenMenu.CraftingMenu;
                    ResetGuide(false,true);
                    break;
                case "craftingGuide":
                    ResetGuide(!craftingGuide.isActive,true);

                    break;
                default:
                    break;
            }
            tutorialText.text = currentMenu == CuttingBoardScreenMenu.SlicingMenu ? Game1.GetLocalizedText("TutorialSlicingMinigame") : Game1.GetLocalizedText("TutorialCraftingMinigame");
        } 
        private void ResetGuide(bool active, bool shouldChangeRecipes)
        {
            if (shouldChangeRecipes)
            {
                craftingGuide.SetNewCraftingRecipes(currentMenu == CuttingBoardScreenMenu.SlicingMenu ? slicingMinigame.GetCraftingRecipes() : craftingMinigame.GetCraftingRecipes());
            }
            craftingGuide.SetActive(active);
        }
        public override void Update(GameTime gameTime)
        {
            slicingMinigame.Update(gameTime);
            craftingMinigame.Update(gameTime);
            base.Update(gameTime);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            slicingMinigame.Draw(spriteBatch);
            craftingMinigame.Draw(spriteBatch);
            base.Draw(spriteBatch);
        }
        public override void LoadContent(ContentManager contentManager)
        {
            slicingMinigame.LoadContent(contentManager);
            craftingMinigame.LoadContent(contentManager);
            craftingGuide.LoadContent(contentManager);
            base.LoadContent(contentManager);
        }

        public List<InventoryItemHolder> GetCraftingAreaInventoryContent()=>craftingMinigame.craftingAreaInventory.inventory;
    }
}

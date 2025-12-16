using Core;
using Core.Components;
using Core.Debug;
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
            slicingMinigameButton = new Button(Helper.GetRectFromVector2(new Vector2(position.X+cuttingBoardSprite.size.X,position.Y+ (cuttingBoardSprite.size.Y / 2)-3), new Vector2(6)),Color.Red,Color.White, layer, "slicingMinigame", false, "click");
            craftingMinigameButton = new Button(Helper.GetRectFromVector2(new Vector2(position.X+ cuttingBoardSprite.size.X, position.Y+(cuttingBoardSprite.size.Y / 2) +3), new Vector2(6)), Color.Red, Color.White, layer, "craftingMinigame", false, "click");
            getCraftingGuideButton = new Button(new Sprite(this.position+new Vector2(this.size.X-6, 2), new Rectangle(5, 44, 4, 7), "Art/UI/UI", layer: layer-.0001f,name:"craftingGuide").SetScale(.5f),false,"click");
            currentMenuText = new Text(position + new Vector2(size.X / 4, 1), Game1.GetLocalizedText("CuttingBoardScreen_CuttingBoard"),Color.White,Game1.Font_Big,layer:layer-.0001f);
            backdropDark = new Image(new Rect(Vector2.Zero, new Vector2(128), Color.Black * .5f, true, Layer.Overlay - .0001f), isActive: false, ignoreMouseInput: true);
            craftingGuide = new CraftingGuideScreen(position+new Vector2(10,10), 50, 5, layer-.001f, canvas, new List<Crafting.CraftingRecipe>(),6);


            canvas.AddUIELement(cuttingBoardSprite);
            canvas.AddClickableElement(slicingMinigameButton);
            canvas.AddClickableElement(craftingMinigameButton);
            canvas.AddTextElement(currentMenuText);
            canvas.AddClickableElement(getCraftingGuideButton);
            canvas.AddUIELement(backdropDark);
            canvas.AddUIELement(craftingGuide);

            LoadContent(Game1.contentManager);

            slicingMinigameButton.OnButtonClickEvent += OnButtonClick;
            craftingMinigameButton.OnButtonClickEvent += OnButtonClick;
            getCraftingGuideButton.OnButtonClickEvent+= OnButtonClick;
        }
        public override IActive SetActive(bool active)
        {
            cuttingBoardSprite.SetActive(active);
            slicingMinigameButton.SetActive(active);
            craftingMinigameButton.SetActive(active);
            slicingMinigame.SetActive(active);
            craftingMinigame.SetActive(false);
            currentMenuText.SetActive(active);
            backdropDark.SetActive(active);
            getCraftingGuideButton.SetActive(active);
            craftingGuide.SetActive(false);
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
    }
}

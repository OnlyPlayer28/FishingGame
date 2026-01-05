using Core;
using Core.Audio;
using Core.Components;
using Core.Debug;
using Core.InventoryManagement;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.SaveSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI
{
    public class InventoryScreen : IMenu
    {
        private Image background;
        private ArrowButtons pageButtons;
        private Text itemNameText; 
        private Text itemDescriptionText;
        private List<Button> itemButtons;
        private Image dividerLine;
        private Image backdropDark;
        private Image currentItemIcon;
        private Image itemNameTextBackdrop;

        private int maxWidthOfARow = 13*5;
        private int horizontalSpacing=2;
        private int verticalSpacing = 2;
        private Vector2 buttonsStartposition = new Vector2(32,4);
        private int currentPage=0;
        private int lastPage;

        private bool shouldRedrawnUI = false;

        public InventoryScreen(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {

            itemButtons = new List<Button>();
            background = new Image(new Rect(this.position-new Vector2(2,0) , this.size+new Vector2(3,2), new Color(173, 119, 87), true, layer + .0005f).SetFillColor(new Color(96,44,44)),isActive:false);
            pageButtons = new ArrowButtons(position + new Vector2(110, 4), 50, new Sprite(Vector2.Zero, new Rectangle(61, 29, 5, 4), "Art/UI/UI", layer:0), false, canvas, "click",isVertical:true);
            itemDescriptionText = new Text(position + new Vector2(0, 36), Game1.GetLocalizedText("InventoryScreenItemInfo",new string[] {"000","000"}), Color.Wheat, Game1.Font_Small, layer: layer - .0001f);
            itemNameText = new Text(position + new Vector2(35, -8), "", Color.Wheat, Game1.Font_Small, layer: layer - .0001f);
            dividerLine = new Image(new Line(this.position + new Vector2(29, 1), new Vector2(1, 64), new Color(122, 72, 65), layer - .0001f),isActive:false);
            backdropDark = new Image(new Rect(Vector2.Zero, new Vector2(128), Color.Black * .7f, true, Layer.Overlay-.0001f),isActive:false,ignoreMouseInput:true);
            currentItemIcon = new Image(new Sprite(this.position + new Vector2(2, 5), new Rectangle(0, 0, 0, 0), "Art/UI/UI", "", this.layer - .0001f), true, false);
            itemNameTextBackdrop = new Image(new Line(itemNameText.GetWorldPosition()+new Vector2(0,2), new Vector2(66, 5), new Color(96,44,44), layer), false, false);

            pageButtons.SetMinAndMaxValues(0,1).SetloopingValue(false);
            pageButtons.SetValue(0);

            canvas.AddUIELement(pageButtons);
            canvas.AddTextElement(itemDescriptionText);
            canvas.AddTextElement(itemNameText);
            canvas.AddUIELement(dividerLine);
            canvas.AddUIELement(backdropDark);
            canvas.AddUIELement(currentItemIcon);
            canvas.AddUIELement(background);
            canvas.AddUIELement(itemNameTextBackdrop);

            Game1.player.inventory.OnInventoryModifyEvent += InventoryModified;
            pageButtons.OnValueChangedEvent += OnPageButtonsCLicked;
            SaveManager.OnSaveFileLoadedEvent += OnSaveFileLoaded;
        }

        public override void LoadContent(ContentManager contentManager)
        {
            base.LoadContent(contentManager);
        }
        private void SetCurrentPageActive(bool active)
        {
            int maxIndex = ((currentPage * 5) + (4*5))-1;
            int relativeRow = 0;
            for (int i = 0; i < itemButtons.Count; i++)
            {

                    if (lastPage < currentPage)
                    {
                        itemButtons[i].AddPosition(new Vector2(0, -15));
                    }
                    else if (lastPage > currentPage)
                    {
                        itemButtons[i].AddPosition(new Vector2(0, 15));
                    }


                if (i >= currentPage * 5 && i <= maxIndex)
                {
                    itemButtons[i].SetActive(active);
                    if (i == (currentPage * 5) + (relativeRow * 5))
                    {
                        relativeRow++;
                    }
                }
                else
                {
                    itemButtons[i].SetActive(false);
                }
            }
        }
        public override IActive SetActive(bool active)
        {
            if (active && shouldRedrawnUI)
            {
                RedrawUI();
                shouldRedrawnUI = false;
            }
            if (!active) { lastPage = currentPage; }
            backdropDark.SetActive(active);
            pageButtons.SetActive(active);
            background.SetActive(active);
            itemDescriptionText.SetActive(active);
            itemNameText.SetActive(active);
            itemNameTextBackdrop.SetActive(active);
            SetCurrentPageActive(active);
            dividerLine.SetActive(active);
            currentItemIcon.SetActive(active);
            return base.SetActive(active);
        }
        private void OnPageButtonsCLicked(Object o,ArrowButtonsEventArgs e)
        {
            lastPage = currentPage;
            currentPage = (int)e.value;
            SetCurrentPageActive(true);
        }
        private void InventoryModified(Object o,InventoryEventArgs e)
        {
            if (e.totalItemAmount != 0&& e.decreasedItemAmount)
            {
                if (isActive)
                {
                    shouldRedrawnUI = false;
                    ModifyExistingItemAmount(e.ID, e.totalItemAmount);
                    if (currentItemIcon.name == e.ID.ToString())
                        SetExpandedInfo(e.ID);
                }
                else
                {
                    shouldRedrawnUI = true;
                }
            }
            else
            {
                if (isActive)
                {
                    shouldRedrawnUI = false;
                    RedrawUI();
                }
                else
                {
                    shouldRedrawnUI = true;
                }
            }
        }
        private void RedrawUI()
        {
            ClearCurrentUI();
            int row = 0;
            int relativeIndex = 0;
            foreach (var item in Game1.player.inventory.inventory)
            {
                Vector2 posOffset = new Vector2((13+horizontalSpacing) * relativeIndex, 13 *row);
                Sprite @object = new Sprite(Game1.GetItem(item.ID).sprite);
                @object.scale = Helper.FitSizeIntoBounds(@object.size, new Vector2(10)).X;
                itemButtons.Add(new Button(new Rectangle((int)this.position.X + (int)buttonsStartposition.X + (int)posOffset.X, (int)this.position.Y + (int)buttonsStartposition.Y + (int)posOffset.Y + (row) * verticalSpacing, 13, 13), new Color(173, 119, 87), new Color(122, 72, 65), this.layer - .0001f, "invs" + item.ID.ToString(), isActive, "click").SetButtonText(item.amount.ToString(), Color.White, Game1.Font_Big, "invs" + item.ID).ModifyButonTextPosition(new Vector2(7, 5)));
                itemButtons.Last().SetButtonIcon(@object, Game1.contentManager, Vector2.One * 2);
                itemButtons.Last().onButtonClickAction = () => { SetExpandedInfo(item.ID); };
                canvas.AddClickableElement(itemButtons.Last());
                SetCurrentPageActive(isActive);
                relativeIndex++;
                if(relativeIndex >= 5)
                {
                    relativeIndex = 0;
                    row++;
                }
            }
            pageButtons.SetMinAndMaxValues(0, (int)Math.Round((double)(itemButtons.Count / 5), MidpointRounding.AwayFromZero));
            SetCurrentPageActive(true);
        }
        private void ClearCurrentUI()
        {
            foreach (var item in itemButtons)
            {
                canvas.RemoveElement(item);
            }
            itemButtons.Clear();
        }
        private void ModifyExistingItemAmount(int ID,int currentAmount)
        {
            (canvas.clickableUI.Where(p=>(p as Button).name == "invs"+ID.ToString()).FirstOrDefault() as Button).buttonText.text = currentAmount.ToString();
        }
        private void SetExpandedInfo(int ID)
        {
            itemNameText.text = Game1.GetLocalizedText(ID.ToString());
            itemDescriptionText.text = Game1.GetLocalizedText("InventoryScreenItemInfo", new string[] {Game1.player.inventory.GetItem(ID).amount.ToString(), (Game1.GetItem(ID) as ISellable).price.ToString()});
            SetExpandedInfoIcon(ID);
        }
        private void SetExpandedInfoIcon(int ID)
        {
            if(currentItemIcon.name == ID.ToString()) { return; }

            Sprite @object = new Sprite(Game1.GetItem(ID).sprite);
            currentItemIcon.SetObjectToDraw(@object.SetScale(Helper.FitSizeIntoBounds(@object.size, new Vector2(24)).X).setPosition(this.position+new Vector2(14,17)).SetOrigin(Origin.Center));
            currentItemIcon.LoadContent(Game1.contentManager);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (!isActive) { return; }

            background.Draw(spriteBatch);

            base.Draw(spriteBatch);
        }
        public override void Update(GameTime gameTime)
        {
            if (!isActive) { return; }
            
            base.Update(gameTime);
        }
        private void OnSaveFileLoaded(Object o,SaveFileEventArgs e)
        {

            currentPage = 0;
        }
    }
}

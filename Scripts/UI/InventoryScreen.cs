using Core;
using Core.Audio;
using Core.Components;
using Core.Debug;
using Core.InventoryManagement;
using Core.UI;
using Core.UI.Elements;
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
    public class RowInfo
    {
        public List<int> rowIDs;
        public int rowWidth;
        public RowInfo()
        {
            rowIDs = new List<int>();
            rowWidth = 0;
        }
        public RowInfo(int rowWidth,int ID)
        {
            rowIDs = new List<int>();
            AddItem(ID, rowWidth );
        }
        public void AddItem(int ID,int width)
        {
            this.rowIDs.Add(ID);
            if (rowIDs.Count > 1)
            {
                this.rowWidth += width;
                rowWidth += 2;
            }

        }
        public void RemoveItem(int ID, int width)
        {
            this.rowIDs.Remove(ID);
            if (rowIDs.Count > 1)
            {
                this.rowWidth -= width;
                rowWidth -= 2;
            }
        }
        public bool IsEmpty() => rowWidth == 0||rowIDs.Count == 0;
        public override string ToString()
        {
            string @object = "";
            for (int i = 0; i < rowIDs.Count; i++)
            {
                if(i > 0) { @object += (", " + rowIDs[i]); }
                else {  @object += rowIDs[i]; }
            }
            return @object;
        }
    }
    public  class ItemTable
    {
        public List<RowInfo> rows { get; private set; }
        private int maxRowWidth;
        public ItemTable(int maxRowWidth)
        {
            rows = new List<RowInfo>();
            this.maxRowWidth=maxRowWidth;
        }
        private int GetTotalItemCount()=>rows.Sum(p=>p.rowIDs.Count);
        private void FindIndexOfFirstRowWithSpace(int itemWidth,out int? index)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i].rowWidth+itemWidth<= maxRowWidth) { index = i;return;}
            }
            index = null;
        }
        public int FindIndexOfRowWithID(int ID)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i].rowIDs.Contains(ID)) { return i; }
            }
            return -1;
        }
        //all of this works assuming the item(button) is square
        public void AddID(int itemWidth,int ID,out Vector2 relativePosition,out bool addedNewItem,out int itemRow)
        {
            if(rows.Count == 0) { relativePosition = Vector2.Zero; rows.Add(new RowInfo(itemWidth, ID)); addedNewItem = true;itemRow = 0; return; }

            if(FindIndexOfRowWithID(ID)!= -1) { relativePosition = Vector2.Zero; addedNewItem =false;itemRow = 0; return; }
            int? rowIndexFound = null;
            FindIndexOfFirstRowWithSpace(itemWidth, out rowIndexFound);
            if (rowIndexFound != null)
            {
                rows[rowIndexFound.Value].AddItem(ID, itemWidth);
                relativePosition = new Vector2(rows[rowIndexFound.Value].rowWidth,rowIndexFound.Value * itemWidth);
                itemRow = rowIndexFound.Value;
            }
            else
            {
                rows.Add(new RowInfo(itemWidth, ID));
                relativePosition = new Vector2(0,( rows.Count-1)*itemWidth);
                itemRow = rows.Count() - 1;
            }
            addedNewItem = true;
        }
        public void RemoveID(int ID,int itemWidth,out int indexOfRemovedItem,out int indexOfRowWithRemovedItem) 
        {
            int rowIndexWithItemID = FindIndexOfRowWithID(ID);
            indexOfRemovedItem = rows[rowIndexWithItemID].rowIDs.IndexOf(ID);
            rows[rowIndexWithItemID].RemoveItem(ID, itemWidth);
            if (rows[rowIndexWithItemID].IsEmpty()) { rows[rowIndexWithItemID].rowWidth = 0; rows.RemoveAt(rowIndexWithItemID); }
            indexOfRowWithRemovedItem = rowIndexWithItemID;

            ReArrangeRows(indexOfRowWithRemovedItem);
        }
        private void ReArrangeRows(int indexOfModifiedRow)
        {
            for (int i = indexOfModifiedRow+1; i < rows.Count(); i++)
            {
                try
                {
                    rows[i - 1].AddItem(rows[i].rowIDs.First(), 13);
                    rows[i].RemoveItem(rows[i].rowIDs.First(), 13);
                }catch (Exception ) { }
            }
        }

        public override string ToString()
        {
            return "total count is: " + GetTotalItemCount();
        }
        
    }
    public class InventoryScreen : IMenu
    {
        private ItemTable itemIDTable;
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


        public InventoryScreen(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            itemIDTable = new ItemTable(maxWidthOfARow);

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
            if (e.decreasedItemAmount)
            {
                if(e.totalItemAmount<=0)
                    RemoveItem(e.ID);
            }
            else
            {
                AddNewItem(e.ID,e.totalItemAmount);
            }
        }
        private void AddNewItem(int ID,int totalItemAmount)
        {
            
            itemIDTable.AddID(13, ID,out Vector2 posOffset, out bool shouldAddNewIcon,out int itemRow);
            if(posOffset.X < 0) { System.Diagnostics.Debug.WriteLine("sjdaaaaaaaaaaaaaaaaaaad"); }
            pageButtons.SetMinAndMaxValues(0, itemIDTable.rows.Count-1);
            if (shouldAddNewIcon)
            {
                Sprite @object = new Sprite(Game1.GetItem(ID).sprite);
                @object.scale = Helper.FitSizeIntoBounds(@object.size, new Vector2(10)).X;
                itemButtons.Add(new Button(new Rectangle((int)this.position.X + (int)buttonsStartposition.X + (int)posOffset.X, (int)this.position.Y + (int)buttonsStartposition.Y + (int)posOffset.Y+(itemRow)*verticalSpacing, 13, 13), new Color(173, 119, 87), new Color(122, 72, 65), this.layer - .0001f, "invs" + ID.ToString(), isActive, "click").SetButtonText(totalItemAmount.ToString(),Color.White,Game1.Font_Big,"invs"+ID).ModifyButonTextPosition(new Vector2(7,5)));
                itemButtons.Last().SetButtonIcon(@object, Game1.contentManager, Vector2.One * 2);
                itemButtons.Last().onButtonClickAction = () => { SetExpandedInfo(ID); };
                canvas.AddClickableElement(itemButtons.Last());
                SetCurrentPageActive(isActive);
            }
            else
            {
                ModifyExistingItemAmount(ID, totalItemAmount);
                if(currentItemIcon.name == ID.ToString())
                    SetExpandedInfo(ID);
            }
        }
        private void RemoveItem(int ID)
        {
            Sprite @object = new Sprite(Game1.GetItem(ID).sprite);
            itemIDTable.RemoveID(ID,13, out int indexOfRemovedItem,out int rowIndex);
            Button buttonToRemove = itemButtons.First(p => p.name == "invs" + ID.ToString());
            canvas.RemoveElement(buttonToRemove);
            itemButtons.Remove(buttonToRemove);

            pageButtons.SetMinAndMaxValues(0, itemIDTable.rows.Count - 1);
            int relativeRow = 0;

            for (int i = (5 * rowIndex) + indexOfRemovedItem; i < itemButtons.Count; i++)
            {
                itemButtons[i].AddPosition(new Vector2(-13, 0));
                itemButtons[i].AddPosition(new Vector2(-horizontalSpacing, 0));
                if (itemButtons[i].position.X < this.position.X+buttonsStartposition.X)
                {
                    itemButtons[i].AddPosition(new Vector2(maxWidthOfARow+(5*horizontalSpacing), -13-verticalSpacing));
                    relativeRow++;
                }
            }
            SetCurrentPageActive(isActive);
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
    }
}

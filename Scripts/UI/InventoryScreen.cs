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
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI
{
    public class Row : IComponent,IActive
    {
        public List<Sprite> items { get; private set; }
        private List<Text> itemAmounts;

        private int currentWidthOfRow;
        private int maxWidthOfRow;
        public Vector2 rowPosition { get;private set; }
        public int tallestSpriteHeight { get; private set; }
        public bool isActive { get ; set ; }

        private int horizontalSpacing;
        private Canvas canvas;
        private Text displayItemNameReferenceText;
        public int page { get; private set; }
        public Row(int maxWidthOfRow,Vector2 position, int page,int horizontalSpacing, Canvas canvas,Text itemNameRef)
        {
            this.maxWidthOfRow = maxWidthOfRow;
            itemAmounts = new List<Text>();
            this.rowPosition = position;
            items = new List<Sprite>();
            this.horizontalSpacing = horizontalSpacing;
            this.canvas = canvas;
            displayItemNameReferenceText = itemNameRef;
            this.page = page;
        }
        public Row(int maxWidthOfRow,Vector2 position)
        {
            this.maxWidthOfRow = maxWidthOfRow;
            this.rowPosition = position;
        }
        public bool HasItemWithID(int ID) => items.Any(p => p.name == ID.ToString());
        public bool CanAddItem(int widthOfItemToAdd)=> widthOfItemToAdd+currentWidthOfRow<=maxWidthOfRow;
        public void AddItemToRow(Sprite itemToAdd,float layer)
        {
            if (CanAddItem((int)itemToAdd.size.X))
            {
                itemToAdd.layer = layer;
                items.Add(itemToAdd);

                if (itemToAdd.size.Y > tallestSpriteHeight) { tallestSpriteHeight = (int)itemToAdd.size.Y; }

                itemToAdd.setPosition(rowPosition + new Vector2(currentWidthOfRow, 0));
                currentWidthOfRow += (int)itemToAdd.size.X+horizontalSpacing;
                Text text = new Text(itemToAdd.position-Vector2.One, "", Color.White, Game1.Font_24, "item_" + itemToAdd.name, itemToAdd.layer - .0001f,isActive : isActive?true:false);
                
                itemAmounts.Add(text);
                canvas.AddTextElement(text);
                itemToAdd.LoadContent(Game1.contentManager);
            }
        }
        public void SetPageNumber(int page)=>this.page=page;
        public void RemoveItemFromRow(int ID)
        {
            Sprite @object = items.Where(p => p.name == ID.ToString()).FirstOrDefault();
            int indexOfRemovedItem = items.IndexOf(@object);

            itemAmounts.Remove(itemAmounts.Where(p => p.name == "item_" + @object.name).FirstOrDefault());
            canvas.RemoveElement(canvas.textElements.Where(p => p.name == "item_" + @object.name).FirstOrDefault());
            currentWidthOfRow -=( (int)@object.size.X+horizontalSpacing);
            items.Remove(@object);

            for (int i = indexOfRemovedItem; i < items.Count()-indexOfRemovedItem; i++)
            {
                items[i].position -= new Vector2(@object.size.X+horizontalSpacing, 0);
                itemAmounts[i].setPosition(itemAmounts[i].GetWorldPosition() - new Vector2(@object.size.X+horizontalSpacing, 0));

            }
        }
        public  void LoadContent(ContentManager contentManager)
        {
        }
        public bool IsEmpty()=>items.Count()==0;
        public void MoveRow(Vector2 newRowPosition)
        {
            for (int i = 0; i < items.Count; i++)
            {
                items[i].position -= rowPosition;
                items[i].position += newRowPosition;
                itemAmounts[i].setPosition(itemAmounts[i].GetWorldPosition() - rowPosition);
                itemAmounts[i].setPosition(itemAmounts[i].GetWorldPosition() + newRowPosition);
            }
            rowPosition = newRowPosition;
        }
        public void Update(GameTime gameTime)
        {
            if (!isActive) return;
            foreach (var item in items)
            {
                if (displayItemNameReferenceText.name!=item.name&& item.GetCollisionRect().Intersects(InputManager.GetMouseRect()))
                {
                    
                    displayItemNameReferenceText.text= Game1.GetLocalizedText(item.name);
                    displayItemNameReferenceText.name = item.name;
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if(!isActive) return;
            items.ForEach(p=>p.Draw(spriteBatch));
        }

        public IActive SetActive(bool active)
        {
            this.isActive = active;
            itemAmounts.ForEach(p => p.SetActive(active));
            items.ForEach(p=>p.SetActive(active));
            return this;
        }
        public Vector2 GetPositionWithtallestSpriteHeight() => new Vector2(rowPosition.X, rowPosition.Y + tallestSpriteHeight);
    }
    public class InventoryScreen : IMenu
    {
        private List<int> itemIDsStored;
        private List<Row> rows;
        private Rect background;
        private ArrowButtons pageButtons;
        private Text itemNameText; 
        private Text pageText; 

        private int maxWidthOfARow = 18;
        private int horizontalSpacing=2;
        private int pageYThreshold;
        private int highestPageNumber=1;

        public InventoryScreen(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            maxWidthOfARow = (int)this.size.X - 10;
            itemIDsStored = new List<int>();
            rows = new List<Row>();


            background = new Rect(this.position-new Vector2(2,0) , this.size+new Vector2(3,2), Helper.HexToRgb("#542424"), true, layer + .0005f).SetFillColor(Helper.HexToRgb("#6e3b34"));
            pageButtons = new ArrowButtons(position + new Vector2(18, size.Y - 10), 50, new Sprite(Vector2.Zero, new Rectangle(24, 37, 3, 5), "Art/UI/UI", layer: layer - .0001f), false, canvas, "click",color:ReferenceHolder.DarkBrown);
            pageText = new Text(pageButtons.position + new Vector2(14, -2), Game1.GetLocalizedText("InventoryScreenPage", "1", "10" ), Color.Wheat, Game1.Font_24, layer: layer - .0001f);
            itemNameText = new Text(pageButtons.position + new Vector2(0, -8), "", Color.Wheat, Game1.Font_24, layer: layer - .0001f);
            pageYThreshold = (int)itemNameText.GetWorldPosition().Y - 1;
            pageButtons.SetMinAndMaxValues(1,1).SetloopingValue(true);
            pageButtons.SetValue(1);

            canvas.AddUIELement(pageButtons);
            canvas.AddTextElement(pageText);
            canvas.AddTextElement(itemNameText);

            Game1.player.inventory.OnInventoryModifyEvent += InventoryModified;
            pageButtons.OnValueChangedEvent += OnPageButtonsCLicked;
            AddNewRow();
        }

        public override void LoadContent(ContentManager contentManager)
        {
            base.LoadContent(contentManager);
        }

        public override IActive SetActive(bool active)
        {
            pageButtons.SetActive(active);
            background.SetActive(active);
            pageText.SetActive(active);
            SetActiveCurrentPage(active);
            itemNameText.SetActive(active);
            return base.SetActive(active);
        }
        private void SetActiveCurrentPage(bool active)
        {
            foreach (var row in rows)
            {
                if (row.page > pageButtons.value) { break; }
                else
                {
                    if(row.page == pageButtons.value) 
                    {
                        row.SetActive(active);
                    }
                }
            }
        }
        private bool IsStoringItemWithID(int ID)=>itemIDsStored.Contains(ID);
        private void AddNewRow()
        {
            Row lastRow = rows.Count() == 0? new Row(maxWidthOfARow, this.position+Vector2.One):rows.FindAll(p=>p.page == highestPageNumber).Last();
            rows.Add(new Row(maxWidthOfARow,lastRow.rowPosition+new Vector2(0,lastRow.tallestSpriteHeight),highestPageNumber,horizontalSpacing,canvas,itemNameText));
        }
        private void MoveRowToNewPage(Row rowToMove)
        {
            if(rows.Any(p=>p.page> rowToMove.page))
            {
                rowToMove.SetPageNumber(highestPageNumber);
                Row lastRowOnPage = rows.FindAll(p => p.page == highestPageNumber).Last();
                rowToMove.MoveRow(lastRowOnPage.GetPositionWithtallestSpriteHeight());
            }
            else
            {
                highestPageNumber++;
                pageButtons.SetMinAndMaxValues(1, highestPageNumber);
                rowToMove.SetPageNumber(highestPageNumber);
                rowToMove.MoveRow(position + Vector2.One);
            }
            //
        }
        /// <summary>
        /// Forcefuly moves a row to desired page.
        /// </summary>
        private void MoveRowToNewPage(Row rowToMove,int page)
        {
            Row lastRowOnPage = rows.Last(p => p.page == page);
            //if()
            rowToMove.SetPageNumber(page);

            rowToMove.MoveRow(lastRowOnPage.GetPositionWithtallestSpriteHeight());
            
        }
        private void OnPageButtonsCLicked(Object o,ArrowButtonsEventArgs e)
        {
            pageText.text = Game1.GetLocalizedText("InventoryScreenPage", new string[] { e.value.ToString(),highestPageNumber.ToString() });
            foreach (var item in rows)
            {
                if(item.page != (int)e.value)
                {
                    item.SetActive(false);
                }
                else
                {
                    item.SetActive(true);
                }
            }
            
        }
        private void InventoryModified(Object o,InventoryEventArgs e)
        {
            if (e.decreasedItemAmount)
            {
                if (e.totalItemAmount > 0)
                {
                    ModifyExistingItemAmount(e.ID,e.totalItemAmount);
                }
                else
                {
                    RemoveItem(e.ID);
                }
                    return;
            }
            if (!e.decreasedItemAmount) 
            {
                if(itemIDsStored.Contains(e.ID))
                {
                    ModifyExistingItemAmount(e.ID,e.totalItemAmount);
                }
                else
                {
                    AddNewItem(e.ID);
                    ModifyExistingItemAmount(e.ID,e.totalItemAmount);
                }
            }
        }
        private void AddNewItem(int ID)
        {
            Sprite @object = Game1.GetItem(ID).sprite.Clone() as Sprite;
            @object.name = ID.ToString();
            itemIDsStored.Add(ID);
            if (rows.Count!=0&&rows.Last().CanAddItem((int)@object.size.X))
            {
                rows.Last().AddItemToRow(@object, layer);
            }
            else
            {
                AddNewRow();
                rows.Last().AddItemToRow(@object, layer);
            }
            if (rows.Last().rowPosition.Y + rows.Last().tallestSpriteHeight > pageYThreshold)
            {
                MoveRowToNewPage(rows.Last());
            }
        }
        private void ModifyExistingItemAmount(int ID,int currentAmount)
        {
            canvas.textElements.Where(p=>p.name == "item_"+ID.ToString()).FirstOrDefault().text = currentAmount.ToString();
        }
        private void RemoveItem(int ID)
        {
            itemIDsStored.Remove(ID);
            foreach (var item in rows.ToList())
            {
                if (item.HasItemWithID(ID)) 
                { 
                    item.RemoveItemFromRow(ID);
                    if (item.IsEmpty()) 
                    {
                        ReArrangePageAfterRowRemoved(item.page,item.tallestSpriteHeight,rows.IndexOf(item));
                        rows.Remove(item); 
                    }
                }
            }
        }
        private void ReArrangePageAfterRowRemoved(int page,int removedRowHeight,int indexOfRemovedRow)
        {
            System.Diagnostics.Debug.WriteLine("re-arranged page to fit.");
            List<Row> remainingRowsOnPage = new List<Row>();
            for (int i = indexOfRemovedRow; i < rows.Count; i++)
            {
                if (rows[i].page > page) { break; }
                else {  remainingRowsOnPage.Add(rows[i]);}
            }
            foreach (var item in remainingRowsOnPage)
            {
                item.MoveRow(item.rowPosition - new Vector2(0,removedRowHeight));
            }

            if(highestPageNumber < page + 1) { return; }
            Row @object = rows.First(p => p.page == page + 1);
            if (@object.tallestSpriteHeight <= removedRowHeight)
            {
                MoveRowToNewPage(@object, page);
                ReArrangePageAfterRowRemoved(page + 1, @object.tallestSpriteHeight, rows.IndexOf(@object));
            }

        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (!isActive) { return; }
            rows.ForEach(p => p.Draw(spriteBatch));
            foreach (var item in rows)
            {

                if(item.page == (int)pageButtons.value) { item.Draw(spriteBatch); }
            }

            background.Draw(spriteBatch);

            base.Draw(spriteBatch);
        }

        public override void Update(GameTime gameTime)
        {
            if (!isActive) { return; }
            foreach (var item in rows)
            {
                if (item.page == (int)pageButtons.value) { item.Update(gameTime); }
            }
            base.Update(gameTime);
        }
    }
}

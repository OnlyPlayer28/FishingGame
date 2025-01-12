using Core.Components;
using Core.InventoryManagement;
using Core.UI;
using Fishing.Core.Components;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.UI.Elements
{
    internal class ItemSelectionBar : IUIElement
    {
        public Vector2 position { get ; set; }
        public Vector2 size { get; set ; }
        public bool ignoreMouseInput { get; set; }
        public bool isActive { get; set; }
        public string name { get; set; }
        public float layer { get; set; }
        private int slotCountPerPage;
        private int slotSpacing;
        private ArrowButtons arrows;
        private List<Button> slots;
        private Sprite slotSprite;
        public Tags acceptedTags { get; private set; }

        private Inventory inventory;
        private List<int> itemIDs;
        private ContentManager content;
        private SpriteFont font;
        public ItemSelectionBar(Vector2 position, string name, float layer, int slotCountPerPage,int slotSpacing, Tags acceptedTags,Inventory inventory, Sprite slotSprite,ContentManager content,SpriteFont font,bool isActive =true)
        {
            itemIDs = new List<int>();
            slots = new List<Button>();
            this.content = content;
            this.slotSprite = slotSprite;
            this.inventory = inventory;
            this.slotCountPerPage = slotCountPerPage;
            this.slotSpacing = slotSpacing;
            this.position = position;
            this.size = new Vector2(slotSprite.size.X*slotCountPerPage+(this.slotSpacing*this.slotCountPerPage), slotSprite.size.Y);
           // this.ignoreMouseInput = ignoreMouseInput;
            this.isActive = isActive;
            this.name = name;
            this.layer = layer;
            this.acceptedTags = acceptedTags;
            this.font = font;

            inventory.OnInventoryModifyEvent += OnInventoryModified;
            arrows.OnValueChangedEvent += OnPageChanged;
        }
        private void OnInventoryModified(Object o,InventoryEventArgs e)
        {

            if(itemIDs.Any(p=>p == e.ID ))
            {
                int indexOfSlot = slots.IndexOf(slots.Where(p => p.name == e.ID.ToString()).First());
                if(e.totalItemAmount> 0)
                {
                    slots[indexOfSlot].buttonText.text = e.totalItemAmount.ToString();
                }
                else
                {
                    itemIDs.Remove(e.ID);
                    slots.Remove(slots.Where(p => p.name == e.ID.ToString()).First());
                    UpdateItemSlotPositions(indexOfSlot);
                }

            }else
            {
                slots.Add(new Button(new Sprite(slotSprite), isActive ? true : false, "click")
                    /*.SetButtonSprite(new Sprite(inventory.GetItem(e.ID).sprite), content)*/   //check if tgis is the icon or button sprite
                    .SetButtonText(e.totalItemAmount.ToString(),Color.White,font)
                    );
                itemIDs.Add(e.ID);
            }

        }
        private void UpdateItemSlotPositions(int startIndex)
        {
            Span<Button> buttonSpan = slots.GetRange(startIndex+1,slots.Count-startIndex+1).ToArray();
            foreach (var item in buttonSpan)
            {
                item.AddPosition(new Vector2(-item.size.X, 0));
                if(item.position.X < position.X)
                {
                    item.SetPosition(new Vector2(position.X + size.X,position.Y));
                }
            }

        }
        private void OnPageChanged(Object o,ArrowButtonsEventArgs e)
        {
            SetCurrentPageActive();
        }
        private void SetCurrentPageActive()
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if(i >= slotCountPerPage*arrows.value&&i < (slotCountPerPage * arrows.value) + slotCountPerPage) { slots[i].SetActive(true); }
                else { slots[i].SetActive(false); }
            }
        }
        public void Draw(SpriteBatch spriteBatch)
        {
        }

        public void LoadContent(ContentManager contentManager)
        {
        }

        public void OnMouseOver(object sender, EventArgs e)
        {
        }

        public IActive SetActive(bool active)
        {
            arrows.SetActive(active);
            if (active)
            {
                SetCurrentPageActive();
            }
            else
            {
                slots.ForEach(p=>p.SetActive(false));
            }
            return this;
        }

        public void Update(GameTime gameTime)
        {
        }
    }
}

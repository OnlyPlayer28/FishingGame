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
    public class ItemSelectionBarEventArgs : EventArgs
    {
        public int ID;
    }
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

        private Canvas canvas;
        public EventHandler<ItemSelectionBarEventArgs> OnSelectionMadeEvent { get; set; }
        public ItemSelectionBar(Vector2 position, string name, float layer, int slotCountPerPage,int slotSpacing, Tags acceptedTags,Inventory inventory, Sprite slotSprite,ContentManager content,SpriteFont font,Canvas canvas,/*Sprite arrowsSprite,*/bool isActive =true)
        {
            System.Diagnostics.Debug.WriteLine("created a new bar");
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
            this.canvas = canvas;

            this.arrows = new ArrowButtons(position+new Vector2(-10,slotSprite.size.Y/4), (int)((slotSprite.size.X+slotSpacing)*slotCountPerPage), new Sprite(Vector2.Zero, new Rectangle(47, 17, 9, 9), "Art/UI/UI", "", layer),false,this.canvas,"click","arrows");
            this.canvas.AddUIELement(arrows);
            arrows.SetloopingValue(true);

            SetCurrentPageActive();

            inventory.OnInventoryModifyEvent += OnInventoryModified;
            arrows.OnValueChangedEvent += OnPageChanged;
            
            InputManager.OnKeyboardPressEvent += OnKeyboardPress;
            SetActive(false);
        }
       
        private void OnInventoryModified(Object o,InventoryEventArgs e)
        {
            
            if (e.item.tags.HasTag(this.acceptedTags))
            {

                if (itemIDs.Exists(p => p == e.ID))
                {
                    int indexOfSlot = slots.IndexOf(slots.Where(p => p.name == e.ID.ToString()).First());
                    if (e.totalItemAmount > 0)
                    {
                        slots[indexOfSlot].buttonText.text = e.totalItemAmount.ToString();
                    }
                    else
                    {
                        canvas.clickableUI.Remove(slots[indexOfSlot]);
                        itemIDs.Remove(e.ID);
                        slots.Remove(slots.Where(p => p.name == e.ID.ToString()).First());


                        UpdateItemSlotPositions(indexOfSlot);
                    }

                }
                else
                {
                    itemIDs.Add(e.ID);
                    slots.Add(new Button(new Sprite(slotSprite).setPosition(CalculatePositionForLastButton()),onClickSound: "click",isActive:false)
                        .SetButtonIcon(new Sprite(inventory.GetItem(e.ID).sprite), content, new Vector2(2), true)
                        .SetButtonText(e.totalItemAmount.ToString(), Color.White, font)
                        .SetButtonName(e.ID.ToString())
                        );
                    slots.Last().LoadContent(content);
                    canvas.AddClickableElement(slots.Last());
                    arrows.SetMinAndMaxValues(0, (float)Math.Round((float)((float)itemIDs.Count / (float)slotCountPerPage), MidpointRounding.AwayFromZero));
                    slots.Last().OnButtonClickEvent += OnSlotButtonsClick;
                    if (isActive) { SetActive(true); }
                    else { SetActive(false); }

                }
            }

        }
        private Vector2 CalculatePositionForLastButton()
        {
            Vector2 position = new Vector2();
            position = this.position + new Vector2(((itemIDs.Count-1)-(slotCountPerPage*((itemIDs.Count-1)/slotCountPerPage)))*(slotSprite.size.X+slotSpacing),0);
            return position;
        }
        private void UpdateItemSlotPositions(int startIndex)
        {
            Span<Button> buttonSpan = slots.GetRange(startIndex,slots.Count-startIndex).ToArray();
            foreach (var item in buttonSpan)
            {
                item.AddPosition(new Vector2(-(slotSprite.size.X + slotSpacing), 0));
                if (item.position.X < position.X)
                {
                    item.SetPosition(new Vector2(position.X + (slotCountPerPage - 1) * (slotSprite.size.X + slotSpacing), position.Y));
                }
            }

            SetCurrentPageActive();

        }
        private void OnKeyboardPress(Object o, KeyboardInputEventArgs e)
        {
            if(e.keys.Contains(Microsoft.Xna.Framework.Input.Keys.Space))
            {
                foreach (var item in slots)
                {
                    item.AddPosition(new Vector2(-(slotSprite.size.X+ slotSpacing), 0));
                    if (item.position.X < position.X)
                    {
                        item.SetPosition(new Vector2(position.X +(slotCountPerPage-1)*(slotSprite.size.X+slotSpacing),position.Y));
                    }
                }
            }
        }
        private void OnSlotButtonsClick(Object o,ButtonEventArgs e)
        {
            OnSelectionMadeEvent?.Invoke(this, new ItemSelectionBarEventArgs { ID =Convert.ToInt16(e.buttonRef.name)});
        }
        private void OnPageChanged(Object o,ArrowButtonsEventArgs e)
        {
            SetCurrentPageActive();
        }
        public bool HasItem(int ID) => itemIDs.Contains(ID);
        public bool HasAnyOfItems(int[] IDs)=>itemIDs.Any(p=>IDs.Contains(p));
        public Button GetSlot(string name)=>slots.FirstOrDefault(p=>p.name==name);  

        public bool IsEmpty()=>itemIDs.Count==0;
        
        private void SetCurrentPageActive()
        {
            if (!isActive) { return; }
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
            slotSprite.LoadContent(contentManager);
            arrows.LoadContent(contentManager);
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
            this.isActive = active;
            return this;
        }

        public void Update(GameTime gameTime)
        {

        }
    }
}

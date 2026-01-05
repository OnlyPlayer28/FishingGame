using Core;
using Core.Audio;
using Core.Components;
using Core.Debug;
using Core.UI;
using Core.UI.Elements;
using Fishing.Core.Components;
using Fishing.Scripts.SaveSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI
{
    public class DisplayCounterScreenEventArgs : EventArgs
    {
        public Image[] slots;
    }
    public class DisplayCounterScreen : IMenu
    {
        private Image backdrop;
        private Button[] itemSlots;
        private int slotSpacing = 7;
        internal ItemSelectionBar inventoryBar{ get; private set; }
        public EventHandler<DisplayCounterScreenEventArgs> OnDisplayCounterUpdateEvent;
        public DisplayCounterScreen(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            ignoreMouseInput = false;
            backdrop = new Image(new Rect(position, size, Helper.HexToRgb("#d1d9e5"), true, layer).SetFillColor(Helper.HexToRgb("#edeff7")), isActive : false);
            itemSlots = new Button[3];
            inventoryBar = new ItemSelectionBar(position+new Vector2(11,size.Y-15), "bar", layer-.001f, 5, 2, Tags.DisplayableOnCounter, Game1.player.inventory,
                new Sprite(position,new Rectangle(56,17,12,12),"Art/UI/UI","",layer-.001f), Game1.contentManager, Game1.Font_Big, canvas, false);

            for (int i = 0; i < 3; i++)
            {
                itemSlots[i] = new Button(new Sprite(position +new Vector2(10)+ Vector2.One+new Vector2((17+slotSpacing)*i,0), new Rectangle(67, 34, 17, 17), "Art/UI/UI", "", layer - .0001f), false, "");
                canvas.AddClickableElement(itemSlots[i]);
                itemSlots[i].OnButtonClickEvent += OnDisplayCounterSlotsClick;
            }
            canvas.AddUIELement(backdrop);
            canvas.AddUIELement(inventoryBar);
            inventoryBar.OnSelectionMadeEvent += OnInventoryBarSelection;
            SaveManager.OnSaveFileLoadedEvent += OnSaveFileLoaded;

        }
        public void OnDisplayCounterSlotsClick(Object o,ButtonEventArgs e)
        {
            if (e.buttonRef.name.Length !=0)
            {
                Game1.player.inventory.AddItem(Convert.ToInt16(e.buttonRef.name), 1);
                itemSlots.Where(p => p.buttonSprite.GetCollisionRect().Intersects(InputManager.GetMouseRect())).FirstOrDefault().RemoveButtonIcon();
                itemSlots.Where(p => p.buttonSprite.GetCollisionRect().Intersects(InputManager.GetMouseRect())).FirstOrDefault().name = "";
                AudioManager.PlayCue("error");

                OnDisplayCounterUpdateEvent?.Invoke(this, new DisplayCounterScreenEventArgs { slots=GetSlotIconsAsSprites() });
            }
        }
        public bool CounterContainsItemWithID(int ID) => itemSlots.Any(p => p.name == ID.ToString());
        public bool IsEmpty() => itemSlots.All(p => p.name == "");
        public void RemoveItemWithID(int ID)
        {
            itemSlots.Where(p => p.name == ID.ToString()).FirstOrDefault().RemoveButtonIcon();
            itemSlots.Where(p => p.name == ID.ToString()).FirstOrDefault().name = default;

            OnDisplayCounterUpdateEvent?.Invoke(this, new DisplayCounterScreenEventArgs { slots = GetSlotIconsAsSprites() });
        }

        private Image[] GetSlotIconsAsSprites()
        {
            Image[] sprites = new Image[itemSlots.Length];
            for (int i = 0; i < sprites.Length; i++)
            {
                if (itemSlots[i].buttonIcon != null)
                {
                    sprites[i] = new Image(new Sprite(itemSlots[i].buttonIcon),true,true);
                }
                else
                {
                    sprites[i] = null;
                }
            }
            return sprites;
        }
        public void OnInventoryBarSelection(Object o,ItemSelectionBarEventArgs e)
        {

            for (int i = 0; i < itemSlots.ToArray().Length; i++)
            {
                if (itemSlots[i].name == "")
                {
                    itemSlots[i].name = e.ID.ToString();
                    itemSlots[i].SetButtonIcon(new Sprite(Game1.GetItem(e.ID).sprite),Game1.contentManager,Vector2.One,true);
                    itemSlots[i].buttonIcon.SetActive(true);

                    Game1.player.inventory.AddItem(e.ID, -1);

                    break;
                }
            }
            OnDisplayCounterUpdateEvent?.Invoke(this, new DisplayCounterScreenEventArgs { slots = GetSlotIconsAsSprites() });
        }
        private void UpdateDisplayVisualsAfterSave(int[] itemsStored)
        {
            for (int i = 0; i < itemSlots.ToArray().Length; i++)
            {
                if (itemsStored[i] != -1)
                {
                    itemSlots[i].name = itemsStored[i].ToString();
                    itemSlots[i].SetButtonIcon(new Sprite(Game1.GetItem(itemsStored[i]).sprite), Game1.contentManager, Vector2.One, true);
                    itemSlots[i].buttonIcon.SetActive(isActive);
                }
                else
                {
                    itemSlots[i].name = "";
                    itemSlots[i].RemoveButtonIcon();
                }
            }
            OnDisplayCounterUpdateEvent?.Invoke(this, new DisplayCounterScreenEventArgs { slots = GetSlotIconsAsSprites() });
        }

        public override IActive SetActive(bool active)
        {
            backdrop.SetActive(active);
            inventoryBar.SetActive(active);
            itemSlots[0].SetActive(active); itemSlots[1].SetActive(active); itemSlots[2].SetActive(active);
            return base.SetActive(active);
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }
        private void OnSaveFileLoaded(Object o,SaveFileEventArgs e)
        {
            UpdateDisplayVisualsAfterSave(e.saveFile.displayCounterContent);
        }
        public int[] GetItemsStoredInDisplayCounter()
        {
            int[] items = { -1, -1, -1 };
            int i = 0;
            foreach (var item in itemSlots)
            {
                if(item.name != "")
                {
                    items[i] = Convert.ToInt16(item.name);
                }
                i++;
            }
            return items;
        }
    }
}

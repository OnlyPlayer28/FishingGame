using Core.UI;
using Core.UI.Elements;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Debug;
using Core;
using Microsoft.Xna.Framework.Input;
using Core.Components;
using Fishing.Core.Components;

namespace Fishing.Scripts.UI
{
    public class MenuItemSelectionEventArgs : EventArgs
    {
        public int ID;
    }
    public class SelectScreenActiveEventArgs :EventArgs
    {
        public bool active;
    }
    public class MenuItemSelectionScreen : IMenu
    {
        public Image backdrop;

        public EventHandler<MenuItemSelectionEventArgs> OnItemChooseEvent { get; set; }
        public EventHandler<SelectScreenActiveEventArgs> OnSetActiveEvent { get; set; }

        private List<Button> selectionButtons;
        private float waitAndCloseTimer;

        private bool isClosing = false;
        private Text titleText;
        private ArrowButtons pageSelectionArrows;

        private int currentPage = 0;
        private int objectsPerPage = 7;
        private const float timeUntilClose = .25f;
        public MenuItemSelectionScreen(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            waitAndCloseTimer = timeUntilClose;
            selectionButtons = new List<Button>();
            backdrop = new Image(new Rect(position, size+new Vector2(0,-11), Helper.HexToRgb("#542424"), true, layer).SetFillColor(Helper.HexToRgb("#6e3b34")), isActive: false);
            backdrop.name = "backdrop";
            titleText = new Text(position + new Vector2(1, 1), "choose an item:", Color.White, Game1.Font_Big, layer:layer);
            pageSelectionArrows = new ArrowButtons(new Vector2(12,size.Y-3), 97, new Sprite(Vector2.Zero, new Rectangle(7, 37, 4, 7),"Art/UI/UI",layer:layer-.000001f), false, canvas, "click", "pageSelectionButtons", Color.White);
            pageSelectionArrows.SetActive(false);

            canvas.AddUIELement(backdrop);
            canvas.AddTextElement(titleText);
            canvas.AddUIELement(pageSelectionArrows);

            pageSelectionArrows.OnValueChangedEvent += OnPageChanged;
            int i = 0;
            foreach (var item in Game1.itemRegistry)
            {
                if (item.tags.HasTag(Tags.AddableToMenu)) {
                    selectionButtons.Add(
                    new Button(position + new Vector2(1, 10)+new Vector2(0,i*10), new Vector2(size.X - 1, 10), layer - .00001f, item.ID.ToString(),isActive: false, "")
                    .SetButtonText(item.name,Color.Wheat,Game1.Font_Big)
                    .SetSimpleSprite(Helper.HexToRgb("#542424"), Helper.HexToRgb("#6e3b34"))

                    );

                    i++;
                    if(i == objectsPerPage)
                    {
                        i = 0;
                    }
                }
            }
            foreach (var button in selectionButtons)
            {
                button.isActive = false;
                button.OnButtonClickEvent += OnButtonClick;
                canvas.AddClickableElement(button);
            }

            pageSelectionArrows.SetMinAndMaxValues(0,(int)Math.Round((float)(selectionButtons.Count/objectsPerPage),MidpointRounding.AwayFromZero));
        }
        private void OnPageChanged(Object o,ArrowButtonsEventArgs e)
        {
            currentPage = (int)e.value;
            SetActiveCurrentPage();
        }
        private void OnButtonClick(Object o, ButtonEventArgs e)
        {
            if (!isActive) { return; }
                OnItemChooseEvent?.Invoke(this, new MenuItemSelectionEventArgs { ID = Convert.ToInt16(e.buttonRef.name) });
                isClosing = true;
        }
        private void SetActiveCurrentPage()
        {
            for (int i = 0; i < selectionButtons.Count; i++)
            {
                if (i >= (currentPage * objectsPerPage) && i < (currentPage * objectsPerPage) + objectsPerPage) { selectionButtons[i].SetActive(true); }
                else {  selectionButtons[i].SetActive(false); }
            }
        }
        public override IActive SetActive(bool active)
        {
            OnSetActiveEvent?.Invoke(this, new SelectScreenActiveEventArgs { active=active});

            titleText.isActive = active;
            backdrop.isActive = active;
            pageSelectionArrows.SetActive(active);
            if (active)
            {
                for (int i = currentPage; i < objectsPerPage; i++)
                {
                    selectionButtons[i].SetActive(true);
                }
            }
            else
            {
                selectionButtons.ForEach(p => p.SetActive(false));
            }
            return base.SetActive(active);
        }

        public override void Update(GameTime gameTime)
        {
            if(!isActive) { return; }
            if (isClosing)
            {
                waitAndCloseTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if(waitAndCloseTimer <= 0)
                {
                    isClosing = false;
                    waitAndCloseTimer = timeUntilClose;
                    SetActive(false);
                }
            }

            base.Update(gameTime);
        }

    }
}

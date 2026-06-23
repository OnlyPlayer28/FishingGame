using Core.Components;
using Core.Debug;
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

namespace Core.UI.Elements
{
    public class ToggleEventArgs : EventArgs
    {
        public bool isToggled;
        public string name;
    }
    class Toggle : IUIElement
    {
        public bool isBeingHoveredOver { get; set; }
        public Vector2 position { get; set ; }
        public Vector2 size { get; set ; }
        public bool ignoreMouseInput { get; set; }
        public bool isActive { get; set; }
        public string name { get; set; }
        public float layer { get; set; }

        private Button button;
        private Rect toggleIcon;

        public bool isToggled { get; private set; }
        public EventHandler<ToggleEventArgs> OnToggleClickedEvent { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="position"></param>
        /// <param name="size"></param>
        /// <param name="layer"></param>
        /// <param name="fillColor">Fill color of the toggle button</param>
        /// <param name="outlineColor">Outline of the toggle button</param>
        /// <param name="toggleColor">Color of the toggle icon</param>
        /// <param name="isActive"></param>
        /// <param name="name"></param>
        /// <param name="onClickSound"></param>
        public Toggle(Vector2 position, Vector2 size, float layer,Color fillColor,Color outlineColor,Color toggleColor, Canvas canvas, bool isActive=true, string name="",string onClickSound = "click")
        {
            this.position = position;
            this.size = size;
            this.ignoreMouseInput = false;
            this.isActive = isActive;
            this.name = name;
            this.layer = layer;

            button = new Button(this.position, this.size, this.layer, isActive: this.isActive, onClickSound: onClickSound).SetSimpleSprite(outlineColor,fillColor);
            toggleIcon = new Rect(this.position + new Vector2(2), this.size - new Vector2(4), toggleColor, true, this.layer-.00001f);
            toggleIcon.SetActive(false);
            button.OnButtonClickEvent += OnButtonCLicked;

            canvas.AddClickableElement(button);

        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (!isActive) { return; }
            toggleIcon.Draw(spriteBatch);

        }

        public void LoadContent(ContentManager contentManager)
        {
            button.LoadContent(contentManager);
            toggleIcon.LoadContent(contentManager);
        }
        private void OnButtonCLicked(Object o,ButtonEventArgs e)
        {
            isToggled = !isToggled;
            OnToggleClickedEvent?.Invoke(this, new ToggleEventArgs { isToggled = isToggled,name=name });

            toggleIcon.SetActive(isToggled);
        }
        public Toggle SetValue(bool value)
        {
            isToggled = value;
            toggleIcon.SetActive(isToggled);
            OnToggleClickedEvent?.Invoke(this, new ToggleEventArgs { isToggled = isToggled,name= name });
            return this;
        }
        public bool GetValue() => isToggled;
        public void OnMouseOver(object sender, EventArgs e)
        {
        }

        public  IActive SetActive(bool active)
        {
            button.SetActive(active);
            toggleIcon.SetActive(active?isToggled:false);
            isActive = active;
            return this;
        }

        public void Update(GameTime gameTime)
        {
            if (!isActive) { return; }
            toggleIcon.Update(gameTime);
        }
    }
}

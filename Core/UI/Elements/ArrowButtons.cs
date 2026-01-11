using Core.Components;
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
    public class ArrowButtonsEventArgs : EventArgs
    {
        public float value;
        public string name;
        public float lastValue;
    }
    public class ArrowButtons : ICLickable, IUIElement
    {
        public float value { get; private set; } = 0;
        public float lastValue { get; private set; } = 0;
        private bool loopValueOnBoundaryReached = true;
        public float valueIncrement { get; private set; } = 1f;
        private Button[] arrows = new Button[2];

        public EventHandler<ArrowButtonsEventArgs> OnValueChangedEvent;
        private Vector2? minAndMaxValues { get; set; } = null;
        public bool ignoreMouseInput { get ; set ; }
        public string name { get; set; }
        private Color color { get; set; }

        public ArrowButtons(Vector2 position, int spacing, Sprite arrowSprite, bool isActive, Canvas canvas, string onCLickSound = "", string name = "default", Color color = default,float valueIncrement=1f,bool isVertical=false)
            : base(position, new Vector2((arrowSprite.size.X * 2) + spacing, arrowSprite.size.Y), isActive)
        {
            this.color = color==default?Color.White:color;
            this.isActive = isActive;
            this.valueIncrement = valueIncrement;
            ignoreMouseInput = true;
            arrows = new Button[2] {
                new Button(new Sprite(arrowSprite).setPosition(position).SetColor(this.color),true,onCLickSound).SetButtonName("left"),
                new Button(new Sprite(arrowSprite).SetSpriteEffects(isVertical?SpriteEffects.FlipVertically:SpriteEffects.FlipHorizontally).SetColor(this.color).setPosition(isVertical?new Vector2(position.X,position.Y+arrowSprite.size.Y+spacing):new Vector2(position.X+arrowSprite.size.X+spacing,position.Y)),true,onCLickSound).SetButtonName("right")
            };

            arrows[0].OnButtonClickEvent += OnArrowsClick;
            arrows[1].OnButtonClickEvent += OnArrowsClick;
            canvas.AddClickableElement(arrows[0]);
            canvas.AddClickableElement(arrows[1]);

            this.name = name;
            SetActive(this.isActive);
        }
        public ArrowButtons SetloopingValue(bool loopingValue)
        {
            loopValueOnBoundaryReached = loopingValue;
            return this;
        }
        public ArrowButtons SetMinAndMaxValues (float min, float max)
        {
            minAndMaxValues = new Vector2 (min,max);
            return this;
        }
        public ArrowButtons SetValue(float value)
        {
            lastValue = value;
            this.value = value;
            return this;
        }
        public ArrowButtons SetIncrement(float increment)
        {
            this.valueIncrement = increment;
            return this;
        }
        public override IActive SetActive(bool active)
        {
            this.isActive = active;
            arrows[0].isActive = active;
            arrows[1].isActive = active;
            return this;
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if(!isActive) return;

            arrows[0].Draw(spriteBatch);
            arrows[1].Draw(spriteBatch);
        }

        public override void LoadContent(ContentManager contentManager)
        {
            arrows[0].LoadContent(contentManager);
            arrows[1].LoadContent(contentManager);
        }
        private void OnArrowsClick(object o,ButtonEventArgs e)
        {
            if(minAndMaxValues == null) { return; }
            if (loopValueOnBoundaryReached&&minAndMaxValues.Value.X ==minAndMaxValues.Value.Y) { return; }
            lastValue = value;
            if (e.buttonRef.name == "left") { value = minAndMaxValues is null ? value - valueIncrement : (value == minAndMaxValues.Value.X ? (loopValueOnBoundaryReached? minAndMaxValues.Value.Y:minAndMaxValues.Value.X ): value - valueIncrement); }
            else { value = minAndMaxValues is null ? value + valueIncrement : value == minAndMaxValues.Value.Y ? loopValueOnBoundaryReached? minAndMaxValues.Value.X:minAndMaxValues.Value.Y : value + valueIncrement; }
            OnValueChangedEvent?.Invoke(this,new ArrowButtonsEventArgs { value = value ,name=name,lastValue = lastValue});
        }
        public override void OnMouseClick()
        {
        }

        public override void OnMouseOver(object sender, EventArgs e)
        {
        }

        public override void SetPositionAndBoundingBox()
        {
        }

        public override void Update(GameTime gameTime)
        {
            //what is this?
            /*if(!isActive && arrows[0].isActive) { arrows[0].isActive = false; arrows[1].isActive = false; }
            else  if(isActive&& !arrows[0].isActive) { arrows[0].isActive = true; arrows[1].isActive = true; }*/
            if(!isActive){return;}
            arrows[0].Update(gameTime);
            arrows[1].Update(gameTime);
        }
    }
}

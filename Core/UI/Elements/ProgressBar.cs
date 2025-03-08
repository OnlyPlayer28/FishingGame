using Core;
using Core.Components;
using Core.Debug;
using Core.UI;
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
    internal struct ColorPerPercentage
    {
        public Color color {  get; set; }
        public float percentage { get; set; }
        public ColorPerPercentage(Color color, float percentage)
        {
            this.color = color;
            this.percentage = percentage;
        }
    }
    internal class ProgressBar : IUIElement
    {
        public Vector2 position { get ; set; }
        public Vector2 size { get; set ; }
        public bool isActive { get; set; }
        public string name { get; set; }
        public float layer { get; set; }
        private bool displayProgressOnMouseOver { get; set; } = false;
        private float value { get; set; } = 0;

        public  float minValue { get;private set; }
        public float maxValue { get; private set; }
        private Rect fillRectangle;
        private Rect backgroundRectangle;
        public bool ignoreMouseInput { get; set; }
        private float stepSize;

        private ColorPerPercentage[] colorGradient = null;
        public ProgressBar(Vector2 position, Vector2 size, Color backgroundColor,Color outlineColor,Color progressFillColor ,bool isActive, string name="", float layer=0, bool displayProgressOnMouseOver=false)
        {

            this.position = position;
            this.size = size;
            this.isActive = isActive;
            this.name = name;
            this.layer = layer;
            this.displayProgressOnMouseOver = displayProgressOnMouseOver;
            backgroundRectangle = new Rect(this.position, this.size,outlineColor,true,this.layer).SetFillColor(backgroundColor);
            fillRectangle = new Rect(this.position + Vector2.One, this.size - new Vector2(2, 2), progressFillColor, true, this.layer - .0000001f);
        }
        public IActive SetActive(bool active)
        {
            this.isActive = active;
           
            return this;
        }
        public ProgressBar SetColorGradient(params ColorPerPercentage[] colorsAndPercentages)
        {
            colorGradient = colorsAndPercentages;
            colorGradient = colorGradient.OrderBy(p => p.percentage).ToArray();
            return this;
        }
        public ProgressBar SetMaxAndMinValues(float min, float max)
        {
            this.minValue = min;
            this.maxValue = max;

            stepSize = (this.size - new Vector2(2, 2)).X /(this.maxValue - this.minValue);
            return this;
        }
        public float GetValue()
        {
            return value;
        }
        public ProgressBar SetValue(float value)
        {
            this.value = Math.Clamp(value,minValue,maxValue);
            return this;
        }
        public ProgressBar DecreaseValue(float value)
        {
            this.value -= value;
            if (this.value < minValue) { this.value = minValue; }
            return this;
        }

        public ProgressBar SetProgressDisplayOnMouseOver(bool displayProgress)
        {
            displayProgressOnMouseOver = displayProgress;
            return this;    
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            if(!isActive) { return; }
            backgroundRectangle.Draw(spriteBatch);
            fillRectangle.Draw(spriteBatch);

        }
        public void SetFillColor(Color color)
        {
            fillRectangle.SetFillColor(color);
        }
        public void LoadContent(ContentManager contentManager)
        {

        }

        public void OnMouseOver(object sender, EventArgs e)
        {

        }

        public void Update(GameTime gameTime)
        {
            if (!isActive) { return ; }

            if(colorGradient != null)
            {
                for (int i = 0; i < colorGradient.Length; i++)
                {
                    float currentPercentage = value/maxValue;
                    if (currentPercentage <= colorGradient[i].percentage)
                    {
                        if (fillRectangle.GetColor() != colorGradient[i].color) { SetFillColor(colorGradient[i].color); }

                        break;
                    }

                }
            }
            fillRectangle.SetSize(new Vector2((stepSize * value), fillRectangle.size.Y));
        }

        public void OnMouseOver(Object o,MouseInputEventArgs e)
        {
            if (displayProgressOnMouseOver)
            {

            }
        }
    }
}

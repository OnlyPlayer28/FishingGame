using Core;
using Core.Audio;
using Core.Cameras;
using Core.Components;
using Core.Debug;
using Core.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;

namespace Core.UI.Elements
{
    public class ButtonEventArgs : EventArgs
    {
        public Button buttonRef;
    }
    public class Button : ICLickable, IUIElement
    {
        public override bool isActive { get; set; }
        public string name { get; set; }
        public Text buttonText { get; set; }
        public override float layer { get; set; }
        public bool isBeingHoveredOver { get;set;  }

        public Rect buttonSpriteSimple { get; set; }

        public Action onButtonClickAction { get; set; }
        public EventHandler<ButtonEventArgs> OnButtonClickEvent { get; set; }
        public EventHandler<ButtonEventArgs> OnButtonMouseEnter { get; set; }
        public EventHandler<ButtonEventArgs> OnButtonMouseLeave{ get; set; }

        public Sprite buttonSprite { get; set; }

        public Sprite buttonIcon { get; set; }

        private Color originalColor = Color.White;
        private Color highlightColor  = Color.LightGray;
        private string onClickSound = "";
        public bool ignoreMouseInput { get; set; }
        public override Vector2 origin { get; set; }

        //TODO: rewrite this mess?
        public Button(Vector2 position, Vector2 size, float layer, string name = "defaultButton", bool isActive = true, string onClickSound = "")
            : base(position, size, isActive)
        {
            this.onClickSound = onClickSound;
            this.isActive = isActive;
            this.name = name;
            this.position = position;
            this.size = size;
            this.layer = layer;
        }
        public Button(Sprite sprite, bool isActive = true, string onClickSound = "")
            : base(sprite.position, sprite.size, isActive)
        {
            this.onClickSound = onClickSound;
            this.buttonSprite = sprite;
            this.layer = buttonSprite.layer;
            this.name = buttonSprite.name;

            originalColor = buttonSprite.color;
        }
        public Button(Rectangle positionAndSize, Color outlineColor,Color fillColor,float layer,string name ="", bool isActive = true, string onClickSound = "")
            :base(new Vector2(positionAndSize.X,positionAndSize.Y), new Vector2(positionAndSize.Width,positionAndSize.Height), isActive)
        {
            this.onClickSound= onClickSound;
            this.isActive = isActive;
            this.layer = layer;
            this.name = name;
            buttonSpriteSimple = new Rect(new Vector2(positionAndSize.X,positionAndSize.Y), new Vector2(positionAndSize.Width,positionAndSize.Height), outlineColor, true, this.layer).SetFillColor(fillColor);
        }
        public override IActive SetActive(bool active)
        {

            return base.SetActive(active);
        }
        public void OverrideAndSetNewOriginalColor(Color color)
        {
            originalColor = color;
        }
        public Button SetOrigin(Origin origin)
        {
            switch (origin)
            {
                case Origin.BottomCenter:
                    this.origin = new Vector2((int)(size.X / 2), size.Y);
                    break;
                case Origin.Center:
                    this.origin = new Vector2((int)(size.X / 2), (int)(size.Y / 2));
                    break;
                case Origin.BottomLeft:
                    this.origin = new Vector2(size.X, (int)(size.Y));
                    break;
                case Origin.BottomRight:
                    this.origin = new Vector2((int)(size.X), (int)(size.Y));
                    break;
                case Origin.CenterLeft:
                    this.origin = new Vector2((int)(size.X), (int)(size.Y / 2));
                    break;
                case Origin.CenterRight:
                    this.origin = new Vector2((int)(size.X), (int)(size.Y / 2));
                    break;
                case Origin.TopCenter:
                    this.origin = new Vector2((int)(size.X / 2), 0);
                    break;
                case Origin.TopRight:
                    this.origin = new Vector2((int)(size.X), 0);
                    break;
                case Origin.TopLeft:
                    this.origin = new Vector2(0, 0);
                    break;
                default:
                    break;
            }
            buttonSprite?.SetOrigin(origin);
            return this;
        }
        public Button SetOnButtonCLickAction(Action onButtonClickAction)
        {
            this.onButtonClickAction = onButtonClickAction;
            return this;
        }
        public Button SetSimpleSprite(Color outline, Color fill)
        {
            buttonSpriteSimple = new Rect(position, size, outline, true, layer).SetFillColor(fill);
            return this;
        }
        public Button SetButtonSprite(Sprite sprite, ContentManager content)
        {
            this.buttonSprite = sprite;
            buttonSprite.LoadContent(content);
            return this;
        }
        public Button SetButtonIcon(Sprite icon,ContentManager contentManager,Vector2 iconOffset = default,bool scaleToFitButton=false)
        {
            buttonIcon = new Sprite(icon);
            buttonIcon.position = position+iconOffset;
            buttonIcon.LoadContent(contentManager);
            if (scaleToFitButton) buttonIcon.scale = Helper.FitSizeIntoBounds(buttonIcon.size, size -( new Vector2(1)+iconOffset)).X;
            buttonIcon.SetLayer(this.layer - .00000001f);
            buttonIcon.SetActive(isActive);
            return this;
        }

        public Button RemoveButtonIcon()
        {
            buttonIcon = null;
            return this;
        }
        public Button SetButtonName(string name)
        {
            this.name = name;
            return this;
        }
        public Button SetHighlightColor(Color color)
        {
            highlightColor = color;
            return this;
        }

        /// <summary>
        /// Sets a new position for buttonText by adding  newPos to it's current position
        /// </summary>
        /// <param name="newPos"></param>
        /// <returns></returns>
        public Button ModifyButonTextPosition(Vector2 newPos)
        {
            buttonText.setPosition( (buttonText.position/CameraManager.GetCurrentCamera().zoom) + newPos+origin);
            return this;
        }
        public Button SetButtonText(string text,Color color,SpriteFont font,string name = "default")
        {
  
            float _layer = layer ==0?0:layer-.000001f;
            buttonText = new Text(new Vector2((int)(position.X+1+origin.X),(int)(position.Y+1+origin.Y)), text, color, font,layer:_layer,name:name);
            buttonText.name = this.name;
            return this;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (!isActive) { return; }
            buttonSpriteSimple?.Draw(spriteBatch);
            buttonSprite?.Draw(spriteBatch);
            buttonIcon?.Draw(spriteBatch);
        }

        public void DrawText(SpriteBatch spriteBatch)
        {
            if (!isActive) { return; }
                buttonText?.Draw(spriteBatch);
            
        }

        public override void LoadContent(ContentManager contentManager)
        {
                buttonSprite?.LoadContent(contentManager);
        }

        public override void Update(GameTime gameTime)
        {
            if (!isActive) { return; }
            if (buttonSprite == null)
            {

                buttonSpriteSimple?.SetOverlayColor(originalColor);
            }
            else
            {
                buttonSprite.color = originalColor;
            }
            if (isBeingHoveredOver)
            {
                if(!InputManager.GetMouseRect().Intersects(Helper.GetRectFromVector2(this.position, this.size)))
                {
                    OnButtonMouseLeave?.Invoke(this, new ButtonEventArgs { buttonRef = this });
                    isBeingHoveredOver = false;
                }
            }
            buttonSprite?.Update(gameTime);
            buttonSpriteSimple?.Update(gameTime);
        }
        public override void OnMouseClick()
        {
            if(isActive == false) { return; }
            if(onClickSound != "")
            {
                AudioManager.PlayCue(onClickSound);
            }
            onButtonClickAction?.Invoke();
            OnButtonClickEvent?.Invoke(this, new ButtonEventArgs { buttonRef = this }) ;
        }
        public void AddPosition(Vector2 positionToAdd)
        {
            this.position += positionToAdd;
            buttonText?.setPosition(buttonText.GetWorldPosition() + positionToAdd);
            if(buttonIcon is not null)
                buttonIcon.position += positionToAdd;
            if (buttonSprite != null)
            {
                buttonSprite.position += positionToAdd;
            }
            else
            {
                buttonSpriteSimple.position += positionToAdd;
            }

        }
        public  void SetPosition(Vector2 position)
        {
            Vector2 originalButtonPos = this.position;
            this.position = position+origin;

            if (buttonText is not null) {
                buttonText.setPosition(position +(buttonText.GetWorldPosition()-originalButtonPos));
            }
            if (buttonIcon is not null) {
                buttonIcon.position = position + (buttonIcon.position - originalButtonPos);
            }
            if (buttonSprite != null)
            {
                buttonSprite.position = position;
            }
            else
            {
                buttonSpriteSimple.position = position;
            }
        }
        public override void SetPositionAndBoundingBox()
        {
            //is thios even being used??
            throw new NotImplementedException();
        }
        public override void OnMouseOver(object sender, EventArgs e)
        {
            if(!isActive) { return; }
            if(!isBeingHoveredOver)
                OnButtonMouseEnter?.Invoke(this, new ButtonEventArgs { buttonRef = this });
            isBeingHoveredOver = true;
            if (buttonSprite == null) 
            {
                buttonSpriteSimple?.SetOverlayColor(highlightColor);
            }
            else 
            {
                buttonSprite.color = highlightColor;
            };
        }
    }
}

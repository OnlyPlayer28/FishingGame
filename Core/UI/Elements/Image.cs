using Core.Components;
using Core.Debug;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Core.UI.Elements
{
    public class Image : IUIElement
    {
        public bool isActive { get; set; }
        public string name { get; set; }
        public bool ignoreMouseInput { get; set; }
        public  bool isBeingHoveredOver { get; set; }
        public Vector2 size 
        {
            get { return objectToDraw.size; }
            set { objectToDraw.size = value; }
        }
        public float layer 
        { 
            get { return (objectToDraw).layer; }
            set { objectToDraw.layer = value; } 
        }
        public Vector2 position 
        {
            get { return objectToDraw.position; }
            set { objectToDraw.position = value; }
        }

        public AffectableByEffects objectToDraw { get; private set; }
        public Image(AffectableByEffects objectToDraw, bool ignoreMouseInput = false, bool isActive = true)
        {
            this.objectToDraw = objectToDraw;
            this.ignoreMouseInput = ignoreMouseInput;
            this.isActive = isActive;
        }
        public Image SetObjectToDraw(AffectableByEffects objectToDraw)
        {
            this.objectToDraw = objectToDraw;
            return this;
        }
        public IActive SetActive(bool active)
        {
            this.isActive = active;
            return this;
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            if(!isActive) { return; }
            objectToDraw.Draw(spriteBatch);
        }
        public void LoadContent(ContentManager contentManager)
        {
            objectToDraw.LoadContent(contentManager);
        }
        public void Update(GameTime gameTime)
        {
            if (!isActive) { return; }
            objectToDraw.Update(gameTime);
        }
        public void OnMouseOver(object sender, MouseInputEventArgs e)
        {
            throw new NotImplementedException();
        }

        public void OnMouseOver(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        public Rectangle GetCollisionBox() =>Helper.GetRectFromVector2(objectToDraw.position, objectToDraw.size);
    }
}

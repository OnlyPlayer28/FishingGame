using Core;
using Core.Components;
using Core.Debug;
using Core.UI;
using Core.UI.Elements;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI
{
    internal class Letter : IMenu
    {
        private  Image letterBackdrop;
        private  Image darkBackdrop;
        private  Text letterContent;
        private  Text letterTitle;
        public Letter(Vector2 position, Vector2 size, float layer, Canvas canvas,string titleText,string contentText, string name = "defaultMenu")
            : base(position, new Vector2(123,83), layer, canvas, name)
        {
            letterBackdrop = new Image(new Sprite(position, new Vector2(123, 83), Vector2.Zero, "Art/UI/letter", layer: layer), false, true);
            darkBackdrop = new Image(new Line(Vector2.Zero, new Vector2(128), Color.Black*.8f, layer + .0001f));
            letterBackdrop.LoadContent(Game1.contentManager);
        }

        private void OnMouseClick(Object o,MouseInputEventArgs e)
        {
            if(!isActive) { return; }
            if (e.mouseButton == MouseButton.Right) { CloseLetter(); }
        }
        public void OpenLetter(Canvas canvas, string titleText, string contentText)
        {
            isActive = true;
            base.canvas = canvas;
            letterTitle = new Text(position+new Vector2(6, 6), titleText, Color.Black, Game1.Font_Big, layer: layer - .00001f, isActive: true);
            letterContent = new Text(position+new Vector2(6, 20), contentText, Color.Black, Game1.Font_Big, layer: layer - .00001f, isActive: true);

            InputManager.OnMouseClickEvent += OnMouseClick;

            canvas.AddTextElement(letterContent);
            canvas.AddTextElement(letterTitle);
            canvas.AddUIELement(letterBackdrop);
            canvas.AddUIELement(darkBackdrop);
        }
        //this doesnt work
        private void CloseLetter()
        {
            InputManager.OnMouseClickEvent-= OnMouseClick;
            canvas.RemoveElement(letterBackdrop);
            canvas.RemoveElement(letterTitle);
            canvas.RemoveElement (letterContent);
            canvas.RemoveElement(darkBackdrop);
            isActive = false;
        }
    }
}

using Core;
using Core.Components;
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
        private Image letterBackdrop;
        private Image darkBackdrop;
        private Text letterContent;
        private Text letterTitle;
        public Letter(Vector2 position, Vector2 size, float layer, Canvas canvas,string titleText,string contentText, string name = "defaultMenu")
            : base(position, new Vector2(123,83), layer, canvas, name)
        {
            letterBackdrop = new Image(new Sprite(position, new Vector2(123, 83), Vector2.Zero, "Art/UI/letter", layer: layer), false, true);
            letterTitle = new Text(new Vector2(6,6), "Bank of Trout Streanm", Color.Black, Game1.Font_Big, layer: layer - .00001f, isActive: true);
            letterContent = new Text(new Vector2(6,20) , Game1.GetLocalizedText("BailoutText"), Color.Black, Game1.Font_Big, layer: layer - .00001f,isActive:true);

            return;
            canvas.AddTextElement(letterContent);
            canvas.AddTextElement(letterTitle);
            canvas.AddUIELement(letterBackdrop);

            InputManager.OnMouseClickEvent += OnMouseClick;
        }

        private void OnMouseClick(Object o,MouseInputEventArgs e)
        {
            if (e.mouseButton == MouseButton.Right) { CloseLetter(); }
        }
        //this doesnt work
        private void CloseLetter()
        {
            return;
            InputManager.OnMouseClickEvent-= OnMouseClick;
            canvas.RemoveElement(letterBackdrop);
            canvas.RemoveElement(letterTitle);
            canvas.RemoveElement (letterContent);
        }
    }
}

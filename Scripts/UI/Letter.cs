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
        public Letter(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu")
            : base(position, size, layer, canvas, name)
        {

        }
    }
}

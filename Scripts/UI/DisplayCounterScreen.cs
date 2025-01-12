using Core;
using Core.Components;
using Core.Debug;
using Core.UI;
using Core.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI
{
    public class DisplayCounterScreen : IMenu
    {
        private Image backdrop;
        private Button[] itemSlots;
        private int slotSpacing = 7;
        public DisplayCounterScreen(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            backdrop = new Image(new Rect(position, size, Helper.HexToRgb("#d1d9e5"), true, layer).SetFillColor(Helper.HexToRgb("#edeff7")), isActive : false);
            itemSlots = new Button[3];
            for (int i = 0; i < 3; i++)
            {
                itemSlots[i] = new Button(new Sprite(position +new Vector2(10)+ Vector2.One+new Vector2((17+slotSpacing)*i,0), new Rectangle(67, 34, 17, 17), "Art/UI/UI", i.ToString(), layer - .00001f), false, "click");
                canvas.AddClickableElement(itemSlots[i]);
            }
            canvas.AddUIELement(backdrop);
        }

        public override IActive SetActive(bool active)
        {
            backdrop.SetActive(active);
            itemSlots[0].SetActive(active); itemSlots[1].SetActive(active); itemSlots[2].SetActive(active);
            return base.SetActive(active);
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }
    }
}

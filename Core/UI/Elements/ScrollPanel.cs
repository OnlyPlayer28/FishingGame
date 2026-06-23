using Core.Components;
using Core.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Core.UI.Elements
{
    internal class ScrollPanel : IUIElement
    {
        public  bool isBeingHoveredOver { get; set; }
        public Vector2 size { get ; set ; }
        public bool ignoreMouseInput { get ; set ; }
        public bool isActive { get; set; }
        public string name { get; set; }
        public float layer { get; set; }
        public Vector2 position { get; set; }

        public void Draw(SpriteBatch spriteBatch)
        {
            throw new NotImplementedException();
        }

        public void LoadContent(ContentManager contentManager)
        {
            throw new NotImplementedException();
        }

        public void OnMouseOver(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        public IActive SetActive(bool active)
        {
            throw new NotImplementedException();
        }

        public void Update(GameTime gameTime)
        {
            throw new NotImplementedException();
        }
    }
}

using Core.Components;
using Core.Effects;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Components
{
    public interface IAffectableByEffects:IPosition,ICloneable,IActive,IComponent
    {
        public float scale { get; set; }
        public float rotation { get; set; }
        public float transparency { get; set; }
        public Vector2 posOffset { get; set; }

        public List<IEffect> effects { get; set; }


    }
}

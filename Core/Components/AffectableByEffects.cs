using Core.Components;
using Core.Effects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Components
{

    public abstract class AffectableByEffects :ICloneable,IPosition,IComponent,ILayerable
    {
        public float scale { get; set; } = 1f;
        public Vector2 size { get;internal set; }
        public float rotation { get; set; }
        public float transparency { get; set; } = 1f;
        public Vector2 posOffset { get; set; }
        public List<IEffect> effects { get; set; }
        public EventHandler OnAllEffectsEndedEvent { get; set; }
        public Vector2 position { get; set ; }
        public virtual float layer { get; set; }

        public AffectableByEffects()
        {
            effects = new List<IEffect>();
        }
        public virtual void AddEffect(IEffect effectToAdd)
        {
            effectToAdd.OnDestroyEvent += OnEffectDestroy;
            effects.Add(effectToAdd);
        }
        public void StopAllEffects()
        {
            effects.ToList().ForEach(p => p.OnDestroyEvent?.Invoke(p, EventArgs.Empty));
        }
        private void OnEffectDestroy(Object o, EventArgs e)
        {
            effects.Remove((IEffect)o);
            if (effects.Count() == 0) { OnAllEffectsEndedEvent?.Invoke(this, EventArgs.Empty); }
        }
        public virtual void Update(GameTime gameTime)
        {
            foreach (var item in effects.ToArray())
            {
                item?.Update(gameTime);
            }
        }
        public abstract object Clone();
        public abstract void LoadContent(ContentManager contentManager);
        public abstract void Draw(SpriteBatch spriteBatch);
    }
}

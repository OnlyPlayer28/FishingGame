using Core.Components;
using Core.Debug;
using Core.Effects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Particles
{
    class Particle : IComponent
    {
        public Sprite sprite { get;private set; }
        public EventHandler OnParticleDeathEvent {  get; set; }

        public Particle(Sprite sprite)
        {
            this.sprite = sprite;
        }
        public Particle( Particle particleTemplate,ContentManager contentManager)
        {
            sprite = particleTemplate.sprite.Clone() as Sprite;
            foreach (var item in particleTemplate.sprite.effects)
            {
                sprite.AddEffect(item.CloneWithNewBaseObject(sprite));
                sprite.effects.Last().OnDestroyEvent+= OnEffectEnded;
            }
            LoadContent(contentManager);
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            sprite.Draw(spriteBatch);
        }
        public void AddEffect(IEffect effect)
        {
            sprite.AddEffect((IEffect) effect);
        }
        public void LoadContent(ContentManager contentManager)
        {
            sprite.LoadContent(contentManager);
        }

        public void Update(GameTime gameTime)
        {
            sprite.Update(gameTime);
        }
        private void OnEffectEnded(Object o,EventArgs e)
        {
            if(sprite.effects.Count == 0)
            {
                OnParticleDeathEvent?.Invoke(this, e);
            }
        }
    }
}

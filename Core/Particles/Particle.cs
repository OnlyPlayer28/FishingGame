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
    class Particle : IComponent,IActive
    {
        public Vector2 position { get; set; }
        public bool isActive { get ; set ; }
        public EventHandler OnParticleDeath { get; set; }
        public AffectableByEffects objectToDraw;
        public Particle(Vector2 position,Sprite sprite = null,DebugShape shape = null)
        {
            this.position = position;
            if(sprite is null) { objectToDraw = shape; }
            else { objectToDraw = sprite; }

            objectToDraw.OnAllEffectsEndedEvent += (Object o,EventArgs e) => { OnParticleDeath?.Invoke(this, EventArgs.Empty); };
        }
        public Particle(Particle particle)
        {
            position = particle.position;
            isActive = particle.isActive;
            objectToDraw = particle.objectToDraw;
        }

        public object Clone()
        {
            return new Particle(this);
        }

        public void LoadContent(ContentManager contentManager)
        {
            return;
        }

        public void Update(GameTime gameTime)
        {
            objectToDraw.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            ((IComponent)objectToDraw).Draw(spriteBatch);
        }

        public IActive SetActive(bool active)
        {
            throw new NotImplementedException();
        }
    }
}

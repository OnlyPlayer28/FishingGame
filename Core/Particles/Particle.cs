using Core.Components;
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
    class Particle : IAffectableByEffects,IComponent
    {
        public float scale { get ; set ; }
        public float rotation { get ; set; }
        public float transparency { get; set; }
        public Vector2 posOffset { get; set; }
        public Vector2 position { get; set; }
        public bool isActive { get ; set ; }

        private Texture2D texture;
        private Vector2 size;
        public EventHandler OnParticleDeath { get; set; }
        public Particle(Vector2 position,Texture2D texture)
        {
            this.scale = scale;
            this.rotation = rotation;
            this.transparency = transparency;
            this.posOffset = posOffset;
            this.position = position;
        }
        public Particle(Particle particle)
        {
            scale = particle.scale;
            rotation = particle.rotation;
            transparency = particle.transparency;

        }

        public object Clone()
        {
            return new Particle(this);
        }

        public void LoadContent(ContentManager contentManager)
        {
        
        }

        public void Update(GameTime gameTime)
        {
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, position, Color.White);
        }

        public IActive SetActive(bool active)
        {
            throw new NotImplementedException();
        }
    }
}

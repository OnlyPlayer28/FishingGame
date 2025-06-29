using Core.Components;
using Core.Particles;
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

    class ParticleEmmiter :IComponent
    {
        private List<Particle> particles;
        public bool isEmmitting { get; private set; } = false;
        private Particle particleTemplate;
        private Point minSpawningPoint;
        private Point maxSpawningPoint;
        public ParticleEmmiter(Particle particleTemplate,Rectangle spawningArea)
        {
            particles = new List<Particle>();
            this.particleTemplate = particleTemplate;
            minSpawningPoint = new Point(spawningArea.X, spawningArea.Y);
            maxSpawningPoint = new Point(spawningArea.X + spawningArea.Width, spawningArea.Y + spawningArea.Height);
        }

        public void Start()
        {
            isEmmitting = true;
        }
        private void OnParticleDeath(Object o,EventArgs e)
        {

        }
        private void AddParticleToList(Vector2 position)
        {
            Particle particleToAdd = new Particle(particleTemplate);
            particleToAdd.position = position;
            
            particles.Add(particleToAdd);
        }
        private void SpawnParticle()
        {
            AddParticleToList(Helper.GetRandomPos(minSpawningPoint.X, minSpawningPoint.Y, maxSpawningPoint.X, maxSpawningPoint.Y));
        }

        public void LoadContent(ContentManager contentManager)
        {

        }

        public void Update(GameTime gameTime)
        {

        }

        public void Draw(SpriteBatch spriteBatch)
        {

        }
    }
}

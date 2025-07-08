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

        private float spawnfrequency=1f;
        private float timer = 0;
        public ParticleEmmiter(Particle particleTemplate,Rectangle spawningArea, float spawnfrequency = 1f)
        {
            particles = new List<Particle>();
            this.particleTemplate = particleTemplate;
            minSpawningPoint = new Point(spawningArea.X, spawningArea.Y);
            maxSpawningPoint = new Point(spawningArea.X + spawningArea.Width, spawningArea.Y + spawningArea.Height);
            this.spawnfrequency = spawnfrequency;
            this.timer = this.spawnfrequency;
        }

        public void Start()
        {
            isEmmitting = true;
        }
        private void OnParticleDeath(Object o,EventArgs e)
        {
            particles.Remove(o as Particle);
        }
        private void AddParticleToList(Vector2 position)
        {
            Particle particleToAdd = new Particle(particleTemplate);
            particleToAdd.position = position;
            particleToAdd.OnParticleDeath += OnParticleDeath;
            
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
            timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if(timer <= spawnfrequency) { SpawnParticle();timer = spawnfrequency; }
        }

        public void Draw(SpriteBatch spriteBatch)
        {

        }
    }
}

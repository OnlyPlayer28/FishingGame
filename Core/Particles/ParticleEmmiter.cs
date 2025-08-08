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
        public Particle particleTemplate { get; private set; }
        private Point minSpawningPoint;
        private Point maxSpawningPoint;

        private float spawnfrequency=1f;
        private float timer = 0;
        private ContentManager content;
        public ParticleEmmiter(Particle particleTemplate,Rectangle spawningArea,ContentManager content, float spawnfrequency = 1f)
        {
            particles = new List<Particle>();
            this.particleTemplate = particleTemplate;
            minSpawningPoint = new Point(spawningArea.X, spawningArea.Y);
            maxSpawningPoint = new Point(spawningArea.X + spawningArea.Width, spawningArea.Y + spawningArea.Height);
            this.spawnfrequency = spawnfrequency;

            this.timer = this.spawnfrequency;
            this.content = content;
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
           /* Particle particleToAdd = new Particle(particleTemplate.Clone(),content);
            particleToAdd.OnParticleDeath += OnParticleDeath;*/

            //particles.Add(particleToAdd);

        }
        private void SpawnParticle()
        {
            AddParticleToList(Helper.GetRandomPos(minSpawningPoint.X, minSpawningPoint.Y, maxSpawningPoint.X, maxSpawningPoint.Y));
            System.Diagnostics.Debug.WriteLine("Spawned particle: {0}", particles.Count);
        }

        public void LoadContent(ContentManager contentManager)
        {
            particleTemplate.LoadContent(contentManager);
        }

        public void Update(GameTime gameTime)
        {
            timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if(timer <= 0) { timer = spawnfrequency; SpawnParticle();  }
            particles.ForEach(p=>p.Update(gameTime));
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            particles.ForEach(p=>p.Draw(spriteBatch));
        }
    }
}

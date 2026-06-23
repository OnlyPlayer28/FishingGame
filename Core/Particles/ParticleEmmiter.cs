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
    enum ParticleSpawnMode
    {
        Random,
        Burst
    }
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
        private ParticleSpawnMode spawnMode;
        private int particlesPerBurst;
        private bool isLooping;
        private bool playOnce;
        public ParticleEmmiter(Particle particleTemplate,Rectangle spawningArea,ContentManager content, float spawnfrequency = 1f,ParticleSpawnMode particleSpawnMode = ParticleSpawnMode.Random,int particlesPerBurst = 10,bool isLooping = true)
        {
            particles = new List<Particle>();
            this.particleTemplate = particleTemplate;
            SetSpawningArea(spawningArea);
            this.spawnfrequency = spawnfrequency;
            this.isLooping = isLooping;
            this.particlesPerBurst = particlesPerBurst;
            this.spawnMode = particleSpawnMode;
            this.timer = 0;
            this.content = content;
        }
        public ParticleEmmiter SetSpawningArea(Rectangle spawningArea)
        {
            minSpawningPoint = new Point(spawningArea.X, spawningArea.Y);
            maxSpawningPoint = new Point(spawningArea.X + spawningArea.Width, spawningArea.Y + spawningArea.Height);
            return this;
        }
        public void Start()
        {
            isEmmitting = true;
        }
        public void Stop()
        {
            isEmmitting = false;
        }
        public void PlayOnce()
        {
            isEmmitting = true;
            playOnce = true;
        }
        private void OnParticleDeath(Object o,EventArgs e)
        {
            particles.Remove(o as Particle);
        }
        private void AddParticleToList(Vector2 position)
        {
            Particle particleToAdd = new Particle(particleTemplate,content);
            particleToAdd.OnParticleDeathEvent += OnParticleDeath;
            particleToAdd.sprite.setPosition(position);

            particles.Add(particleToAdd);

        }
        private void SpawnParticle()
        {
            if (spawnMode == ParticleSpawnMode.Random)
            {
                AddParticleToList(Helper.GetRandomPos(minSpawningPoint.X, minSpawningPoint.Y, maxSpawningPoint.X, maxSpawningPoint.Y));
            }else if(spawnMode == ParticleSpawnMode.Burst)
            {
                for (int i = 0; i < particlesPerBurst; i++)
                {
                    AddParticleToList(Helper.GetRandomPos(minSpawningPoint.X, minSpawningPoint.Y, maxSpawningPoint.X, maxSpawningPoint.Y));
                }
            }
        }

        public void LoadContent(ContentManager contentManager)
        {
            particleTemplate.LoadContent(contentManager);
        }

        public void Update(GameTime gameTime)
        {
            particles.ToList().ForEach(p => p.Update(gameTime));
            if (!isEmmitting){ return; }
            timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if(timer <= 0) { timer = spawnfrequency; SpawnParticle();if (playOnce) { playOnce = false; isEmmitting = false; } if (!isLooping) { Stop(); } }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            particles.ForEach(p=>p.Draw(spriteBatch));
        }
    }
}

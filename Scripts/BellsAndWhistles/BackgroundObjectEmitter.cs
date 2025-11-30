using Core;
using Core.Components;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.BellsAndWhistles
{
    internal class BackgroundObjectEmitter
    {
        private BackgroundMovingObject[] objectHolder;
        private List<BackgroundMovingObject> currentObjectsOnScreen;
        private List<IComponent> sceneComponents;

        private float timer;
        private int maxTimeBetweenSpawns;
        private int minTimeBetweensSpawns;
        private float layerToSpawnObjectsAt;
        public BackgroundObjectEmitter(string pathOfBackgroundObjects, List<IComponent> sceneComponents,int minTimeBetweensSpawns, int maxTimeBetweenSpawns,float layerToSpawnObjectsAt = 0)
        {
            currentObjectsOnScreen = new List<BackgroundMovingObject>();
            this.objectHolder = FileWriter.ReadJson<BackgroundMovingObject[]>(pathOfBackgroundObjects, false);
            this.sceneComponents = sceneComponents;
            this.minTimeBetweensSpawns = minTimeBetweensSpawns;
            this.maxTimeBetweenSpawns = maxTimeBetweenSpawns;

            timer = 0;
            this.layerToSpawnObjectsAt = layerToSpawnObjectsAt;
        }
        private void OnObjectDeath(Object o,EventArgs e)
        {
            currentObjectsOnScreen.Remove(o as BackgroundMovingObject);
            sceneComponents.Remove(o as IComponent);
        }
        private void Spawn()
        {
            BackgroundMovingObject @object = objectHolder[ReferenceHolder.random.Next(0,objectHolder.Length)].GetCopy();
            //BackgroundMovingObject @object = objectHolder[1].GetCopy();
            currentObjectsOnScreen.Add(@object);

            //if this doesnt work, use events 
            sceneComponents.Add(@object);
            @object.OnDestroyEvent += OnObjectDeath;
            @object.PrepareObject();
            @object.movingSprite.layer = layerToSpawnObjectsAt;
            @object.LoadContent(Game1.contentManager);
        }
        private float GenerateNextWaitTime() => ReferenceHolder.random.Next(minTimeBetweensSpawns, maxTimeBetweenSpawns + 1);
        public void Update(GameTime gameTime)
        {
            timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if(timer <=0)
            {
                Spawn();
                timer = GenerateNextWaitTime();
            }
        }
    }
}

using Core.SceneManagement;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Scenes
{
    internal class SplashScreenScene : IScene
    {
        private const float splashScreenTotalShowTime = 2.5f;
        private float timer;
        public SplashScreenScene(string name, bool isActive = false, bool isDrawing = false) 
            : base(name, isActive, isDrawing)
        {
            timer = splashScreenTotalShowTime;
        }
        public override void Update(GameTime gameTime)
        {
            timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if(timer <= 0) { Game1.stateManager.SetActive(true, "mainMenuScene",true); }
            base.Update(gameTime);
        }

        public override void DrawText(SpriteBatch spriteBatch)
        {
            
        }

        public override void DrawUI(SpriteBatch spriteBatch)
        {
            
        }
    }
}

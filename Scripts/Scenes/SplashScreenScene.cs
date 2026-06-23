using Core.Components;
using Core.Debug;
using Core.SceneManagement;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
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
        private Sprite backdrop;
        public SplashScreenScene(string name, bool isActive = false, bool isDrawing = false) 
            : base(name, isActive, isDrawing)
        {
            timer = splashScreenTotalShowTime;
            backdrop = new Sprite(LineTool.pointTexture, "test", 0);
            backdrop.setPosition(new Vector2(0, 0));
            backdrop.SetScale(128);

            components.Add(backdrop);
        }
        public override void Update(GameTime gameTime)
        {
            timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if(timer <= 0) { Game1.stateManager.SetActive(true, "mainMenuScene",true); }
            base.Update(gameTime);
        }
        public override void LoadContent(ContentManager contentManager)
        {
            
            base.LoadContent(contentManager);
        }
        public override IScene SetActive(bool active)
        {
            components.ForEach(p => (p as IActive).SetActive(active));
            return base.SetActive(active);
        }
        public override void DrawText(SpriteBatch spriteBatch)
        {
            
        }

        public override void DrawUI(SpriteBatch spriteBatch)
        {
            
        }
    }
}

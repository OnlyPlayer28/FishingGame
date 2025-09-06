using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Components;
using Core.SceneManagement;
using Core.Debug;
using Core.Effects;
using System.Timers;
using Fishing;

namespace Core.SceneManagement
{
    internal class SceneEventArgs : EventArgs
    {
        public IScene currentScene;
    }
    
    internal class SceneManagement : IComponent
    {
#nullable enable
        public string? lastActiveScene { get; private set; } = "";
#nullable disable
        public List<IScene> gameStates { get; private set; }

        public IScene currentScene { get; private set; }
        public bool isAnyScenePaused { get; private set; }

        public EventHandler<SceneEventArgs> OnSceneChangedEvent { get; set; }

        private Line fadeRect;
        private System.Timers.Timer fadeTimer;
        private string sceneToSetAfterFade;
        private bool activeStateToSetAfterFade;
        private float fadeHalfTime = .7f;

        ~SceneManagement()
        {
            fadeTimer.Dispose();
        }
        public SceneManagement(Vector2 gameWindowSize,params IScene[] gameStates)
        {
            this.gameStates = gameStates.ToList();
            fadeRect = new Line(Vector2.Zero, gameWindowSize, Color.Black, 0);
            fadeRect.transparency = 0;
            fadeRect.isActive = false;

        }
        public void LoadContent(ContentManager contentManager)
        {
            fadeRect.LoadContent(contentManager);
            gameStates.ForEach(p => p.LoadContent(contentManager));
        }
        public void AddScenes(params IScene[] gameStates)
        {
            foreach (var item in gameStates)
            {
                this.gameStates.Add(item);
            }
        }
        public void PauseScene(string sceneToPause)
        {
            gameStates.Where(p => p.name == sceneToPause).FirstOrDefault().SetDrawing(true);
        }
        public void UnPauseAllScenes()
        {
            gameStates.ForEach(p => p.SetDrawing(false));
        }
        public SceneManagement SetActive(bool active, string sceneToSet,bool fade = true)
        {
            if (fade)
            {
                activeStateToSetAfterFade = active;
                sceneToSetAfterFade = sceneToSet;
                PauseScene(currentScene.name);

                fadeTimer = new System.Timers.Timer((fadeHalfTime*1000));
                fadeTimer.AutoReset = false;
                fadeTimer.Elapsed += OnFadeTimerEnd;
                fadeTimer.Start();
                fadeRect.isActive = true;

                fadeRect.transparency = 0;
                fadeRect.AddEffect(new FadeIn(fadeHalfTime, fadeRect, goBackToOriginalState: false));
                fadeRect.transparency = 1;
                fadeRect.AddEffect(new Fade(fadeHalfTime, fadeRect, goBackToOriginalState: false,startDelay:fadeHalfTime*2,setActiveDelegate:fadeRect.SetActive));
                fadeRect.transparency = 0;
                
            }
            else 
            {
                SwitchSceneActiveStates(sceneToSet, active);
            }
            return this;
        }
        private void SwitchSceneActiveStates(string sceneToSetActive,bool active)
        {
            UnPauseAllScenes();
            gameStates.ForEach(p => p.SetActive(false));
            currentScene = gameStates.First(p => p.name == sceneToSetActive);
            gameStates.First(p => p.name == sceneToSetActive).SetActive(active);
            OnSceneChangedEvent?.Invoke(this, new SceneEventArgs { currentScene = currentScene });
        }
        private void OnFadeTimerEnd(Object o,ElapsedEventArgs e)
        {
            SwitchSceneActiveStates(sceneToSetAfterFade, activeStateToSetAfterFade);
        }
        /// <summary>
        /// Set's the desired scene to either be active or not, the other active scenes are going to get paused, but still be drawn.
        /// </summary>
        /// <param name="active"></param>
        /// <param name="sceneToSet"></param>
        /// <returns></returns>
        public SceneManagement SetActiveAndPause(bool active, string sceneToSet)
        {
            if (active)
            {

                lastActiveScene = gameStates.Where(p => p.isActive).First().name;
                gameStates.Where(p => p.isActive).First().SetDrawing(true);
                isAnyScenePaused = true;
                SetActive(true, sceneToSet,false);
                gameStates.Where(p => p.name == lastActiveScene).FirstOrDefault().SetDrawing(true);
            }
            else
            {
                gameStates.Where(p => p.name==lastActiveScene).First().SetDrawing(false);
                SetActive(true, lastActiveScene== null ?gameStates.First().name:lastActiveScene,false);
                isAnyScenePaused = false;
                lastActiveScene= null;
            }
            OnSceneChangedEvent?.Invoke(this, new SceneEventArgs { currentScene = currentScene });
            return this;
        }
        public IScene GetGameState(string name)
        {
            return gameStates.Where(p=>p.name ==  name).FirstOrDefault();
        }

        public IScene GetGameState<T>(T gameState)
        {
            return gameStates.Where(p=>p.GetType()== typeof(T)).FirstOrDefault();
        }

        public IScene GetActiveGameState()
        {
            return gameStates.Where(p=>p.isActive).FirstOrDefault();
        }
        public T GetActiveGameState<T>()
        {
            return gameStates.Where(p => p.isActive).FirstOrDefault() is T obj? obj:default;
        }
        public  void Draw(SpriteBatch spriteBatch)
        {
            fadeRect?.Draw(spriteBatch);
            foreach (var item in gameStates)
            {
                if(item.isActive||item.isDrawing) { item.Draw(spriteBatch); }
            }
        }

        public  void  DrawUI(SpriteBatch spriteBatch)
        {
            foreach (var item in gameStates)
            {
                if ((item.isActive || item.isDrawing)) { (item).DrawUI(spriteBatch); }
            }
        }

        public void DrawText(SpriteBatch spriteBatch)
        {
            foreach (var item in gameStates)
            {
                if ((item.isActive || item.isDrawing)) { (item).DrawText(spriteBatch); }
            }
        }

        public  void Update(GameTime gameTime)
        {
            fadeRect.Update(gameTime);
            foreach (var item in gameStates)
            {
                if (item.isActive) { item.Update(gameTime); }
            }
        }
    }
}

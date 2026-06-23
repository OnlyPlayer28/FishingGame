using Core.Audio;
using Core.Components;
using Core.UI;
using Core.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Core.UI
{
    public class Canvas:INameable,IComponent,IActive
    {
        public List<IUIElement> elements { get; private set; }
        public List<ICLickable> clickableUI { get; private set; }
        public List<Text> textElements { get; private set; }
        public string name { get; set; }
        public bool isActive { get; set ; }
        public bool isDrawing { get; set ; }

        private Dictionary<string, List<IActive>> elementGroups;

        public Canvas( string name, bool isActive)
        {
            elementGroups = new Dictionary<string, List<IActive>>();
            InputManager.OnMouseClickEvent += OnMouseClick;
            this.elements = new List<IUIElement>();
            textElements = new List<Text>();
            clickableUI = new List<ICLickable>();
            this.name = name;
            this.isActive = isActive;
        }
        public IActive SetActive(bool active)
        {
            isActive = active;
            //dont add automatic activating and deactivating for UI. takes away too much control
            return this;
        }
        public void SetDrawing(bool drawing)
        {
            isDrawing = drawing;
        }
        public void OnMouseClick(Object sender,MouseInputEventArgs e)
        {

            if (InputManager.inputState == GameInputState.Gameplay||!isActive) {  return; }
            if(isDrawing) { return; }
            foreach (var item in clickableUI)
            {
                if (item.isActive&&InputManager.GetMouseRect().Intersects(Helper.GetRectFromVector2(item.position-item.origin,item.size)))
                {
                    if(elements.Any(
                        p=>p.isActive
                        && !p.ignoreMouseInput
                        && p.layer < item.layer
                        && Helper.GetRectFromVector2(p.position, p.size).Intersects(InputManager.GetMouseRect())))
                    {
                        break;
                    }
                    else
                    {
                        item.OnMouseClick();
                        break;
                    }
                }
            }

        }
        public void CreateElementGroup(string name)
        {
            elementGroups.Add(name, new List<IActive>());
        }
        public void AddElementsToGroup(string groupName,params IActive[] elements)
        {
            if (!elementGroups.ContainsKey(groupName)) { return; }
            elementGroups[groupName].AddRange(elements);
        }
        public void SetGroupElementsActive(string groupName,bool active)
        {
            if (!elementGroups.ContainsKey(groupName)) { return; }
            elementGroups[groupName].ForEach(p=>p.SetActive(active));
        }
        public void RemoveAllGroupElements(string groupName)
        {
            if (!elementGroups.ContainsKey(groupName)) { return; }
            elementGroups[groupName].ForEach(p => RemoveElement(p));
            elementGroups.Remove(groupName);
        }
        public bool IsElementInGroup(Object o, string groupName) => elementGroups[groupName].Contains(o);
        public List<IActive> GetGroupElements(string groupName) => elementGroups[groupName].ToList();
        public void LoadContent(ContentManager contentManager)
        {
            elements.ForEach(p=>p.LoadContent(contentManager));
            clickableUI.ForEach(p => p.LoadContent(contentManager));
            textElements.ForEach(p => p.LoadContent(contentManager));
        }
        public void AddElement<T>(string addToGroup = "None",params T[] elementsToAdd)
        {

            if (elementsToAdd is ICLickable[])
            {
                clickableUI.AddRange(elementsToAdd as ICLickable[]);
                clickableUI = clickableUI.OrderBy(p => p.layer).ToList();
            }
            else if (elementsToAdd is Text[])
            {
                textElements.AddRange(elementsToAdd as Text[]);
            }
            else if (elementsToAdd is IUIElement[])
            {
                elements.AddRange(elementsToAdd as IUIElement[]);
                elements = elements.OrderBy(p => p.layer).ToList();
            }
            else
            {
                return;
            }
            if (addToGroup != "None")
            {
                if (!elementGroups.ContainsKey(addToGroup))
                {
                    CreateElementGroup(addToGroup);
                }
                AddElementsToGroup(addToGroup, elementsToAdd as IActive[]);
            }
        }
        public void RemoveElement<T>(T element)
        {
            if(element is ICLickable)
            {
                clickableUI.Remove(element as ICLickable);
                clickableUI = clickableUI.OrderBy(p => p.layer).ToList();
                return;
            }
            if(element is Text)
            {
                textElements.Remove(element as Text);
                return;
            }
            if(element is IUIElement)
            {
                
                elements.Remove(element as IUIElement);
                elements = elements.OrderBy(p => p.layer).ToList();
                return;
            }
        }

        [Obsolete("Use method AddElement instead")]
        public  void AddClickableElement (params ICLickable[] clickable)
        {
           clickableUI.AddRange(clickable);
           clickableUI =  clickableUI.OrderBy(p => p.layer).ToList();
        }
        [Obsolete("Use method AddElement instead")]
        public void AddTextElement(params Text[] texToAdd)
        {
            textElements.AddRange(texToAdd);
        }
        [Obsolete("Use method AddElement instead")]
        public void AddUIELement(params IUIElement[] uIElement)
        {
            elements.AddRange(uIElement);
            elements = elements.OrderBy(p => p.layer).ToList();
        }

        public void Update(GameTime gameTime)
        {
            if(isActive)
            {
                // this comment is most likely obsolete, right? idk, it works fine, without implementing those changes...
                //Add checking for mouseHover so that gameInput state can be set to semi UI.Also IClickable should register only if the input state is semiUI or UI.
                //So that should be implemented

                foreach (var item in clickableUI)
                {
                    if (item.isActive)
                    {
                        item.Update(gameTime);
                    }
                }
                foreach (var item in clickableUI)
                {
                    if (!item.isActive) { continue; }
                    if (InputManager.GetMouseRect().Intersects(Helper.GetRectFromVector2(item.position, item.size)))
                    {
                        if (clickableUI.Any(p => p!= item&&p.isActive && p.layer < item.layer && Helper.GetRectFromVector2(p.position, p.size).Intersects(InputManager.GetMouseRect())))
                        {
                            break;
                        }
                        else
                        {
                            item.OnMouseOver(this, EventArgs.Empty);
                        }
                        break;
                    }
                }
                foreach (var item in elements)
                {
                    if (item.isActive)
                    {
                        item.Update(gameTime);
                    }
                }

                if (InputManager.inputState != GameInputState.UI&&(elements.Any(p=>p.isActive&&InputManager.GetMouseRect().Intersects(Helper.GetRectFromVector2(p.position,p.size)))|| clickableUI.Any(p =>p.isActive&&InputManager.GetMouseRect().Intersects(Helper.GetRectFromVector2(p.position, p.size)))))
                {
                    InputManager.inputState = GameInputState.SemiUI;
                }
                else
                {
                    InputManager.inputState = GameInputState.Gameplay;
                }

            }
        }
        public void DrawText(SpriteBatch spriteBatch)
        {
            if (isActive || isDrawing)
            {
                foreach (var item in textElements)
                {
                    if (item.isActive)
                    {
                        item.Draw(spriteBatch);
                    }
                }
                foreach (var item in clickableUI)
                {
                    if(item.isActive&&item is Button button)
                    {
                        button.DrawText(spriteBatch);
                    }
                }
            }
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            if (isActive||isDrawing)
            {
                foreach (var item in elements)
                {
                    if (item.isActive) { item.Draw(spriteBatch); }
                }
                foreach (var item in clickableUI)
                {
                    if (item.isActive) { item.Draw(spriteBatch); }
                }
            }
        }
    }
}

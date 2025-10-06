using Core;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Fishing.Scripts.Ambience
{
    internal class AmbienceManager
    {
        private static Gradient skyboxGradient;
        public static float hourProgressionNormalized;
        public static Color currentSkyboxColor;
        public static Color currentSkyboxColorStart;
        public static Color currentSkyboxColorEnd;
        private static int lowestColorIndex;
        private static int highestColorIndex=1;
        public static bool cooldown;
        private static float timer=.1f;
        static AmbienceManager()
        {
            skyboxGradient = new Gradient(new Color[]
            {
                new Color(16,20,31),
                new Color(16,20,31),
                new Color(16,20,31),
                new Color(23,32,56),
                new Color(37,58,94),
                new Color(232,193,112),
                new Color(164,221,219),
                new Color(164,221,219),
                new Color(164,221,219),
                new Color(164,221,219),
                new Color(164,221,219),
                new Color(164,221,219),
                new Color(164,221,219),
                new Color(164,221,219),
                new Color(164,221,219),
                new Color(164,221,219),
                new Color(164,221,219),
                new Color(218,134,64),
                new Color(207,87,60),
                new Color(165,48,48),
                new Color(164,221,219),
                new Color(37,58,94),
                new Color(23,32,56),
                new Color(16,20,31),
                new Color(16,20,31),
                new Color(16,20,31)
            });
            DayNightSystem.OnHourPassEvent += OnHourPass;
            lowestColorIndex = DayNightSystem.currentHour - 1;
            highestColorIndex = DayNightSystem.currentHour ==skyboxGradient.colors.Length?0:DayNightSystem.currentHour;
        }
        private static void OnHourPass(Object o,DateEventArgs e)
        {
            lowestColorIndex++;
            highestColorIndex++;
            if (highestColorIndex == skyboxGradient.colors.Length) { highestColorIndex = 0; }
            if (lowestColorIndex ==skyboxGradient.colors.Length) { lowestColorIndex = 0; }
            cooldown = true;

            currentSkyboxColor = skyboxGradient.colors[lowestColorIndex];
            currentSkyboxColorStart = skyboxGradient.colors[lowestColorIndex];
            currentSkyboxColorEnd = skyboxGradient.colors[highestColorIndex];
        }
        public static void Update(GameTime gameTime)
        {
            if (!cooldown)
            {
                currentSkyboxColor = skyboxGradient.BlendColors(lowestColorIndex, highestColorIndex, hourProgressionNormalized);
            }
            else
            {
                currentSkyboxColor = skyboxGradient.colors[lowestColorIndex];
                timer -=(float)gameTime.ElapsedGameTime.TotalSeconds;
                if (timer <= 0)
                {
                    timer = .1f;
                    cooldown = false;
                }
            }
            hourProgressionNormalized = (float)(DayNightSystem.currentMinutes) / (60f);
        }
    }
}

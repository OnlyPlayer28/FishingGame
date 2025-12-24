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
        public static Color currentCloudsColor;

        private static Color cloudDayTimeColor = Color.White;
        private static Color cloudNighTimeColor = new Color(57, 74, 80);

        private static Color cloudColorToBlendInto;

        private static Point cloudColorChangeHour = new Point(6, 19);

        private static int lowestColorIndex;
        private static int highestColorIndex=1;
        public static bool cooldown;
        private static float timer=.1f;
        private static bool isBlendingCloudColor = false;
        private static float cloudBlendTime = 1f;
        private static float cloudTimer = cloudBlendTime;
        static AmbienceManager()
        {
            skyboxGradient = new Gradient(new Color[]
            {
                new Color(16,20,31),
                new Color(16,20,31),
                new Color(16,20,31),
                new Color(23,32,56),
                new Color(37,58,94),
                new Color(218,134,64),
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
                new Color(218,134,64),
                new Color(207,87,60),
                new Color(165,48,48),
                new Color(37,58,94),
                new Color(23,32,56),
                new Color(16,20,31),
                new Color(16,20,31)
            });
            DayNightSystem.OnHourPassEvent += OnHourPass;
            lowestColorIndex = DayNightSystem.currentHour - 1;
            highestColorIndex = DayNightSystem.currentHour ==skyboxGradient.colors.Length?0:DayNightSystem.currentHour;
            SetCloudColor(DayNightSystem.GetCurrentDate());
        }
        private static void OnHourPass(Object o,DateEventArgs e)
        {
            if (e.date.hours != cloudColorChangeHour.X && e.date.hours != cloudColorChangeHour.Y) { SetCloudColor(e.date); }
            lowestColorIndex = e.date.hours;
            highestColorIndex= e.date.hours+1;
            if (highestColorIndex >= skyboxGradient.colors.Length) { highestColorIndex = 0; }
            if (lowestColorIndex >=skyboxGradient.colors.Length) { lowestColorIndex = 0; }
            if(e.date.hours == cloudColorChangeHour.X) { isBlendingCloudColor = true; cloudColorToBlendInto = cloudDayTimeColor; }
            if(e.date.hours == cloudColorChangeHour.Y) { isBlendingCloudColor = true; cloudColorToBlendInto = cloudNighTimeColor; }
            cooldown = true;

            currentSkyboxColor = skyboxGradient.colors[lowestColorIndex];
        }
        private static void SetCloudColor(DateHolder date)
        {
            currentCloudsColor = (date.hours >= cloudColorChangeHour.X && date.hours <= cloudColorChangeHour.Y) ? cloudDayTimeColor : cloudNighTimeColor;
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
            if (isBlendingCloudColor)
            {
                currentCloudsColor = Helper.Blend(cloudColorToBlendInto, currentCloudsColor, (float)cloudTimer / (float)cloudBlendTime);
                cloudTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (cloudTimer <= 0)
                {
                    cloudTimer = cloudBlendTime;
                    isBlendingCloudColor = false;
                }
            }
            hourProgressionNormalized = (float)(DayNightSystem.currentMinutes) / (60f);
        }
    }
}

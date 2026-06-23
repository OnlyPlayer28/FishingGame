using Fishing.Scripts.SaveSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Deliveries
{
    public static class DeliveryManager
    {
        private static Delivery? currentDelivery = null;
        public static int? daysRemainingOnCurrentDelivery { get; private set; } = null;

        private const float chanceForNewDeliveryAppearing = .2f;
        private static int minTimeBetweenDeliveries = 2;
        private static int currentTimeBetweenDeliveries = 0;

        static DeliveryManager()
        {
            DayNightSystem.OnNewDayEvent += OnDayPassed;
            DayNightSystem.OnHourPassEvent += OnHourPass;
        }
        private static void OnSaveLoaded(Object o,SaveFileEventArgs e)
        {
            currentTimeBetweenDeliveries = 0;
            currentDelivery = null;
            daysRemainingOnCurrentDelivery = null;

            //currentDelivery = e.saveFile.
            
        }
        //cancel current delivery when loading save!!!!!!
        private static void OnDayPassed(Object o,DateEventArgs e)
        {
            
        }
        private static void OnHourPass(Object o, DateEventArgs e)
        {

        }
        private static void GenerateNewDelivery()
        {

        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Restaurant.Customers
{
    internal struct CustomerPersonality
    {
        public string personalityName;
        public int minTipAmount;
        public int maxTipAmount;
        public int[] foodPreferences;
        public int maxWaitTimeBeforeLeave;
        public float chanceToSpawn;

        public CustomerPersonality(string personalityName,int minTipAmount,int maxTipAmount, int[] foodPreferences,int maxWaitTimeBeforeLeave,float chanceToSpawn)
        {
            this.personalityName = personalityName;
            this.minTipAmount = minTipAmount;
            this.maxTipAmount = maxTipAmount;
            this.foodPreferences = foodPreferences;
            this.maxWaitTimeBeforeLeave = maxWaitTimeBeforeLeave;
        }
    }
}

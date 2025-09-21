using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Newspaper
{
    public enum StockType
    {
        Constant,
        Special
    }
    public class NewspaperInventoryData
    {
        [JsonRequired]
        private int[] constantStock;
        [JsonRequired]
        private int[] specialStock;
        [JsonRequired]
        private int[] saleSlotDiscountSizeByItemRarity;

        public NewspaperInventoryData(int[] constantStock,int[] specialStock,int[] saleSlotDiscountSizeByItemRarity)
        {
            this.constantStock = constantStock;
            this.specialStock = specialStock;
            this.saleSlotDiscountSizeByItemRarity =saleSlotDiscountSizeByItemRarity;
        }
        public int[] GetRandomStock(int numberOfItems,StockType stockType,Random random)
        {
            int[] @object=new int[numberOfItems];
            int[] stockToUse = stockType is StockType.Constant?constantStock:specialStock;
            for (int i = 0; i < numberOfItems; i++)
            {
                @object[i] = stockToUse.TakeWhile(p=>!@object.Contains(p)).ToArray()[random.Next(stockToUse.Length)];
            }
            return @object;
        }
    }
}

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
        [JsonRequired]
        public float specialStockMarkup { get;private set; }

        public NewspaperInventoryData(int[] constantStock,int[] specialStock,int[] saleSlotDiscountSizeByItemRarity,float specialStockMarkup)
        {
            this.constantStock = constantStock;
            this.specialStock = specialStock;
            this.saleSlotDiscountSizeByItemRarity =saleSlotDiscountSizeByItemRarity;
            this.specialStockMarkup = specialStockMarkup;
        }
        public int GetStockCount(StockType stockType)
        {
            switch (stockType)
            {
                case StockType.Constant:
                    return constantStock.Length;
                case StockType.Special:
                    return specialStock.Length;
                default:
                    return -1;
            }
        }
        public int[] GetRandomStock(int numberOfItems,StockType stockType,Random random)
        {
            int[] @object=new int[numberOfItems];
            List<int> stockToUse = stockType is StockType.Constant?constantStock.ToList():specialStock.ToList();
            for (int i = 0; i < numberOfItems; i++)
            {
                @object[i] = stockToUse[random.Next(0, stockToUse.Count)];
                stockToUse.Remove(@object[i]);
            }
            return @object;
        }
    }
}

using System;

namespace WSUniversalLib
{
    public class Calculation
    {
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            if (count <= 0 || price <= 0 || discount < 0 || discount >= 100)
            {
                return -1;
            }

            double categoryCoeff;
            switch (categoryId)
            {
                case 1:
                    categoryCoeff = 2.3;
                    break;
                case 2:
                    categoryCoeff = 4.5;
                    break;
                default:
                    return -1;
            }

            double lossPercent;
            switch (supplierId)
            {
                case 1:
                    lossPercent = 0.001;
                    break;
                case 2:
                    lossPercent = 0.005; 
                    break;
                default:
                    return -1;
            }

            // 1. Базовый объем закупки
            double priceWithDiscount = (double)price * (1.0 - (double)discount / 100.0);
            double baseVolume = count * priceWithDiscount * categoryCoeff;

            // 2. Увеличение объема с учетом процента потерь
            double totalVolume = baseVolume / (1.0 - lossPercent);

            // 3. Округление до ближайшего большего целого
            return (int)Math.Ceiling(totalVolume);
        }
    }
}

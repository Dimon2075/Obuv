using Obuv;
using System.Linq;

namespace Obuv
{
    public partial class Orders
    {
        public string ArticlesText
        {
            get
            {
                if (OrderItems == null || !OrderItems.Any())
                    return "Нет товаров";

                return string.Join(", ", OrderItems.Select(oi => $"{oi.Article} ({oi.Quantity} шт.)"));
            }
        }

        public string DeliveryDateText => DeliveryDate.ToString("dd.MM.yyyy");
        public string OrderDateText => OrderDate.ToString("dd.MM.yyyy");
    }
}

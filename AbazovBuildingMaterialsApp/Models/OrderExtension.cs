using System.Linq;

namespace AbazovBuildingMaterialsApp
{
    public partial class Order
    {
        public string OrderArticles
        {
            get
            {
                if (OrderProduct == null || !OrderProduct.Any())
                    return "Нет товаров";
                return string.Join(", ", OrderProduct.Select(op => $"{op.Product.Article} ({op.Quantity} шт.)"));
            }
        }
    }
}

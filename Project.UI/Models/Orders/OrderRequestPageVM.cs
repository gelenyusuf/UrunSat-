using Project.ENTITIES.Models;
using Project.UI.Models.QuterRequestModels;

namespace Project.UI.Models.Orders
{
    public class OrderRequestPageVM
    {

        public Order Order { get; set; }

        public PaymentRequestModel PaymentRequestModel { get; set; }
    }
}

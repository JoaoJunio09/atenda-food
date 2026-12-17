using AtendaFood.Models.enums;

namespace AtendaFood.Models
{
    public class Order
    {

        public int Id { get; set; }
        public string Client { get; set; }
        public OrderStatus Status { get; set; }
    }
}

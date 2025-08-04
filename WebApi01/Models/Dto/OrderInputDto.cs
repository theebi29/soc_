using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApi01.Models.Dto
{
    // Models/Dto/OrderInputDto.cs
    public class OrderItemDto
    {
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class OrderInputDto
    {
        public int CustomerID { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }

}
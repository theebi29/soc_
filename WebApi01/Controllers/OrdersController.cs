using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Http;
using WebApi01.Models;
using WebApi01.Models.Dto;

namespace WebApi01.Controllers
{
    // Controllers/OrdersController.cs
    [RoutePrefix("api/orders")]
    public class OrdersController : ApiController
    {
        private GadgetHubEntities db = new GadgetHubEntities();

        [HttpPost]
        [Route("create")]
        public IHttpActionResult CreateOrder([FromBody] OrderInputDto input)
        {
            if (input == null || input.Items == null || !input.Items.Any())
                return BadRequest("Invalid order data.");

            var order = new Order
            {
                CustomerID = input.CustomerID,
                OrderDate = DateTime.Now,
                Status = "Pending",
                TotalAmount = input.Items.Sum(i => i.Quantity * i.UnitPrice),
                OrderItems = new List<OrderItem>()
            };

            foreach (var item in input.Items)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });
            }

            db.Orders.Add(order);
            db.SaveChanges();

            return Ok(new { Message = "Order created successfully", OrderID = order.OrderID });
        }
    }

}

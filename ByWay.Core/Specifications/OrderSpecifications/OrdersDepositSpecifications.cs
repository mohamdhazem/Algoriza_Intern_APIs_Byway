using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.OrderSpecifications
{
    public class OrdersDepositSpecifications : BaseSpecifications<Order>
    {
        public OrdersDepositSpecifications() : base (o => o.Date.Month == DateTime.Now.Month && o.Date.Year == DateTime.Now.Year)
        {
            
        }
    }
}

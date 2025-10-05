using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.CartSpecifications
{
    public class CartSpecifications : BaseSpecifications<Cart>
    {
        public CartSpecifications(string userId) : base (c => c.UserId == userId)
        {
            
            
        }
    }
}

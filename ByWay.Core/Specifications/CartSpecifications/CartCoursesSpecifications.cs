using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.CartSpecifications
{
    public class CartCoursesSpecifications : BaseSpecifications<CartCourse>
    {
        public CartCoursesSpecifications(int cartId) :
                base(c => c.CartId == cartId)
        {

        }
    }
}

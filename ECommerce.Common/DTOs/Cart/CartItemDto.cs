using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Common.DTOs.Cart
{
    public class CartItemDto
    {
        [Required]
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}

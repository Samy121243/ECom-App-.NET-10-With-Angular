using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace E_Com.Core.Entities.Product
{
    public class Photo:BaseEntity<int>
    {
        public string ImageName { get; set; }

        public int ProductId { get; set; }

        //[ForeignKey(nameof(ProductId))]
        //public virtual Product Product { get; set; }

    }
}

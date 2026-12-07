namespace MarvelBoots.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ProductSizes
    {
        [Key]
        public int IdProductSize { get; set; }

        public int ProductId { get; set; }

        public decimal ProductSize { get; set; }

        public int StockCurrent { get; set; }

        public int StockDefault { get; set; }

        public virtual Products Products { get; set; }
    }
}

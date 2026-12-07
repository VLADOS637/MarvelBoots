namespace MarvelBoots.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class OrderItems
    {
        [Key]
        public int IdOrderItem { get; set; }

        public int OrderId { get; set; }

        public int CategoryId { get; set; }

        public int NameProductId { get; set; }

        public int ProductionId { get; set; }

        public int Size { get; set; }

        public int Quantity { get; set; }

        public int UnitPrice { get; set; }

        public virtual Categories Categories { get; set; }

        public virtual Orders Orders { get; set; }

        public virtual Productions Productions { get; set; }

        public virtual ProductNames ProductNames { get; set; }

        public bool isNew => IdOrderItem == 0;
    }
}

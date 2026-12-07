namespace MarvelBoots.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Products
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Products()
        {
            ProductSizes = new HashSet<ProductSizes>();
        }

        [Key]
        public int IdProduct { get; set; }

        public int CategoryId { get; set; }

        public int SubcategoryId { get; set; }

        [Required]
        [StringLength(50)]
        public string Image { get; set; }

        public int ProductNameId { get; set; }

        public int ProductionId { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [StringLength(500)]
        public string Compositon { get; set; }

        public int Price { get; set; }

        public virtual Categories Categories { get; set; }

        public virtual Productions Productions { get; set; }

        public virtual ProductNames ProductNames { get; set; }

        public virtual Subcategories Subcategories { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ProductSizes> ProductSizes { get; set; }
    }
}

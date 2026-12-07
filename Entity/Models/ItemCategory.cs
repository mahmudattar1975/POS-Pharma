using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Category master (dbo.Categories), three-level via ParentCategoryID self-FK.
    [Table("Categories")]
    public class ItemCategory
    {
        [Key]
        public int CategoryID { get; set; }

        [Required, MaxLength(50)]
        public string CategoryCode { get; set; } = default!;

        [Required, MaxLength(150)]
        public string CategoryNameAr { get; set; } = default!;

        [Required, MaxLength(150)]
        public string CategoryNameEn { get; set; } = default!;

        public int? ParentCategoryID { get; set; }

        [ForeignKey(nameof(ParentCategoryID))]
        public ItemCategory? Parent { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<ItemCategory> Children { get; set; } = new List<ItemCategory>();

        public ICollection<Item> ItemsMain { get; set; } = new List<Item>();

        public ICollection<Item> ItemsSub { get; set; } = new List<Item>();
    }
}

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Singleton (Id = 1) trigger-maintained catalogue version for GET /api/items
    // revalidation in the React app server: AFTER triggers on dbo.items/ItemBarcodes
    // bump Version per statement and maintain the row counters. Owned by the React
    // app's migration 20261205140000_catalogue_version; mirrored here for completeness.
    [Table("CatalogueVersion")]
    public class CatalogueVersion
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public byte Id { get; set; }

        public long Version { get; set; }

        public long ItemsCount { get; set; }

        public long AliasesCount { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}

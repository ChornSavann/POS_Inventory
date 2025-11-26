using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace POS_Inventory.Models
{
    public class Units
    {
        public int Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }
        [Column("Base_Unit")]
        public int? BaseUnitId { get; set; }

        [ForeignKey("BaseUnitId")]
        
        public Units ?BaseUnit { get; set; }

        public string ?Operation { get; set; }        // * or /

        public decimal? OperationValue { get; set; }

        public string ?Note { get; set; }

        public bool IsDelete { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}

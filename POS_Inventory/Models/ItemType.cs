using System.ComponentModel.DataAnnotations;

namespace POS_Inventory.Models
{
    public class ItemType
    {
        [Key]
        public int Id { get; set; }
        public string ItemtypeName { get; set; } = "";
        public string Note { get; set; }="";
        //public ICollection<ItemType> ?Items { get; set; }
    }
}

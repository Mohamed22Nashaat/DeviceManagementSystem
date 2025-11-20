namespace DeviceManagementSystem.Models
{
    public class CategoryProperty
    {
        public int CategoryId { get; set; }
        public int PropertyItemId { get; set; }

        public virtual Category Category { get; set; }
        public virtual PropertyItem PropertyItem { get; set; }
    }
}
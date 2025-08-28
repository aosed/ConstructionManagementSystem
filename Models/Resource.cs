
namespace ConstructionManagementSystem.Models
{
    // كلاس الموارد
    public class Resource
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public string Unit { get; set; } = "";

        // قائمة الاستخدامات لهذا المورد
        public List<ResourceUsage> Usages { get; set; } = new List<ResourceUsage>();
    }

}
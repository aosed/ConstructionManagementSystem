
namespace ConstructionManagementSystem.Models
{
    // كلاس استخدام الموارد
    public class ResourceUsage
    {
        public int Id { get; set; }
        public decimal QuantityUsed { get; set; }
        public DateTime UsageDate { get; set; }

        // رقم المورد
        public int ResourceId { get; set; }

        // المورد المستخدم
        public Resource Resource { get; set; } = null!;

        // رقم المهمة
        public int TaskId { get; set; }

        // المهمة التي استخدمت هذا المورد
        public ProjectTask Task { get; set; } = null!;
    }

}
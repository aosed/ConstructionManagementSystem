
namespace ConstructionManagementSystem.Models
{
    // كلاس المهام
    public class ProjectTask
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "لم تبدأ";

        // رقم المشروع الذي تنتمي له هذه المهمة
        public int ProjectId { get; set; }

        // المشروع الذي تنتمي له هذه المهمة
        public ConstructionProject Project { get; set; } = null!;

        // رقم الموظف المسؤول عن هذه المهمة
        public int? EmployeeId { get; set; }

        // الموظف المسؤول
        public Employee? Employee { get; set; }

        // قائمة الموارد المستخدمة في هذه المهمة
        public List<ResourceUsage> UsedResources { get; set; } = new List<ResourceUsage>();
    }
}

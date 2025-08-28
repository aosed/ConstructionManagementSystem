namespace ConstructionManagementSystem.Models
{
    // كلاس مشروع 
    public class ConstructionProject
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Budget { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "جديد";

        // قائمة المهام في هذا المشروع
        public List<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();

        // قائمة الموظفين في هذا المشروع
        public List<Employee> Employees { get; set; } = new List<Employee>();

        // قائمة المعاملات المالية
        public List<PaymentTransaction> Transactions { get; set; } = new List<PaymentTransaction>();
    }
}

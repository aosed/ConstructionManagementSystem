
namespace ConstructionManagementSystem.Models
{

    // كلاس الموظفين
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Role { get; set; } = "";

        // رقم المشروع الحالي
        public int? ProjectId { get; set; }

        // المشروع الحالي
        public ConstructionProject? Project { get; set; }

        // المهام المسندة لهذا الموظف
        public List<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();

        // خاصية للحصول على الاسم الكامل
        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }
    }


}
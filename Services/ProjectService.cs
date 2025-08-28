using ConstructionManagementSystem.Data;
using ConstructionManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ConstructionManagementSystem.Services
{

    // كلاس الوظائف الأساسية 
    public class ProjectManager
    {
        private readonly MyDatabase database;

        public ProjectManager()
        {
            database = new MyDatabase();
            // التأكد من إنشاء قاعدة البيانات
            database.Database.EnsureCreated();
        }

        // وظيفة إنشاء البيانات الأولية
        public void CreateInitialData()
        {
            Console.WriteLine("إنشاء البيانات الأولية...");

            // إنشاء مشروع واحد
            var project = new ConstructionProject
            {
                Name = "بناء فيلا صغيرة",
                Budget = 100000,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(3),
                Status = "قيد العمل"
            };
            database.Projects.Add(project);
            database.SaveChanges();

            // إنشاء موظف واحد
            var employee = new Employee
            {
                FirstName = "محمد",
                LastName = "أحمد",
                Role = "مهندس",
                ProjectId = project.Id
            };
            database.Employees.Add(employee);
            database.SaveChanges();

            // إنشاء مهمتين
            var task1 = new ProjectTask
            {
                Name = "حفر الأساسات",
                Description = "حفر وتجهيز الأساسات",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(10),
                Status = "قيد العمل",
                ProjectId = project.Id,
                EmployeeId = employee.Id
            };

            var task2 = new ProjectTask
            {
                Name = "بناء الجدران",
                Description = "بناء الجدران الخارجية",
                StartDate = DateTime.Now.AddDays(10),
                EndDate = DateTime.Now.AddDays(25),
                Status = "لم تبدأ",
                ProjectId = project.Id,
                EmployeeId = employee.Id
            };

            database.Tasks.Add(task1);
            database.Tasks.Add(task2);
            database.SaveChanges();

            // إنشاء بعض الموارد
            var cement = new Resource
            {
                Name = "إسمنت",
                Description = "إسمنت للبناء",
                Quantity = 100,
                UnitCost = 25,
                Unit = "كيس"
            };

            var bricks = new Resource
            {
                Name = "طوب",
                Description = "طوب أحمر للبناء",
                Quantity = 1000,
                UnitCost = 1,
                Unit = "قطعة"
            };

            database.Resources.Add(cement);
            database.Resources.Add(bricks);
            database.SaveChanges();

            // تسجيل استخدام مورد واحد
            var usage = new ResourceUsage
            {
                ResourceId = cement.Id,
                TaskId = task1.Id,
                QuantityUsed = 10,
                UsageDate = DateTime.Now
            };
            database.ResourceUsages.Add(usage);
            database.SaveChanges();

            // إضافة معاملة مالية واحدة
            var transaction = new PaymentTransaction
            {
                ProjectId = project.Id,
                TransactionType = "دخل",
                Amount = 30000,
                TransactionDate = DateTime.Now,
                Description = "دفعة من العميل"
            };
            database.PaymentTransactions.Add(transaction);
            database.SaveChanges();

            Console.WriteLine("تم إنشاء البيانات الأولية بنجاح!");
        }

        // وظيفة إضافة مشروع جديد
        public void AddNewProject()
        {
            Console.WriteLine("=== إضافة مشروع جديد ===");

            Console.Write("اسم المشروع: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("الميزانية: ");
            decimal budget = Convert.ToDecimal(Console.ReadLine());

            var newProject = new ConstructionProject
            {
                Name = name,
                Budget = budget,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(2),
                Status = "جديد"
            };

            database.Projects.Add(newProject);
            database.SaveChanges();

            Console.WriteLine($"تم إضافة المشروع '{name}' بنجاح!");
        }

        // وظيفة تعديل ميزانية مشروع
        public void UpdateProjectBudget()
        {
            ShowAllProjects();

            Console.Write("رقم المشروع: ");
            int id = Convert.ToInt32(Console.ReadLine());

            var project = database.Projects.Find(id);
            if (project == null)
            {
                Console.WriteLine("المشروع غير موجود!");
                return;
            }

            Console.WriteLine($"الميزانية الحالية: {project.Budget}");
            Console.Write("الميزانية الجديدة: ");
            decimal newBudget = Convert.ToDecimal(Console.ReadLine());

            project.Budget = newBudget;
            database.SaveChanges();

            Console.WriteLine("تم تحديث الميزانية!");
        }

        // وظيفة إضافة مهمة جديدة
        public void AddNewTask()
        {
            ShowAllProjects();

            Console.Write("رقم المشروع: ");
            int projectId = Convert.ToInt32(Console.ReadLine());

            var project = database.Projects.Find(projectId);
            if (project == null)
            {
                Console.WriteLine("المشروع غير موجود!");
                return;
            }

            Console.Write("اسم المهمة: ");
            string taskName = Console.ReadLine() ?? "";

            Console.Write("وصف المهمة: ");
            string description = Console.ReadLine() ?? "";

            var newTask = new ProjectTask
            {
                Name = taskName,
                Description = description,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(7),
                Status = "لم تبدأ",
                ProjectId = projectId
            };

            database.Tasks.Add(newTask);
            database.SaveChanges();

            Console.WriteLine("تم إضافة المهمة بنجاح!");
        }

        // وظيفة تحديث حالة المهمة
        public void UpdateTaskStatus()
        {
            ShowAllTasks();

            Console.Write("رقم المهمة: ");
            int taskId = Convert.ToInt32(Console.ReadLine());

            var task = database.Tasks.Find(taskId);
            if (task == null)
            {
                Console.WriteLine("المهمة غير موجودة!");
                return;
            }

            Console.WriteLine("اختر الحالة الجديدة:");
            Console.WriteLine("1. لم تبدأ");
            Console.WriteLine("2. قيد العمل");
            Console.WriteLine("3. مكتملة");

            Console.Write("اختيارك: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    task.Status = "لم تبدأ";
                    break;
                case 2:
                    task.Status = "قيد العمل";
                    break;
                case 3:
                    task.Status = "مكتملة";
                    break;
                default:
                    Console.WriteLine("اختيار غير صحيح!");
                    return;
            }

            database.SaveChanges();
            Console.WriteLine("تم تحديث حالة المهمة!");
        }

        // وظيفة تعيين موظف لمشروع
        public void AssignEmployeeToProject()
        {
            ShowAllEmployees();

            Console.Write("رقم الموظف: ");
            int employeeId = Convert.ToInt32(Console.ReadLine());

            ShowAllProjects();

            Console.Write("رقم المشروع: ");
            int projectId = Convert.ToInt32(Console.ReadLine());

            var employee = database.Employees.Find(employeeId);
            var project = database.Projects.Find(projectId);

            if (employee == null || project == null)
            {
                Console.WriteLine("الموظف أو المشروع غير موجود!");
                return;
            }

            employee.ProjectId = projectId;
            database.SaveChanges();

            Console.WriteLine($"تم تعيين {employee.FullName} للمشروع {project.Name}");
        }

        // وظيفة إضافة مورد جديد
        public void AddNewResource()
        {
            Console.WriteLine("=== إضافة مورد جديد ===");

            Console.Write("اسم المورد: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("الوصف: ");
            string description = Console.ReadLine() ?? "";

            Console.Write("الكمية: ");
            decimal quantity = Convert.ToDecimal(Console.ReadLine());

            Console.Write("سعر الوحدة: ");
            decimal unitCost = Convert.ToDecimal(Console.ReadLine());

            Console.Write("الوحدة (كيس، متر، قطعة): ");
            string unit = Console.ReadLine() ?? "";

            var newResource = new Resource
            {
                Name = name,
                Description = description,
                Quantity = quantity,
                UnitCost = unitCost,
                Unit = unit
            };

            database.Resources.Add(newResource);
            database.SaveChanges();

            Console.WriteLine("تم إضافة المورد بنجاح!");
        }

        // وظيفة تسجيل استخدام مورد
        public void UseResource()
        {
            ShowAllResources();

            Console.Write("رقم المورد: ");
            int resourceId = Convert.ToInt32(Console.ReadLine());

            ShowAllTasks();

            Console.Write("رقم المهمة: ");
            int taskId = Convert.ToInt32(Console.ReadLine());

            Console.Write("الكمية المستخدمة: ");
            decimal usedQuantity = Convert.ToDecimal(Console.ReadLine());

            var resource = database.Resources.Find(resourceId);
            var task = database.Tasks.Find(taskId);

            if (resource == null || task == null)
            {
                Console.WriteLine("المورد أو المهمة غير موجودة!");
                return;
            }

            if (resource.Quantity < usedQuantity)
            {
                Console.WriteLine("الكمية المطلوبة أكبر من المتاحة!");
                return;
            }

            // تسجيل الاستخدام
            var usage = new ResourceUsage
            {
                ResourceId = resourceId,
                TaskId = taskId,
                QuantityUsed = usedQuantity,
                UsageDate = DateTime.Now
            };

            // تقليل الكمية المتاحة
            resource.Quantity -= usedQuantity;

            database.ResourceUsages.Add(usage);
            database.SaveChanges();

            Console.WriteLine("تم تسجيل استخدام المورد!");
        }

        // وظيفة تسجيل معاملة مالية
        public void AddTransaction()
        {
            ShowAllProjects();

            Console.Write("رقم المشروع: ");
            int projectId = Convert.ToInt32(Console.ReadLine());

            var project = database.Projects.Find(projectId);
            if (project == null)
            {
                Console.WriteLine("المشروع غير موجود!");
                return;
            }

            Console.WriteLine("نوع المعاملة:");
            Console.WriteLine("1. دخل (من العميل)");
            Console.WriteLine("2. مصروف (للمقاولين)");

            Console.Write("اختيارك: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            string type = choice == 1 ? "دخل" : "مصروف";

            Console.Write("المبلغ: ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            Console.Write("الوصف: ");
            string description = Console.ReadLine() ?? "";

            var transaction = new PaymentTransaction
            {
                ProjectId = projectId,
                TransactionType = type,
                Amount = amount,
                TransactionDate = DateTime.Now,
                Description = description
            };

            database.PaymentTransactions.Add(transaction);
            database.SaveChanges();

            Console.WriteLine("تم تسجيل المعاملة المالية!");
        }

        // عرض جميع المشاريع
        public void ShowAllProjects()
        {
            var projects = database.Projects.ToList();

            Console.WriteLine("\n=== جميع المشاريع ===");
            foreach (var project in projects)
            {
                Console.WriteLine($"الرقم: {project.Id} - الاسم: {project.Name} - الميزانية: {project.Budget} - الحالة: {project.Status}");
            }
            Console.WriteLine("====================\n");
        }

        // عرض جميع المهام
        public void ShowAllTasks()
        {
            var tasks = database.Tasks.Include(t => t.Project).ToList();

            Console.WriteLine("\n=== جميع المهام ===");
            foreach (var task in tasks)
            {
                Console.WriteLine($"الرقم: {task.Id} - الاسم: {task.Name} - المشروع: {task.Project.Name} - الحالة: {task.Status}");
            }
            Console.WriteLine("==================\n");
        }

        // عرض جميع الموظفين
        public void ShowAllEmployees()
        {
            var employees = database.Employees.Include(e => e.Project).ToList();

            Console.WriteLine("\n=== جميع الموظفين ===");
            foreach (var employee in employees)
            {
                string projectName = employee.Project?.Name ?? "غير محدد";
                Console.WriteLine($"الرقم: {employee.Id} - الاسم: {employee.FullName} - الوظيفة: {employee.Role} - المشروع: {projectName}");
            }
            Console.WriteLine("====================\n");
        }

        // عرض جميع الموارد
        public void ShowAllResources()
        {
            var resources = database.Resources.ToList();

            Console.WriteLine("\n=== جميع الموارد ===");
            foreach (var resource in resources)
            {
                Console.WriteLine($"الرقم: {resource.Id} - الاسم: {resource.Name} - الكمية: {resource.Quantity} {resource.Unit} - السعر: {resource.UnitCost}");
            }
            Console.WriteLine("===================\n");
        }

        // تقرير مالي بسيط لمشروع
        public void ShowProjectFinancialReport()
        {
            ShowAllProjects();

            Console.Write("رقم المشروع: ");
            int projectId = Convert.ToInt32(Console.ReadLine());

            var project = database.Projects
                .Include(p => p.Transactions)
                .FirstOrDefault(p => p.Id == projectId);

            if (project == null)
            {
                Console.WriteLine("المشروع غير موجود!");
                return;
            }

            Console.WriteLine($"\n=== التقرير المالي للمشروع: {project.Name} ===");

            decimal totalIncome = 0;
            decimal totalExpense = 0;

            foreach (var transaction in project.Transactions)
            {
                if (transaction.TransactionType == "دخل")
                    totalIncome += transaction.Amount;
                else
                    totalExpense += transaction.Amount;
            }

            Console.WriteLine($"إجمالي الدخل: {totalIncome}");
            Console.WriteLine($"إجمالي المصروفات: {totalExpense}");
            Console.WriteLine($"الرصيد: {totalIncome - totalExpense}");
            Console.WriteLine($"الميزانية المخططة: {project.Budget}");
            Console.WriteLine("=====================================\n");
        }
    }

}
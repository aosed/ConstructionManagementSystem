
using ConstructionManagementSystem.Services;
using System.ComponentModel.Design;
using System.Text;
// تعيين الترميز العربي للكونسول
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

namespace ConstructionManagementSystem
{
    class Program
    {


        static async Task Main(string[] args)
        {
            Console.WriteLine("مرحباً بكم في نظام إدارة مشاريع البناء");
            Console.WriteLine("==============================");

            // إنشاء مدير المشاريع
            ProjectManager manager = new ProjectManager();

            // إنشاء البيانات الأولية
            manager.CreateInitialData();

            // تشغيل القائمة الرئيسية
            bool running = true;
            while (running)
            {
                ShowMainMenu();

                Console.Write("اختر رقم العملية: ");
                string input = Console.ReadLine() ?? "";

                try
                {
                    switch (input)
                    {
                        case "1":
                            manager.AddNewProject();
                            break;
                        case "2":
                            manager.UpdateProjectBudget();
                            break;
                        case "3":
                            manager.AddNewTask();
                            break;
                        case "4":
                            manager.UpdateTaskStatus();
                            break;
                        case "5":
                            manager.AssignEmployeeToProject();
                            break;
                        case "6":
                            manager.AddNewResource();
                            break;
                        case "7":
                            manager.UseResource();
                            break;
                        case "8":
                            manager.AddTransaction();
                            break;
                        case "9":
                            manager.ShowAllProjects();
                            break;
                        case "10":
                            manager.ShowAllTasks();
                            break;
                        case "11":
                            manager.ShowAllEmployees();
                            break;
                        case "12":
                            manager.ShowAllResources();
                            break;
                        case "13":
                            manager.ShowProjectFinancialReport();
                            break;
                        case "0":
                            Console.WriteLine("شكراً لاستخدام النظام!");
                            running = false;
                            break;
                        default:
                            Console.WriteLine("رقم غير صحيح!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"حدث خطأ: {ex.Message}");
                }

                if (running)
                {
                    Console.WriteLine("اضغط Enter للمتابعة...");
                    Console.ReadLine();
                }
            }
        }

        // عرض القائمة الرئيسية
        static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("=== القائمة الرئيسية ===");
            Console.WriteLine("1.  إضافة مشروع جديد");
            Console.WriteLine("2.  تعديل ميزانية مشروع");
            Console.WriteLine("3.  إضافة مهمة جديدة");
            Console.WriteLine("4.  تحديث حالة مهمة");
            Console.WriteLine("5.  تعيين موظف لمشروع");
            Console.WriteLine("6.  إضافة مورد جديد");
            Console.WriteLine("7.  تسجيل استخدام مورد");
            Console.WriteLine("8.  إضافة معاملة مالية");
            Console.WriteLine("9.  عرض جميع المشاريع");
            Console.WriteLine("10. عرض جميع المهام");
            Console.WriteLine("11. عرض جميع الموظفين");
            Console.WriteLine("12. عرض جميع الموارد");
            Console.WriteLine("13. التقرير المالي");
            Console.WriteLine("0.  خروج");
            Console.WriteLine("========================");
        }
    }
}
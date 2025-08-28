using Microsoft.EntityFrameworkCore;
using ConstructionManagementSystem.Models;

namespace ConstructionManagementSystem.Data
{
    // كلاس قاعدة البيانات
    public class MyDatabase : DbContext
    {
        // جداول قاعدة البيانات
        public DbSet<ConstructionProject> Projects { get; set; }
        public DbSet<ProjectTask> Tasks { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<ResourceUsage> ResourceUsages { get; set; }
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }

        // إعدادات قاعدة البيانات
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
        
        // إعداد العلاقات بين الجداول
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // علاقة المشروع مع المهام (مشروع واحد له مهام كثيرة)
            modelBuilder.Entity<ProjectTask>()
                .HasOne(task => task.Project)
                .WithMany(project => project.Tasks)
                .HasForeignKey(task => task.ProjectId);

            // علاقة الموظف مع المشروع (موظف واحد في مشروع واحد)
            modelBuilder.Entity<Employee>()
                .HasOne(employee => employee.Project)
                .WithMany(project => project.Employees)
                .HasForeignKey(employee => employee.ProjectId);

            // علاقة المهمة مع الموظف (مهمة واحدة لموظف واحد)
            modelBuilder.Entity<ProjectTask>()
                .HasOne(task => task.Employee)
                .WithMany(employee => employee.Tasks)
                .HasForeignKey(task => task.EmployeeId);

            // علاقة استخدام المورد مع المورد
            modelBuilder.Entity<ResourceUsage>()
                .HasOne(usage => usage.Resource)
                .WithMany(resource => resource.Usages)
                .HasForeignKey(usage => usage.ResourceId);

            // علاقة استخدام المورد مع المهمة
            modelBuilder.Entity<ResourceUsage>()
                .HasOne(usage => usage.Task)
                .WithMany(task => task.UsedResources)
                .HasForeignKey(usage => usage.TaskId);

            // علاقة المعاملة المالية مع المشروع
            modelBuilder.Entity<PaymentTransaction>()
                .HasOne(transaction => transaction.Project)
                .WithMany(project => project.Transactions)
                .HasForeignKey(transaction => transaction.ProjectId);
        }
    }
}

namespace ConstructionManagementSystem.Models
{
    // كلاس المعاملات المالية
    public class PaymentTransaction
    {
        public int Id { get; set; }
        public string TransactionType { get; set; } = ""; // دخل أو مصروف
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; } = "";

        // رقم المشروع
        public int ProjectId { get; set; }

        // المشروع
        public ConstructionProject Project { get; set; } = null!;
    }

}
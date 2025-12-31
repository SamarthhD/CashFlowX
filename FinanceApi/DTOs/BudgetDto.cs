using System.ComponentModel.DataAnnotations;

namespace FinanceAPI.DTOs
{
    public class CreateBudgetDto
    {
        [Required]
        public int CategoryId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Monthly limit must be greater than 0")]
        public decimal MonthlyLimit { get; set; }

        [Required]
        [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
        public int Month { get; set; }

        [Required]
        public int Year { get; set; }
    }

    public class UpdateBudgetDto
    {
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Monthly limit must be greater than 0")]
        public decimal MonthlyLimit { get; set; }
    }

    public class BudgetResponseDto
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal MonthlyLimit { get; set; }
        public decimal Spent { get; set; }
        public decimal Remaining { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
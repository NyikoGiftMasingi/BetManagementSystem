using System.ComponentModel.DataAnnotations;

namespace BetManagementSystem.ViewModels.Transactions
{
    public class TransactionCreateViewModel
    {
        public int AccountId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Transaction Date")]
        public DateTime TransactionDate { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Transaction Type")]
        public TransactionTypeViewModel TransactionType { get; set; }
    }

    public enum TransactionTypeViewModel
    {
        Debit = 1,
        Credit = 2
    }
}

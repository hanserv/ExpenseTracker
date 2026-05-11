using ExpenseTracker.Core.Domain.Common;
using ExpenseTracker.Core.Domain.Common.Enums;

namespace ExpenseTracker.Core.Domain.Entities
{
    public class Transaction : BaseEntity<int>
    {
        public required decimal Amount { get; set; }
        public required DateTime Date { get; set; }
        public required TransactionType Type { get; set; }

        public required string UserId { get; set; }
        public required int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}

using ExpenseTracker.Core.Domain.Common;

namespace ExpenseTracker.Core.Domain.Entities
{
    public class Category : BaseEntity<int>
    {
        public ICollection<Transaction>? Transactions { get; set; }
    }
}

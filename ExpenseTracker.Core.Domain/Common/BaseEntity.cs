namespace ExpenseTracker.Core.Domain.Common
{
    public class BaseEntity<TKey>
    {
        public required TKey Id { get; set; }
        public required string Name { get; set; }
    }
}

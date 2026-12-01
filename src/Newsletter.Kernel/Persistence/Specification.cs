using System.Linq.Expressions;

namespace Newsletter.Kernel.Persistence;

public abstract class Specification<T>
    where T : Entity
{
    public Expression<Func<T, bool>>? Criteria { get; private set; }

    public Expression<Func<T, object>>? OrderKey { get; private set; }

    public bool IsDescending { get; private set; }

    public int? Limit { get; private set; }

    public bool IsReadOnly { get; private set; } = true;

    protected void Where(Expression<Func<T, bool>> criteria) => Criteria = criteria;

    protected void OrderBy(Expression<Func<T, object>> key)
    {
        OrderKey = key;
        IsDescending = false;
    }

    protected void OrderByDescending(Expression<Func<T, object>> key)
    {
        OrderKey = key;
        IsDescending = true;
    }

    protected void Take(int limit) => Limit = limit;

    protected void ForUpdate() => IsReadOnly = false;
}

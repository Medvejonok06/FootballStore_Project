// Визначає інтерфейс специфікації для патерну Specification, який описує критерій фільтрації даних у вигляді виразу (Expression)
using System.Linq.Expressions;

namespace FootballStore.Data.Ef.Specifications
{
    // Інтерфейс для Specification pattern (1.00 бал)
    public interface ISpecification<T>
    {
        // Критерій фільтрації (WHERE clause), представлений як Expression
        Expression<Func<T, bool>> Criteria { get; }
    }
}
using Agriculture.Repositories.Models;

public static class EntityExtensions
{
    public static IQueryable<TSource> Exists<TSource>(this IQueryable<TSource> source) where TSource : Base
    {
        return source.Where(item => item.IsDeleted == false);
    }
}

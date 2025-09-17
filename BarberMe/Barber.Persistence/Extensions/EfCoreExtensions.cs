using Barber.Domain.Common.Entities;
using Barber.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Barber.Persistence.Extensions;

public static class EfCoreExtensions
{
    public static IQueryable<TSource> ApplyTrackingMode<TSource>(this IQueryable<TSource> source,
        
        QueryTrackingMode trackingMode)
        where TSource : class
    {
        return trackingMode switch
        {
            QueryTrackingMode.AsTracking => source,
            QueryTrackingMode.AsNoTracking => source.AsNoTracking(),
            QueryTrackingMode.AsNoTrackingWithIdentityResolution => source.AsNoTrackingWithIdentityResolution(),
            _ => source
        };
    }

    public static async ValueTask<IQueryable<TSource>> GetFilteredEntitiesQuery<TSource>(
        this IQueryable<TSource> filteredSource,
        IQueryable<TSource> source,
        CancellationToken cancellationToken = default
    ) where TSource : class, IEntity
    {
        var entitiesId = await filteredSource.Select(entity => entity.Id)
            .ToListAsync(cancellationToken: cancellationToken);
        return source.Where(entity => entitiesId.Contains(entity.Id));
    }
}
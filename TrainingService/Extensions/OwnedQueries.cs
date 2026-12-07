using FitnessApp.Auth;
using TrainingService.Domain.Common;

namespace TrainingService.Extensions;


public static class OwnedQueries
{
    public static IQueryable<T> ForCurrentUser<T>(this IQueryable<T> query, ICurrentUser currentUser)
        where T : class, IUserOwned
        => query.Where(x => x.UserId == currentUser.UserId);
}

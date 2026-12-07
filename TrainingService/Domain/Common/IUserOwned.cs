namespace TrainingService.Domain.Common;


public interface IUserOwned
{
    Guid UserId { get; }
}

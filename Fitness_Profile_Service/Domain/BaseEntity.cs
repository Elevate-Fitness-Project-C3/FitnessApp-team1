namespace FitnessProfileService.Domain;

public class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public void Touch(DateTime nowUtc) => UpdatedAt = nowUtc;
}

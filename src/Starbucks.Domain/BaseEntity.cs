namespace Starbucks.Domain;

public class Base_entity
{
    public Guid Id { get; set; } = Guid.CreateVersion7
    ();
}

using System.Diagnostics.Tracing;
using System.Security.Cryptography.X509Certificates;

namespace Starbucks.Domain;

public class Coffee : Base_entity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public string? Imagen { get; set; }


}

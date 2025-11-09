using System;
using System.Diagnostics.CodeAnalysis;

namespace Starbucks.Domain;

public class Category
{
 public int Id { get; set; }
 public required string Name { get; set; }
    public string? Description { get; set; }
    
}

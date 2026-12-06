using StockPilot.Domain.Common;
namespace StockPilot.Domain.Entities;
public sealed class Category : Entity { private Category() { } public Category(string name,string? description=null){Rename(name);Description=description?.Trim();} public string Name {get;private set;}=string.Empty; public string? Description {get;private set;} public void Rename(string name){if(string.IsNullOrWhiteSpace(name))throw new ArgumentException("Category name is required.");Name=name.Trim();UpdatedAtUtc=DateTime.UtcNow;} }

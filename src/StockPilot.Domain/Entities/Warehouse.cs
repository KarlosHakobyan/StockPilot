using StockPilot.Domain.Common;
namespace StockPilot.Domain.Entities;
public sealed class Warehouse:Entity {private Warehouse(){} public Warehouse(string name,string? location){if(string.IsNullOrWhiteSpace(name))throw new ArgumentException("Warehouse name is required.");Name=name.Trim();Location=location?.Trim();}public string Name{get;private set;}=string.Empty;public string? Location{get;private set;}}

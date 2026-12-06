using StockPilot.Domain.Common;
namespace StockPilot.Domain.Entities;
public sealed class Product : Entity {
 private Product(){}
 public Product(string sku,string name,decimal unitPrice,int quantity,int? categoryId=null){Update(sku,name,unitPrice,quantity,categoryId);}
 public string Sku{get;private set;}=string.Empty; public string Name{get;private set;}=string.Empty; public decimal UnitPrice{get;private set;} public int QuantityOnHand{get;private set;} public int ReorderLevel{get;private set;}=5; public int? CategoryId{get;private set;} public Category? Category{get;private set;} public bool IsActive{get;private set;}=true;
 public void Update(string sku,string name,decimal unitPrice,int quantity,int? categoryId){if(string.IsNullOrWhiteSpace(sku))throw new ArgumentException("SKU is required.");if(string.IsNullOrWhiteSpace(name))throw new ArgumentException("Product name is required.");if(unitPrice<0)throw new ArgumentOutOfRangeException(nameof(unitPrice));if(quantity<0)throw new ArgumentOutOfRangeException(nameof(quantity));Sku=sku.Trim().ToUpperInvariant();Name=name.Trim();UnitPrice=unitPrice;QuantityOnHand=quantity;CategoryId=categoryId;UpdatedAtUtc=DateTime.UtcNow;}
 public void AdjustStock(int delta){if(QuantityOnHand+delta<0)throw new InvalidOperationException("Insufficient stock.");QuantityOnHand+=delta;UpdatedAtUtc=DateTime.UtcNow;}
 public void Deactivate(){IsActive=false;UpdatedAtUtc=DateTime.UtcNow;}
 public void Activate(){IsActive=true;UpdatedAtUtc=DateTime.UtcNow;}
}

using StockPilot.Domain.Entities;using Xunit;
namespace StockPilot.Domain.Tests;
public class ProductTests{[Fact]public void Constructor_NormalizesSku(){var p=new Product(" ab-1 ","Keyboard",20m,4);Assert.Equal("AB-1",p.Sku);} [Fact]public void AdjustStock_RejectsNegativeInventory(){var p=new Product("A-1","Mouse",10m,2);Assert.Throws<InvalidOperationException>(()=>p.AdjustStock(-3));}}

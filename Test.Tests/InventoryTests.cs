using Xunit;

namespace Test.Tests;

public class InventoryTests
{
    [Fact]
    public void AddItem_ShouldFail_WhenMaxWeightExceeded()
    {
        var inventory = new Inventory();

        var result = inventory.AddItem(new Item
        {
            Name = "Heavy",
            Weight = 150
        });

        Assert.False(result);
        Assert.Empty(inventory.Items);
    }

    [Fact]
    public void AddItem_ShouldMergeItems_WithSameName()
    {
        var inventory = new Inventory();

        inventory.AddItem(new Item { Name = "Stone", Weight = 10 });
        inventory.AddItem(new Item { Name = "Stone", Weight = 5 });

        var item = Assert.Single(inventory.Items);
        Assert.Equal("Stone", item.Name);
        Assert.Equal(15, item.Weight);
    }

    [Fact]
    public void FindByName_ShouldReturnItems_BySubstring()
    {
        var inventory = new Inventory();

        inventory.AddItem(new Item { Name = "Small Pebble", Weight = 5 });
        inventory.AddItem(new Item { Name = "Really Small Pebble", Weight = 5 });
        inventory.AddItem(new Item { Name = "Stone", Weight = 10 });

        var result = inventory.FindByName("Small");

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void Items_ShouldReturnCopies_NotInternalReferences()
    {
        var inventory = new Inventory();

        inventory.AddItem(new Item { Name = "Big Shell", Weight = 20 });

        var externalItem = inventory.Items.First();
        externalItem.Weight = 999;

        var internalItem = inventory.Items.First();
        Assert.Equal(20, internalItem.Weight);
    }
}
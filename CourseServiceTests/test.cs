using System;
using Xunit;

public class InventoryTests
{
    [Fact]
    public void AddItem_ShouldAddSuccessfully()
    {
        var inventory = new InventoryService();
        var item = new Weapon(1, "Test Sword", 1, Rarity.Common, 10, 1, WeaponType.Sword);

        inventory.AddItem(item);

        Assert.True(inventory.HasItem(1));
    }

    [Fact]
    public void RemoveItem_ShouldRemoveExistingItem()
    {
        var inventory = new InventoryService();
        var item = new Weapon(1, "Test Sword", 1, Rarity.Common, 10, 1, WeaponType.Sword);
        inventory.AddItem(item);

        Assert.True(inventory.RemoveItem(1));
        Assert.False(inventory.HasItem(1));
    }

    [Fact]
    public void GetItemsByType_ShouldReturnOnlyWeapons()
    {
        var inventory = new InventoryService();
        inventory.AddItem(new Weapon(1, "Sword", 1, Rarity.Common, 10, 1, WeaponType.Sword));
        inventory.AddItem(new Armor(2, "Helmet", 1, Rarity.Common, 5, ArmorSlot.Head));

        var weapons = inventory.GetItemsByType<Weapon>();

        Assert.Single(weapons);
    }
}

public class StateTests
{
    [Fact]
    public void Use_NewItem_ShouldBecomeUsed()
    {
        var potion = new Potion(1, "Heal", 1, Rarity.Common, Effect.Heal, TimeSpan.FromSeconds(5))
        {
            UseStrategy = new UsePotion()
        };

        potion.Use();

        Assert.IsType<UsedState>(potion.State);
    }

    [Fact]
    public void Use_UsedItem_ShouldThrow()
    {
        var potion = new Potion(1, "Heal", 1, Rarity.Common, Effect.Heal, TimeSpan.FromSeconds(5))
        {
            UseStrategy = new UsePotion()
        };

        potion.Use();

        Assert.Throws<InvalidOperationException>(() => potion.Use());
    }
}

public class StrategyTests
{
    [Fact]
    public void UsePotion_WithPotion_ShouldWork()
    {
        var potion = new Potion(1, "Heal", 1, Rarity.Common, Effect.Heal, TimeSpan.FromSeconds(5));
        var strategy = new UsePotion();

        var ex = Record.Exception(() => strategy.Execute(potion));

        Assert.Null(ex);
    }

    [Fact]
    public void UsePotion_WithWeapon_ShouldThrow()
    {
        var weapon = new Weapon(1, "Sword", 1, Rarity.Common, 10, 1, WeaponType.Sword);
        var strategy = new UsePotion();

        Assert.Throws<InvalidOperationException>(() => strategy.Execute(weapon));
    }

    [Fact]
    public void UseWeapon_WithWeapon_ShouldWork()
    {
        var weapon = new Weapon(1, "Sword", 1, Rarity.Common, 10, 1, WeaponType.Sword);
        var strategy = new UseWeapon();

        var ex = Record.Exception(() => strategy.Execute(weapon));

        Assert.Null(ex);
    }

    [Fact]
    public void UseWeapon_WithPotion_ShouldThrow()
    {
        var potion = new Potion(1, "Heal", 1, Rarity.Common, Effect.Heal, TimeSpan.FromSeconds(5));
        var strategy = new UseWeapon();

        Assert.Throws<InvalidOperationException>(() => strategy.Execute(potion));
    }
}

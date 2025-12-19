public enum Rarity
{
    Common,
    Rare,
    Epic,
    Legendary
}


public abstract class Item
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Level { get; set; }
    public Rarity Rarity { get; set; }
    public IUseStrategy UseStrategy { get; set; }

    public IItemState State { get; set; }

    public Item(int id, string name, int level, Rarity rarity)
    {
        Id = id;
        Name = name;
        Level = level;
        Rarity = rarity;

        State = new NewState(); 
    }

    public void Use()
{
    UseStrategy.Execute(this);
    State.Use(this);
}

}


public enum WeaponType
{
    Sword,
    Bow,
    Axe,

}


public class Weapon : Item
{
    public int Damage { get; set; }
    public int Range { get; set; }
    public WeaponType Type { get; set; }

    public Weapon(
        int id,
        string name,
        int level,
        Rarity rarity,
        int damage,
        int range,
        WeaponType type
    ) : base(id, name, level, rarity)
    {
        Damage = damage;
        Range = range;
        Type = type;
    }
}




public enum ArmorSlot
{
    Head,
    Body,
    Legs,
    Feet
}

public class Armor : Item
{
    public int Defense { get; set; }
    public ArmorSlot Slot { get; set; }

    public Armor(
        int id,
        string name,
        int level,
        Rarity rarity,
        int defense,
        ArmorSlot slot
    ) : base(id, name, level, rarity)
    {
        Defense = defense;
        Slot = slot;
    }
}



public enum Effect
{
    
    Heal,               
    StrengthBoost,      
    DefenseBoost,     
    SpeedBoost,       
    AttackSpeedBoost,   
    Poison,            
    Slow,               
    Weakness,           
    Blindness,          
    ArmorBreak,         
    Burn,               
    Freeze,              
    Invisiblity,        
    Regeneration,       
   
}


public class Potion : Item
{
    public Effect Effect { get; set; }
    public TimeSpan Duration { get; set; }

    public Potion(
        int id,
        string name,
        int level,
        Rarity rarity,
        Effect effect,
        TimeSpan duration
    ) : base(id, name, level, rarity)
    {
        Effect = effect;
        Duration = duration;
    }
}


public interface IInventory
{
    void AddItem(Item item);
    bool RemoveItem(int id);
    Item? GetItemById(int id);
    bool HasItem(int id);
    List<Item> GetAllItems();
    List<T> GetItemsByType<T>() where T : Item;
}


public class InventoryService : IInventory
{
    private List<Item> _items = new();

    public void AddItem(Item item)
    {
        _items.Add(item);
    }

    public bool HasItem(int id)
    {
        return _items.Any(item => item.Id == id);
    }

    public bool RemoveItem(int id)
    {
        Item? currentItem = _items.FirstOrDefault(item => item.Id == id);

        if (currentItem != null)
        {
            _items.Remove(currentItem);
            return true;
        }

        return false;
    }

    public Item? GetItemById(int id)
    {
        return _items.FirstOrDefault(item => item.Id == id);
    }

    public List<Item> GetAllItems()
    {
        return new List<Item>(_items);
    }

    public List<T> GetItemsByType<T>() where T : Item
    {
        return _items.OfType<T>().ToList();
    }
}

public interface IItemState
{
    void Use(Item item);
}

public class NewState : IItemState
{
    public void Use(Item item)
    {
        
        item.State = new UsedState();
    }
}

public class UsedState : IItemState
{
    public void Use(Item item)
    {
        throw new InvalidOperationException("Предмет уже был использован");
    }
}



public interface IUseStrategy
{
    void Execute(Item item);
}



public class UsePotion: IUseStrategy
{
    public void Execute(Item item)
    {
       if (item is not Potion potion)
            throw new InvalidOperationException("UsePotion can only be applied to Potion items");

        Console.WriteLine($"Применён эффект: {potion.Effect}");

    }
}


public class UseWeapon : IUseStrategy{

    public void Execute(Item item){
        if (item is not Weapon weapon){
            throw new InvalidOperationException("UseWeapon can only be applied to Weapon items");
        }

        Console.WriteLine($"Используется оружие: {weapon.Type}, урон {weapon.Damage}");
    }

}

public class UseArmor : IUseStrategy{

    public void Execute(Item item){
        if (item is not Armor armor){
            throw new InvalidOperationException("UseArmor can only be applied to Armor items");
        }

        Console.WriteLine($"Броня надета на {armor.Slot}");
    }

}




public class WeaponBuilder
{
    private int _id;
    private string _name;
    private int _level;
    private Rarity _rarity;
    private int _damage;
    private int _range;
    private WeaponType _type;

    public WeaponBuilder SetId(int id)
    {
        _id = id;
        return this;
    }

    public WeaponBuilder SetName(string name)
    {
        _name = name;
        return this;
    }

    public WeaponBuilder SetLevel(int level)
    {
        _level = level;
        return this;
    }

    public WeaponBuilder SetRarity(Rarity rarity)
    {
        _rarity = rarity;
        return this;
    }

    public WeaponBuilder SetDamage(int damage)
    {
        _damage = damage;
        return this;
    }

    public WeaponBuilder SetRange(int range)
    {
        _range = range;
        return this;
    }

    public WeaponBuilder SetType(WeaponType type)
    {
        _type = type;
        return this;
    }

    public Weapon Build()
    {
        return new Weapon(
            _id,
            _name,
            _level,
            _rarity,
            _damage,
            _range,
            _type
        );
    }
}



public class ArmorBuilder{

    private int _id;
    private string _name;
    private int _level;
    private Rarity _rarity;
    private int _defense;
    private ArmorSlot _slot;

    public ArmorBuilder SetId(int id)
    {
        _id = id;
        return this;
    }

    public ArmorBuilder SetName(string name){

        _name = name;
        return this;
    }

    public ArmorBuilder SetLevel(int level){
        _level = level;
        return this;
    }

    public ArmorBuilder SetRarity(Rarity rarity){
        _rarity = rarity;
        return this;
    }

    public ArmorBuilder SetDefense(int defense){
        _defense = defense;
        return this;
    }

    public ArmorBuilder SetSlot(ArmorSlot slot){
        _slot = slot;
        return this;
    }
    

    public Armor Build()
{
    return new Armor(
        _id,
        _name,
        _level,
        _rarity,
        _defense,
        _slot
    );
}


public class PotionBuilder
{
    private int _id;
    private string _name;
    private int _level;
    private Rarity _rarity;
    private Effect _effect;
    private TimeSpan _duration;

    public PotionBuilder SetId(int id)
    {
        _id = id;
        return this;
    }

    public PotionBuilder SetName(string name)
    {
        _name = name;
        return this;
    }

    public PotionBuilder SetLevel(int level)
    {
        _level = level;
        return this;
    }

    public PotionBuilder SetRarity(Rarity rarity)
    {
        _rarity = rarity;
        return this;
    }

    public PotionBuilder SetEffect(Effect effect)
    {
        _effect = effect;
        return this;
    }

    public PotionBuilder SetDuration(TimeSpan duration)
    {
        _duration = duration;
        return this;
    }

    public Potion Build()
    {
        return new Potion(
            _id,
            _name,
            _level,
            _rarity,
            _effect,
            _duration
        );
    }
}

public interface IUpgradeStrategy
{
    void Upgrade(Item item);
}

public class IncreaseDamageUpgrade : IUpgradeStrategy
{
    public void Upgrade(Item item)
    {
        if (item is not Weapon weapon)
            throw new InvalidOperationException("This upgrade applies only to weapons");

        weapon.Damage += 10; 
    }
}

public class IncreaseDefenseUpgrade : IUpgradeStrategy
{
    public void Upgrade(Item item)
    {
        if (item is not Armor armor)
            throw new InvalidOperationException("This upgrade applies only to armor");

        armor.Defense += 10;
    }
}



public class EnhanceRarityUpgrade : IUpgradeStrategy
{
    public void Upgrade(Item item)
    {
        if (item.Rarity < Rarity.Legendary)
        {
            item.Rarity++;
        }
       
       
    }
}

public class Equipment {
    public Weapon? WeaponSlot { get; private set; }
    public Armor? HeadSlot { get; private set; }
    public Armor? BodySlot { get; private set; }
    public Armor? LegsSlot { get; private set; }
    public Armor? FeetSlot { get; private set; }

    public void EquipItem(Item item)
    {
        switch (item)
        {
            case Weapon weapon:
                WeaponSlot = weapon;
                break;

            case Armor armor:
                switch (armor.Slot)
                {
                    case ArmorSlot.Head:
                        HeadSlot = armor;
                        break;
                    case ArmorSlot.Body:
                        BodySlot = armor;
                        break;
                    case ArmorSlot.Legs:
                        LegsSlot = armor;
                        break;
                    case ArmorSlot.Feet:
                        FeetSlot = armor;
                        break;
                }
                break;

            default:
                throw new InvalidOperationException("Этот предмет нельзя экипировать");
        }
    }

    public void UnequipSlot(ArmorSlot slot)
    {
        switch (slot)
        {
            case ArmorSlot.Head: HeadSlot = null; break;
            case ArmorSlot.Body: BodySlot = null; break;
            case ArmorSlot.Legs: LegsSlot = null; break;
            case ArmorSlot.Feet: FeetSlot = null; break;
        }
    }

}
}
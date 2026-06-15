public class Character
{
    public CharacterClass characterClass;
    public string name = "";
    public int health;
    public int strength;
    public int intelligence;
    public int initiative;
    public int gold = 100;

    public Weapon weapon = new Weapon();
    public Armor armor = new Armor();
    public Spell spell = new Spell();
    public Attack attack = new Attack();
    //a kind of buffer to store any one object
    public Item tempItem = new Item();
    public List<Item> inventory = new List<Item>();

    public void SetHealth(int newHealth)
    {
        this.health = newHealth;
    }

    public void SetStrength(int newStrength)
    {
        this.strength = newStrength;
    }

    public void SetInitiative(int _initiative)
    {
        this.initiative = _initiative;
    }

    public int GetInitiative()
    {
        return initiative;
    }
    public void SetName(string newName)
    {
        this.name = newName;
    }

    public string GetName()
    {
        return name;
    }

    public void GetStats()
    {
        //Console.Clear();
        Console.WriteLine("health : " + this.health);
        Console.WriteLine("strength : " + this.strength);

        foreach (var i in inventory)
        {
            Console.WriteLine(i.itemType);
        }
        
        Console.WriteLine("Press Enter key to continue...");
        
    }
    public void BuyArmor()
    {
        //if(this.gold >= )
        //character buys armor
        //character needs to have enough gold
        // if they have enough then they replace their current armor
        //with the new armor

        // if (gold >= armor.goldCost)
        // {

        //     gold -= armor.goldCost;
        //     armor.CreateArmor(armor.armorType);
        //     Console.WriteLine(armor);
        // }
        // else
        // {
        //     Console.WriteLine("Not enough gold, cannot buy armor");
        // }
    }
}
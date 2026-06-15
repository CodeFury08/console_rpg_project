using System.Net;
using System.Runtime.CompilerServices;

public class Warrior : Character
{
    public Warrior(string _name, int _health, int _strength, int _intelligence, int _initiative)
    {
        name = _name;
        health = _health;
        strength = _strength;
        intelligence = _intelligence;
        initiative = _initiative;
        characterClass = CharacterClass.warrior;

        armor.CreateArmor(ArmorType.feather);
        weapon.CreateWeapon(WeaponType.sword);

        // tempItem.itemType = ItemType.potionOfStrength;
        // inventory.Add(tempItem);
    } 

}
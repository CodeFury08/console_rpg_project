using System.Runtime.InteropServices;

public class Mage : Character
{
    public Mage(string _name, int _health, int _strength, int _intelligence, int _initiative)
    {
        name = _name;
        health = _health;
        strength = _strength;
        intelligence = _intelligence;
        initiative = _initiative;
        characterClass = CharacterClass.mage;

        armor.CreateArmor(ArmorType.feather);
        weapon.CreateWeapon(WeaponType.wand);
        
        // tempItem.itemType = ItemType.scrollOfFireball;
        // inventory.Add(tempItem);
        // //need to reset it here!!!
        // tempItem = new Item();
        // tempItem.itemType = ItemType.scrollOfHealing;
        // inventory.Add(tempItem);
    }


    public void CastFireball(Character target)
    {
        spell.CastSpell(SpellType.fireball, this, target);
    }

    public void CastFreeze(Character target)
    {
        spell.CastSpell(SpellType.freeze, this, target);
    }

    public void CastHeal(Character target)
    {
        spell.CastSpell(SpellType.heal, this, target);
    }
}
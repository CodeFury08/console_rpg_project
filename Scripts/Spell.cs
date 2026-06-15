using System;
public class Spell
{
    public void CastSpell(SpellType _spellType, Character caster, Character target)
    {
        //check if it works later!
        if (caster.characterClass != CharacterClass.mage)
        {
            Console.WriteLine("Not a mage, cannot cast spells!");
            return;
        }

        int magicDamage = Math.Max(0, caster.weapon.magicDamage - target.armor.magicArmor);

        if (_spellType == SpellType.fireball)
        {
            target.SetHealth(target.health - magicDamage);
            Console.WriteLine("Fireball was a hit! " + target + "'s health is now : " + target.health);
        }
        else if (_spellType == SpellType.freeze)
        {
            target.SetInitiative(target.initiative - 5);
            Console.WriteLine(target + " has been frozen");
        }
        else if (_spellType == SpellType.heal)
        {
            target.SetHealth(target.health + 5);
            Console.WriteLine(target + " has been healed for 5 health, max health is now : " + target.health);
        }
    }
}
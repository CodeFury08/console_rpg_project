// global library of all in-game attacks for all characters
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Threading.Tasks.Dataflow;

public class Attack
{
    public CharacterAbilityType characterAbilityType { get; set; }

    public int totalAbilityUses = -999;
    public int abilityDamage = -999;
    public string abilityName = "";
    public bool didPlayerAttack = false;
    public void CreateCharacterAbility(CharacterClass _characterClass)
    {
        if (_characterClass == CharacterClass.warrior)
        {
            characterAbilityType = CharacterAbilityType.WarriorRage;
            totalAbilityUses = 3;
            abilityName = "Rage";
            abilityDamage = 5;
        }
        if (_characterClass == CharacterClass.mage)
        {
            characterAbilityType = CharacterAbilityType.MageSpellCast;
            totalAbilityUses = 4;
            abilityName = "Explodius";
            abilityDamage = 4;
        }
    }

    public void UseCharacterAbility(Character _player, Enemy _enemyToAttack)
    {
        if (totalAbilityUses > 0)
        {
            Console.Clear();
            Console.WriteLine("You used " + _player.attack.abilityName + "!");
            if (_player.characterClass == CharacterClass.warrior || _player.characterClass == CharacterClass.thief)
            {
                _enemyToAttack.health -= _player.attack.abilityDamage + _player.strength;
            }
            else if (_player.characterClass == CharacterClass.mage)
            {
                _enemyToAttack.health -= _player.attack.abilityDamage + _player.intelligence;
            }

            totalAbilityUses -= 1;
            //didPlayerAttack = true;
        }
        else
        {
            Console.Clear();
            Console.WriteLine("You do not have any more uses of your " + _player.attack.abilityName + ".");
            //didPlayerAttack = false;
            Console.Read();
        }
    }

    public void AttackTarget(Character _player, Enemy _enemyToAttack)
    {
        if (_player.characterClass == CharacterClass.warrior)
        {
            if (_enemyToAttack.vulnerability == Vulnerability.toPhysical)
            {
                _enemyToAttack.health -= _player.weapon.physicalDamage * 2 + _player.strength;
            }
            else
            {
                _enemyToAttack.health -= _player.weapon.physicalDamage + _player.strength;
            }
        }
        else if (_player.characterClass == CharacterClass.mage)
        {
            if (_enemyToAttack.vulnerability == Vulnerability.toMagic)
            {
                _enemyToAttack.health -= _player.weapon.magicDamage * 2 +  _player.intelligence;
            }
            else
            {
                _enemyToAttack.health -= _player.weapon.magicDamage + _player.intelligence;
            }
        }
        else if (_player.characterClass == CharacterClass.thief)
        {
            if (_enemyToAttack.vulnerability == Vulnerability.toPhysical)
            {
                _enemyToAttack.health -= _player.weapon.physicalDamage * 2 + _player.strength;
            }
            else
            {
                _enemyToAttack.health -= _player.weapon.physicalDamage + _player.strength;
            }
        }
    }
    public void PlayerTakesDamage(Character _character, Enemy enemy)
    {
        _character.health -= enemy.damage;
        Console.WriteLine("Ouch, you took " + enemy.damage + " damage..");
        Console.WriteLine("You have " + _character.health + " health left over..."); 
        Console.WriteLine("Press Enter key to continue...");
    }
}
 public class Weapon : Item
{
    public string name = "";
    public int physicalDamage = -999;
    public int magicDamage = -999;
    
    public WeaponType weapontype { get; set; }

    public void CreateWeapon(WeaponType _weaponType)
    {
        if (_weaponType == WeaponType.sword)
        {
            weapontype = WeaponType.sword;
            name = "sword";
            physicalDamage = 3;
            magicDamage = 0;
        }
        else if (_weaponType == WeaponType.wand)
        {
            weapontype = WeaponType.wand;
            name = "wand";
            magicDamage = 2;
            physicalDamage = 1;
        }
        else if (_weaponType == WeaponType.dagger)
        {
            weapontype = WeaponType.dagger;
            name = "Dagger";
            magicDamage = 0;
            physicalDamage = 2;
        }
    }
}
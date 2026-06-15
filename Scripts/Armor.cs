public class Armor : Item
{
    public string name = "";
    public int physicalArmor = -999;
    public int magicArmor = -999;

    public ArmorType armorType { get; set; }

    public List<Armor> armorList = new List<Armor>();

    public Armor CreateArmor(ArmorType _armorType)
    {
        if (_armorType == ArmorType.feather)
        {
            armorType = ArmorType.feather;
            name = "Feather Armor";
            physicalArmor = 1;
            magicArmor = 3;
            goldCost = 15;
        }
        if (_armorType == ArmorType.stone)
        {
            armorType = ArmorType.stone;
            name = "Stone Armor";
            physicalArmor = 3;
            magicArmor = 1;
            goldCost = 25;
        }
        if (_armorType == ArmorType.car)
        {
            armorType = ArmorType.car;
            name = "car";
            physicalArmor = 5;
            magicArmor = 5;
            goldCost = 1000;

        }

        return this;
    }

    public void CreateArmorList()
    {
        armorList.Add(CreateArmor(ArmorType.feather));
        armorList.Add(CreateArmor(ArmorType.stone));
        armorList.Add(CreateArmor(ArmorType.car));
    }

    
}
public class Item
{
    public ItemType itemType = ItemType.none;

    public int goldCost = -999;
    public void UseItem(ItemType _itemType, Character character)
    {
        //remove item from inventory when its used
        if (_itemType == ItemType.potionOfHealth)
        {
            character.SetHealth(character.health + 5);
        }
        else if (_itemType == ItemType.potionOfStrength)
        {
            character.SetStrength(character.strength + 2);
        }
    }

}
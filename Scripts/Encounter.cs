public class Encounter
{
    public string name = "encounter name ";
    public EncounterType type;

    public void CheckEncounter(EncounterType _type)
    {
        if (type == EncounterType.combat)
        {
            Console.WriteLine("Combat encounter");
        }
    }

    
    //difficulty 
    //hasCombat
    //isMerchant
    //hasLoot
    //hasEnemies
}
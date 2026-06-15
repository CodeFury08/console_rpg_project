public class Dungeon
{
    Random random = new Random();
    public List<Encounter> CreateEncounters(int _listLength, List<Encounter> _encounters)
    {

        for (int i = 0; i < _listLength; i++)
        {
            Encounter encounter = new Encounter();

            if (i < 5)
            {
                encounter.type = EncounterType.combat;
            }
            else if (i < 7)
            {
                encounter.type = EncounterType.npc;
            }
            else
            {
                encounter.type = EncounterType.none;
            }

            encounter.name += i.ToString();
            _encounters.Add(encounter);
        }

        ShuffleList(_encounters);

        while (_encounters[0].type == EncounterType.none || _encounters[1].type == EncounterType.none)
        { 
            ShuffleList(_encounters);
        }

        for (int i = 0; i < _encounters.Count; i++)
        {
            Console.WriteLine(_encounters[i].name + " : " + _encounters[i].type);
        }

        
        return _encounters;
    }


    public static void ShuffleList<T>(IList<T> list)
    {
        Random rng = new Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }

}


public class Enemy
{
    public string name = "";
    public int health = -999;
    public int damage = 999;
    public int level = 1;
    public EnemyType enemyType { get; set; }

    Random random = new Random();

    public Vulnerability vulnerability;

    public Attack attack = new Attack();




    public void CreateEnemy(int _encounterIndex)
    {
        //start of dungeon / gets harder deeper in dungeon
        if (_encounterIndex < 3)
        {
            //easy dudes
            int rand = random.Next(0, 2);
            if (rand < 1)
            {
                CreateZombie(_encounterIndex);
            }
            else if (rand < 2)
            {
                CreateOrc(_encounterIndex);
            }
        }
        else if (_encounterIndex < 6)
        {
            // average dudes
            int rand = random.Next(1, 101);
            if (rand <= 50)
            {
                CreateZombie(_encounterIndex);
            }
            else if (rand <= 80)
            {
                CreateOrc(_encounterIndex);
            }
            else if (rand <= 100)
            {
                CreateTroll(_encounterIndex);
            }
        }
        else if (_encounterIndex < 10)
        {
            //hard level dudes
            int rand = random.Next(1, 101);
            if (rand <= 60)
            {
                CreateOrc(_encounterIndex);
            }
            else if (rand <= 100)
            {
                CreateTroll(_encounterIndex);
            }
        }
        else if (_encounterIndex == 10)
        {
            //uber boss
            int rand = random.Next(1, 101);
            if (rand <= 20)
            {
                CreateOrc(_encounterIndex);
            }
            else if (rand <= 100)
            {
                CreateTroll(_encounterIndex);
            }
        }
    }

    //higher encounter index means further in dungeon so it should be harder
    void CreateZombie(int _encounterIndex)
    {
        enemyType = EnemyType.zombie;
        name = "Zombie";
        this.vulnerability = Vulnerability.toPhysical;

        health = 2 + _encounterIndex - random.Next(0, 2);
        damage = 2 + _encounterIndex - random.Next(0, 2);
    }
    void CreateOrc(int _encounterIndex)
    {
        enemyType = EnemyType.orc;
        name = "Orc";
        this.vulnerability = Vulnerability.toMagic;

        health = 4 + _encounterIndex + random.Next(0, 2);
        damage = 2 + _encounterIndex + random.Next(0, 2);
    }
    void CreateTroll(int _encounterIndex)
    {
        enemyType = EnemyType.troll;
        name = "Troll";
        this.vulnerability = Vulnerability.toPhysical;
        
        health = 3 + _encounterIndex + random.Next(0, 4);
        damage = 2 + _encounterIndex + random.Next(0, 3);
    }
}
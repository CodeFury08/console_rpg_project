//get github desktop
//install log into it
// Your repo should be there
//clone it / download it to your computer

//open it with vs code
//fix all errors and pray
//now your a dev

// CREATE A WHILE LOOP WITH A SIMPLE COMBAT SYSTEM
/*
    create enemy class which stores a few enemy types
    
    attributes - Type, health, damage
    e.g orc, 6, 4
    
    bool inCombat = false;
    create a while loop which reads user input to make a combat choice
    what are combat choices?
    Attack with weapon?
    Attack with spell?
    Do we add a skill with a set amount of uses ? Like warrior > RAGE > 3 uses per dungeon or get one back at encounter
     none = rest

    
    resolve results (enemy generates a random or single attack)
    update health
    if player health < 0 = game over
    if enemy health < 0 = get loot ?? Generate random giveItem() ?? make it overloaded with a random number > 
    go to next encounter
*/

// need to write a function that checks if userChoice was valid, probably bool
//that function should work in all encounters
//if too hard
// a function to check for the valid choices per encounter type.

//test comment sdfsdfsdf
//asdsad  
//test to commit

class Program
{
    //this is a function inside of the class called Main
    static void Main(string[] args)
    {
        //console stuff
        bool gameIsRunning = true;
        bool characterCreated = false;
        bool gameStarted = false;
        bool inCombat = false;

        Dungeon dungeon = new Dungeon();
        //dungeon stuff
        List<Encounter> encounters = new List<Encounter>();
        encounters = dungeon.CreateEncounters(10, encounters);

        //player stuff
        Character playerCharacter = new Character();
        int currentEncounter = 0;

        Random random = new Random();
        Enemy enemy = new Enemy();

        //console input stuff
        string userInput = "";

        //the game loop
        while (gameIsRunning)
        {
            CreateCharacter();
            
            //GAME LOOP
            if (gameStarted == true)
            {
                Console.Clear();

                if (encounters[currentEncounter].type == EncounterType.combat)
                {
                    enemy.CreateEnemy(currentEncounter);

                    Console.WriteLine("So you ran into a(n) " + enemy.name + "...");

                    inCombat = true;

                    while (inCombat)
                    {
                        if (playerCharacter.health <= 0)
                        {
                           EndGame();
                        }

                        PrintEncounterInfo();
                        
                        Console.WriteLine(enemy.name + " has " + enemy.health + " health!");

                        Console.WriteLine("What do you wish to do?");

                        if (playerCharacter.attack.totalAbilityUses <= 0)
                        {
                            Console.WriteLine("1 : Use " + playerCharacter.weapon.name);    
                            Console.WriteLine("NO ABILITIES! ");    
                            
                            userInput = Console.ReadLine();

                            //attack with a weapon 
                            if (userInput == "1")
                            {
                                playerCharacter.attack.AttackTarget(playerCharacter, enemy);
                            }
                            else
                            {
                                Console.Clear();
                            }
                        }
                        else
                        {
                            Console.WriteLine("1 : Use " + playerCharacter.weapon.name);
                            Console.WriteLine("2 : Use " + playerCharacter.attack.abilityName + " - You have " +
                                              playerCharacter.attack.totalAbilityUses + " uses left over!");   
                            
                            userInput = Console.ReadLine();

                            //attack with a weapon 
                            if (userInput == "1")
                            {
                                playerCharacter.attack.AttackTarget(playerCharacter, enemy);
                            }
                            //attack with an ability 
                            else if (userInput == "2")
                            {
                                playerCharacter.attack.UseCharacterAbility(playerCharacter, enemy);
                            }
                            else
                            {
                                Console.Clear();
                            }
                        }

                        if (enemy.health <= 0)
                        {
                            EnemyDied();
                        }
                        else if ((enemy.health > 0 && userInput == "1") || 
                            enemy.health > 0 && (userInput == "2" && playerCharacter.attack.totalAbilityUses >0) )
                        {
                            EnemyAttacks();
                        }
                        //CheckCombatStatus();
                        
                    }
                }
                else if (encounters[currentEncounter].type == EncounterType.npc)
                {
                    CheckIfNpcGivesItems();
                    Console.ReadLine();
                    Console.Clear();
                }
                else if (encounters[currentEncounter].type == EncounterType.none)
                {
                    PrintEncounterInfo();

                    int itemToRemoveIndex = -999;
                    Console.WriteLine("You ran into an empty room, wonder what's next...");

                    if (playerCharacter.inventory.Count > 0)
                    {
                        Console.WriteLine("You have an Item in your inventory, do you wish to use any?");

                        //display choices
                        for (int i = 0; i < playerCharacter.inventory.Count; i++)
                        {
                            Console.WriteLine(i + " : " + playerCharacter.inventory[i].itemType);
                        }

                        Console.WriteLine("Enter : None");
                        
                        string itemChoice = Console.ReadLine();

                        UseItemFromInventory(itemToRemoveIndex, itemChoice);

                        playerCharacter.GetStats();

                        Console.ReadLine();
                    }
                    else
                    {
                        playerCharacter.GetStats();
                        Console.ReadLine();
                        Console.Clear();
                    }
                }

                currentEncounter += 1;
            }

            CheckIfGameEnds(userInput, currentEncounter, encounters);
        }

        void CreateCharacter()
        {
            //create character
            if (characterCreated == false)
            {
                Console.WriteLine("Make a choice from the following : ");
                Console.WriteLine("1 - pick warrior");
                Console.WriteLine("2 - pick mage");

                userInput = Console.ReadLine();

                if (userInput == "1")
                {
                    Console.WriteLine("You picked warrior, now input a name");

                    userInput = Console.ReadLine();

                    playerCharacter = new Warrior(userInput, 15, 3, 1, 8);
                    playerCharacter.attack.CreateCharacterAbility(CharacterClass.warrior);
                    characterCreated = true;
                    gameStarted = true;
                }
                else if (userInput == "2")
                {
                    Console.WriteLine("You picked mage, now input a name");

                    userInput = Console.ReadLine();
                    playerCharacter = new Mage(userInput, 10, 2, 2, 5);
                    playerCharacter.attack.CreateCharacterAbility(CharacterClass.mage);
                    characterCreated = true;
                    gameStarted = true;
                }
            }
        }

        void CheckIfGameEnds(string _userInput, int _currentEncounter, List<Encounter> _encounters)
        {
            if (_userInput == "9" || _currentEncounter >= encounters.Count)
            {
                gameIsRunning = false;
            }
        }

        void GiveItem(ItemType _itemType)
        {
            if (_itemType == ItemType.potionOfHealth)
            {
                Console.WriteLine("You got +1 health potion!");
                Item tempItem = new Item();
                tempItem.itemType = ItemType.potionOfHealth;
                playerCharacter.inventory.Add(tempItem);
            }
            else if (_itemType == ItemType.potionOfStrength)
            {
                Console.WriteLine("You got +1 strength potion!");
                Item tempItem = new Item();
                tempItem.itemType = ItemType.potionOfStrength;
                playerCharacter.inventory.Add(tempItem);
            }
            else if (_itemType == ItemType.none)
            {
                Console.WriteLine("You encountered a npc, but he says hes out of stock");
                Console.WriteLine("Try again later!");
                Console.WriteLine("Press Enter key to continue...");
            }

        }

        void CheckIfNpcGivesItems()
        {
            int rand = random.Next(0, 101);
            bool userInputIsValid = false;
            
            while (!userInputIsValid)
            {
                PrintEncounterInfo();

                if (rand >= 60)
                {
                    Console.WriteLine("You encountered a npc, take one of the following : ");
                    Console.WriteLine("1 - potion of health");
                    Console.WriteLine("2 - potion of strength");

                    userInput = Console.ReadLine();

                    if (userInput == "1")
                    {
                        GiveItem(ItemType.potionOfHealth);
                        userInputIsValid = true;
                    }
                    else if (userInput == "2")
                    {
                        GiveItem(ItemType.potionOfStrength);
                        userInputIsValid = true;
                    }
                    else
                    {
                        Console.Clear();
                    }

                }
                else
                {
                    GiveItem(ItemType.none);
                    userInputIsValid = true;
                }
            }
        }

        void CheckIfEnemyDropsItems()
        {
            int rand = random.Next(0, 4);

            if (rand == 1)
            {
                Console.WriteLine("You found a health potion! It came from the " + enemy.name + ".");
                GiveItem(ItemType.potionOfHealth);
            }
            if (rand == 2)
            {
                Console.WriteLine("You found a Strength potion! It came from the " + enemy.name + ".");
                GiveItem(ItemType.potionOfStrength);
            }
            
        }

        void EndCombat()
        {
            inCombat = false;
        }
        
        void EndGame()
        {
            Console.WriteLine("YOU DIED");
            gameIsRunning = false;
            Environment.Exit(0);
        }

        void EnemyDied()
        {
            Console.Clear();
            Console.WriteLine("The " + enemy.name + " has died, well done!");

            CheckIfEnemyDropsItems();
            EndCombat();
            
            Console.WriteLine("Press Enter key to continue...");
            Console.ReadLine();
            Console.Clear();
        }

        void EnemyAttacks()
        {
            Console.Clear();
            Console.WriteLine("The " + enemy.name + " survived with " + enemy.health + " health left.");

            //playerCharacter.attack.didPlayerAttack = false;
            playerCharacter.attack.PlayerTakesDamage(playerCharacter, enemy);

            Console.ReadLine();
            Console.Clear();  
        }
        
        void CheckIfInventoryHasItems()
        {
            if (playerCharacter.inventory.Count > 0)
            {
                bool userInputIsValid = false;
                while (!userInputIsValid)
                {
                    Console.WriteLine("You have " + playerCharacter.inventory.Count + " item('s) in your inventory...");

                    for (int i = 0; i < playerCharacter.inventory.Count; i++)
                    {
                        Console.WriteLine(i + 1 + " : " + playerCharacter.inventory[i].itemType);
                    }

                    Console.WriteLine("0 : None");

                    string itemChoice = Console.ReadLine();
                    int itemChoiceAsInt = Convert.ToInt32(itemChoice);
                    int listIndex = 1;
                    //todo check number is between a min and max value
                    //min is 0 max is playerCharacter.inventory.Count
                    if (itemChoiceAsInt >= 0 && itemChoiceAsInt <= playerCharacter.inventory.Count )
                    {
                        //TODO HERE 26-11-2
                        //UseItemFromInventory(itemChoice);
                        userInputIsValid = true;
                    }
                    else
                    {
                        Console.Clear();
                    }
                }
            }
            else
            {
                playerCharacter.GetStats();
                Console.ReadLine();
                Console.Clear();
            }
        }

        void UseItemFromInventory(int _itemToRemoveIndex, string _itemChoice)
        {

            for (int i = 0; i < playerCharacter.inventory.Count; i++)
            {
                if (_itemChoice == i.ToString())
                {
                    playerCharacter.inventory[i].UseItem(playerCharacter.inventory[i].itemType, 
                        playerCharacter);
                    //store int to remove item from inventory LIST
                    _itemToRemoveIndex = i;
                }
            }
            //remove used ITEM
            if (_itemToRemoveIndex >= 0)
            {
                playerCharacter.inventory.RemoveAt(_itemToRemoveIndex);
            }
        }

        
        void PrintEncounterInfo()
        {
            Console.WriteLine(" encounter : " + (currentEncounter + 1) + " : " + encounters[currentEncounter].type);
        }
    }
}
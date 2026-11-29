List<Player> gracze = new List<Player>
{
    new Player("Grzegosz", 100, 50),
    new Player("Krzysztof", 80, 30)
};

List<Enemy> enemies = new List<Enemy>
{
    new Enemy("Goblin", 30, 8),
    new Enemy("Ork", 70, 15),
    new Enemy("Smok", 150, 25),
    new Enemy("Troll", 100, 20),
    new Enemy("Wampir", 60, 12)
};

void DisplayStatus()
{
    Console.WriteLine("Status graczy:");
    foreach (Player player in gracze)
    {
        Console.WriteLine($"{player.Name}: {player.Health} HP, {player.Gold} złota");
    }

    Console.WriteLine("\nStatus przeciwników:");
    foreach (Enemy enemy in enemies)
    {
        Console.WriteLine($"{enemy.Name}: {enemy.Health} HP");
    }
}

void DisplayAliveEnemies()
{
    int numer = 1;
    foreach (Enemy enemy in enemies)
    {
        if (enemy.IsAlive())
        {
            Console.WriteLine($"{numer}. {enemy.Name}: {enemy.Health} HP");
            numer++;
        }
    }
}

int CountAliveEnemies()
{
    int liczba = 0;
    foreach (Enemy enemy in enemies)
    {
        if (enemy.IsAlive())
        {
            liczba++;
        }
    }
    return liczba;
}

void DisplayFallenEnemies()
{
    Console.WriteLine("\nPokonani przeciwnicy:");
    foreach (Enemy enemy in enemies)
    {
        if (!enemy.IsAlive())
        {
            Console.WriteLine($"{enemy.Name} został pokonany.");
        }
    }
}

void AllEnemyHP()
{
    int totalHP = 0;
    foreach (Enemy enemy in enemies)
    {
        totalHP += enemy.Health;
    }
    Console.WriteLine($"\nŁączne zdrowie przeciwników: {totalHP} HP");
}

void StrongestEnemy()
{
    Enemy strongest = null;
    foreach (Enemy enemy in enemies)
    {
        if (strongest == null || enemy.Health > strongest.Health)
        {
            strongest = enemy;
        }
    }

    if (strongest != null)
    {
        Console.WriteLine($"\nNajsilniejszy przeciwnik: {strongest.Name} z {strongest.Health} HP");
    }
}

// int[] tabela = {1 ,2, 3, 4, 5, 6, 7, 8, 9, 10};

// void NajwyższaLiczba()
// {
//     int najwyższa = 0;
//     for (int i = 0; i < tabela.Length; i++)
//     {
//         if (najwyższa == 0 || tabela[i] > najwyższa)
//         {
//             najwyższa = tabela[i];
//         }
//     }
//     Console.WriteLine($"\nNajwyższa liczba w tablicy: {najwyższa}");
// }

// DisplayStatus();

// Console.WriteLine($"\n{gracze[0].Name} spotyka {enemies[0].Name} i zadaje mu 10 obrażeń.");
// enemies[0].TakeDamage(10);

// Console.WriteLine($"\n{gracze[1].Name} został zaatakowany przez {enemies[1].Name} i otrzymuje 15 obrażeń.");
// gracze[1].TakeDamage(15);


// DisplayStatus();

void AttackEnemy()
{
    DisplayAliveEnemies();
    Console.WriteLine("\nWybierz numer przeciwnika, którego chcesz zaatakować:");
    if (int.TryParse(Console.ReadLine(), out int enemyIndex) && enemyIndex >= 1 && enemyIndex <= CountAliveEnemies())
    {
        Enemy selectedEnemy = null;
        int currentIndex = 1;
        foreach (Enemy enemy in enemies)
        {
            if (enemy.IsAlive())
            {
                if (currentIndex == enemyIndex)
                {
                    selectedEnemy = enemy;
                    break;
                }
                currentIndex++;
            }
        }

        if (selectedEnemy != null)
        {
            Console.WriteLine($"Ile chcesz zadać obrażeń {selectedEnemy.Name}?");
            if (int.TryParse(Console.ReadLine(), out int damage) && damage > 0)
            {
                selectedEnemy.TakeDamage(damage);
                Console.WriteLine($"{selectedEnemy.Name} otrzymał {damage} obrażeń.");
            }
            else
            {
                Console.WriteLine("Nieprawidłowa ilość obrażeń. Spróbuj ponownie.");
            }
        }
    }
    else
    {
        Console.WriteLine("Nieprawidłowy wybór. Spróbuj ponownie.");
    }
}

while (true)
{
    DisplayStatus();
    Console.WriteLine("\nWybierz akcję:");
    Console.WriteLine("1. Zaatakuj przeciwnika");
    Console.WriteLine("2. Wyświetl pokonanych przeciwników");
    Console.WriteLine("3. Wyświetl łączne zdrowie przeciwników");
    Console.WriteLine("4. Wyświetl najsilniejszego przeciwnika");
    Console.WriteLine("5. Wyjdź z gry\n");

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AttackEnemy();
            break;
        case "2":
            DisplayFallenEnemies();
            break;
        case "3":
            AllEnemyHP();
            break;
        case "4":
            StrongestEnemy();
            break;
        case "5":
            return;
        default:
            Console.WriteLine("Nieprawidłowy wybór. Spróbuj ponownie.");
            break;
    }
}

public class Player
{
    public string Name { get; }
    public int Health { get; set; }
    public int MaxHealth { get; set;}
    public int Gold { get; set; }
    public int Level { get; set; } = 1;
    public int Experience { get; set; } = 0;

    public Player(string name, int maxHealth, int gold)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Gold = gold;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            Console.WriteLine("Nie można zadać ujemnych obrażeń.");
        }
        else if (!IsAlive())
        {
            Console.WriteLine($"{Name} już nie żyje.");
        }
        else
        {
            Health -= damage;

            if (Health < 0)
            {
                Health = 0;
            }
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Nie można przywrócić ujemnej ilości zdrowia.");
        }
        else
        {
            Health += amount;

            if (Health > MaxHealth)
            {
                Health = MaxHealth;
            }
        }
    }

    public void GainExperience(int amount)
    {
        Experience += amount;

        if (Experience >= Level * 100)
        {
            LevelUp();
        }
    }

    public void LevelUp()
    {
        Level++;
        Experience -= Level * 100;
        MaxHealth += 10;
        Health = MaxHealth;
        Console.WriteLine($"{Name} awansował na poziom {Level}!");
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}

public class Enemy
{
    public string Name { get; }
    public int Health { get; set; }
    public int Damage { get; }

    public Enemy(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        Damage = damage;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            Console.WriteLine("Nie można zadać ujemnych obrażeń.");
        }
        else if (!IsAlive())
        {
            Console.WriteLine($"{Name} już nie żyje.");
        }
        else
        {
            Health -= damage;

            if (Health < 0)
            {
                Health = 0;
            }
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}


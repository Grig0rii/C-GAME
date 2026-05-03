using System;

class Logger
{
    public void Subscribe(Character character)
    {
        character.OnDeath += OnCharacterDeath;
    }

    private void OnCharacterDeath(Character c)
    {
        Console.WriteLine($"[LOG] {c.Name} has died!");
    }
}

class Program
{
    static void Main()
    {
        var warrior = new Warrior("Knight");
        var mage = new Mage("Wizard");
        var goblin = new Goblin("Goblin");

        var logger = new Logger();
        logger.Subscribe(warrior);
        logger.Subscribe(mage);
        logger.Subscribe(goblin);

        // Инвентарь
        warrior.AddItem(new Sword());
        warrior.AddItem(new HealthPotion());

        mage.AddItem(new Bomb());
        mage.AddItem(new HealthPotion());

        // Экипируем меч
        warrior.UseItem(0, warrior);

        Console.WriteLine();

        while (warrior.IsAlive && goblin.IsAlive)
        {
            warrior.Attack(goblin);

            if (goblin.IsAlive)
                goblin.Attack(warrior);

            if (warrior.IsAlive && warrior.Inventory.Count > 0)
                warrior.UseItem(0, warrior);

            Console.WriteLine();
        }

        Console.WriteLine("Battle ended.");
    }
}
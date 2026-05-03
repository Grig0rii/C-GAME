using System;

abstract class Character
{
    protected int Health;
    protected int MaxHealth;
    protected int Damage;
    public string Name { get; set; }
    public bool IsAlive => Health > 0;

    protected Character(string name, int maxHealth, int damage)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Damage = damage;
    }

    public abstract void Attack(Character target);

    public virtual void TakeDamage(int amount)
    {
        if (amount < 0) return;
        Health -= amount;
        if (Health < 0) Health = 0;
        Console.WriteLine($"{Name} took {amount} damage. Current HP: {Health}");
    }

    public virtual void Heal(int amount)
    {
        if (amount < 0) return;
        Health += amount;
        if (Health > MaxHealth) Health = MaxHealth;
        Console.WriteLine($"{Name} healed for {amount}. Current HP: {Health}");
    }
}

class Warrior : Character
{
    private Random rng = new Random();
    public Warrior(string name) : base(name, 100, 15) { }

    public override void Attack(Character target)
    {
        int finalDamage = Damage;
        if (rng.Next(100) < 25)
        {
            finalDamage *= 2;
            Console.Write("[CRIT] ");
        }
        Console.Write($"{Name} attacks {target.Name}: ");
        target.TakeDamage(finalDamage);
    }
}

class Mage : Character
{
    private Random rng = new Random();
    public Mage(string name) : base(name, 80, 10) { }

    public override void Attack(Character target)
    {
        Console.Write($"{Name} casts a spell on {target.Name}: ");
        target.TakeDamage(Damage);
    }

    public void Act(Character enemy, Character ally)
    {
        if (rng.Next(100) < 30)
            ally.Heal(20);
        else
            Attack(enemy);
    }
}

class Goblin : Character
{
    public Goblin(string name) : base(name, 80, 10) { }
    public override void Attack(Character target)
    {
        Console.Write($"{Name} strikes {target.Name}: ");
        target.TakeDamage(Damage);
    }
}

class Program
{
    static void Main()
    {
        Warrior warrior = new Warrior("Knight");
        Mage mage = new Mage("Wizard");
        Goblin goblin1 = new Goblin("Goblin 1");
        Goblin goblin2 = new Goblin("Goblin 2");

        Console.WriteLine("Duels started!\n");

        while ((warrior.IsAlive && goblin1.IsAlive) || (mage.IsAlive && goblin2.IsAlive))
        {
            if (warrior.IsAlive && goblin1.IsAlive)
            {
                warrior.Attack(goblin1);
                if (goblin1.IsAlive) goblin1.Attack(warrior);
            }

            if (mage.IsAlive && goblin2.IsAlive)
            {
                mage.Act(goblin2, mage);
                if (goblin2.IsAlive) goblin2.Attack(mage);
            }

            Console.WriteLine("End of turn\n");
        }

        Console.WriteLine("Final Results:");
        Console.WriteLine($"{warrior.Name}: " + (warrior.IsAlive ? "Victory" : "Defeated"));
        Console.WriteLine($"{mage.Name}: " + (mage.IsAlive ? "Victory" : "Defeated"));
    }
}
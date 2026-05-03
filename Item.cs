namespace ConsoleApp2
{
    using System;

    abstract class Item : IUsable
    {
        public string Name { get; protected set; }
        public bool IsConsumable { get; protected set; }
        public int DamageBonus { get; protected set; }

        public abstract void Use(Character target);
    }

    // ======================
    // Предметы
    // ======================

    class HealthPotion : Item
    {
        public HealthPotion()
        {
            Name = "Health Potion";
            IsConsumable = true;
        }

        public override void Use(Character target)
        {
            target.Heal(30);
        }
    }

    class Sword : Item
    {
        public Sword()
        {
            Name = "Sword";
            DamageBonus = 10;
            IsConsumable = false;
        }

        public override void Use(Character target)
        {
            target.Equip(this);
        }
    }

    class Bomb : Item
    {
        public Bomb()
        {
            Name = "Bomb";
            IsConsumable = true;
        }

        public override void Use(Character target)
        {
            Console.WriteLine($"Bomb explodes on {target.Name}!");
            target.TakeDamage(25);
        }
    }
}
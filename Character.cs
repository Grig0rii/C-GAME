namespace ConsoleApp2 {
    usinusing System;
using System.Collections.Generic;

abstract class Character : IDamageable
    {
        protected int Health;
        protected int MaxHealth;
        protected int BaseDamage;

        public string Name { get; set; }
        public bool IsAlive => Health > 0;

        public List<Item> Inventory { get; } = new List<Item>();
        public Item EquippedItem { get; private set; }

        public event Action<Character> OnDeath;

        protected Character(string name, int maxHealth, int damage)
        {
            Name = name;
            MaxHealth = maxHealth;
            Health = maxHealth;
            BaseDamage = damage;
        }

        public virtual int GetDamage()
        {
            int bonus = EquippedItem?.DamageBonus ?? 0;
            return BaseDamage + bonus;
        }

        public abstract void Attack(IDamageable target);

        public virtual void TakeDamage(int amount)
        {
            if (amount < 0) return;

            Health -= amount;

            if (Health <= 0)
            {
                Health = 0;
                OnDeath?.Invoke(this);
            }

            Console.WriteLine($"{Name} took {amount} damage. HP: {Health}");
        }

        public void Heal(int amount)
        {
            if (amount < 0) return;

            Health += amount;
            if (Health > MaxHealth) Health = MaxHealth;

            Console.WriteLine($"{Name} healed {amount}. HP: {Health}");
        }

        // 🔹 Инвентарь
        public void AddItem(Item item) => Inventory.Add(item);

        public void RemoveItem(Item item) => Inventory.Remove(item);

        public void ShowInventory()
        {
            Console.WriteLine($"{Name} inventory:");
            for (int i = 0; i < Inventory.Count; i++)
            {
                Console.WriteLine($"{i}: {Inventory[i].Name}");
            }
        }

        public void UseItem(int index, Character target)
        {
            if (index < 0 || index >= Inventory.Count) return;

            var item = Inventory[index];
            item.Use(target);

            if (item.IsConsumable)
                RemoveItem(item);
        }

        public void Equip(Item item)
        {
            EquippedItem = item;
            Console.WriteLine($"{Name} equipped {item.Name}");
        }
    }

    // ======================
    // Персонажи
    // ======================

    class Warrior : Character
    {
        private Random rng = new Random();

        public Warrior(string name) : base(name, 100, 15) { }

        public override void Attack(IDamageable target)
        {
            int damage = GetDamage();

            if (rng.Next(100) < 25)
            {
                damage *= 2;
                Console.Write("[CRIT] ");
            }

            Console.Write($"{Name} attacks: ");
            target.TakeDamage(damage);
        }
    }

    class Mage : Character
    {
        private Random rng = new Random();

        public Mage(string name) : base(name, 80, 10) { }

        public override void Attack(IDamageable target)
        {
            Console.Write($"{Name} casts: ");
            target.TakeDamage(GetDamage());
        }

        public void Act(Character enemy)
        {
            if (rng.Next(100) < 30 && Inventory.Count > 0)
                UseItem(0, this);
            else
                Attack(enemy);
        }
    }

    class Goblin : Character
    {
        public Goblin(string name) : base(name, 70, 8) { }

        public override void Attack(IDamageable target)
        {
            Console.Write($"{Name} strikes: ");
            target.TakeDamage(GetDamage());
        }
    }
}
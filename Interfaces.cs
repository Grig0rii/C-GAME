namespace ConsoleApp2
{
    public interface IUsable
    {
        void Use(Character target);
    }

    public interface IDamageable
    {
        void TakeDamage(int amount);
        bool IsAlive { get; }
    }
}
using System;

namespace DesignPatterns.DecoratorTask
{
    public abstract class Hero
    {
        public string Name { get; protected set; }

        public abstract int GetPower();
        public abstract string GetDescription();
    }

    public class Warrior : Hero
    {
        public Warrior() { Name = "Воїн"; }
        public override int GetPower() => 50;
        public override string GetDescription() => Name;
    }

    public class Mage : Hero
    {
        public Mage() { Name = "Маг"; }
        public override int GetPower() => 30;
        public override string GetDescription() => Name;
    }

    public class Palladin : Hero
    {
        public Palladin() { Name = "Паладин"; }
        public override int GetPower() => 45;
        public override string GetDescription() => Name;
    }

    public abstract class InventoryDecorator : Hero
    {
        protected Hero _hero;

        public InventoryDecorator(Hero hero)
        {
            _hero = hero;
        }

        public override int GetPower() => _hero.GetPower();
        public override string GetDescription() => _hero.GetDescription();
    }


    public class Clothing : InventoryDecorator
    {
        public Clothing(Hero hero) : base(hero) { }

        public override int GetPower() => _hero.GetPower() + 10;
        public override string GetDescription() => _hero.GetDescription() + " + [Мантія/Броня]";
    }

    public class Weapon : InventoryDecorator
    {
        public Weapon(Hero hero) : base(hero) { }

        public override int GetPower() => _hero.GetPower() + 25;
        public override string GetDescription() => _hero.GetDescription() + " + [Зброя]";
    }

    public class Artifact : InventoryDecorator
    {
        public Artifact(Hero hero) : base(hero) { }

        public override int GetPower() => _hero.GetPower() + 15;
        public override string GetDescription() => _hero.GetDescription() + " + [Артефакт]";
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Система екіпірування Героїв (Патерн Декоратор)\n");

            Hero warrior = new Warrior();
            Console.WriteLine($"БАЗОВИЙ: {warrior.GetDescription()} | Сила: {warrior.GetPower()}\n");

            warrior = new Clothing(warrior);
            warrior = new Weapon(warrior);
            warrior = new Artifact(warrior);

            Console.WriteLine($"ЕКІПІРОВАНИЙ: {warrior.GetDescription()} | Загальна сила: {warrior.GetPower()}\n");

            Hero mage = new Mage();
            mage = new Clothing(mage);
            mage = new Artifact(mage);
            Console.WriteLine($"ЕКІПІРОВАНИЙ: {mage.GetDescription()} | Загальна сила: {mage.GetPower()}\n");

            Hero palladin = new Palladin();
            palladin = new Weapon(palladin);
            palladin = new Weapon(palladin);
            Console.WriteLine($"ЕКІПІРОВАНИЙ: (2 спорядження одного типу): {palladin.GetDescription()} | Загальна сила: {palladin.GetPower()}\n");

            Console.ReadLine();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace Task5_Builder
{
    public class Character
    {
        public string Type { get; set; }
        public double Height { get; set; }
        public string Build { get; set; }
        public string HairColor { get; set; }
        public string EyeColor { get; set; }
        public List<string> Inventory { get; set; } = new List<string>();
        public List<string> Deeds { get; set; } = new List<string>();

        public override string ToString()
        {
            return $"--- {Type} ---\nHeight: {Height}, Build: {Build}, Hair: {HairColor}, Eyes: {EyeColor}\n" +
                   $"Inventory: [{string.Join(", ", Inventory)}]\n" +
                   $"Deeds: [{string.Join(", ", Deeds)}]\n";
        }
    }

    public interface ICharacterBuilder
    {
        ICharacterBuilder SetHeight(double height);
        ICharacterBuilder SetBuild(string build);
        ICharacterBuilder SetHairColor(string color);
        ICharacterBuilder SetEyeColor(string color);
        ICharacterBuilder AddInventoryItem(string item);
        ICharacterBuilder AddDeed(string deed);
        Character GetResult();
        void Reset();
    }

    public class HeroBuilder : ICharacterBuilder
    {
        private Character _character = new Character { Type = "Hero" };

        public void Reset() => _character = new Character { Type = "Hero" };

        public ICharacterBuilder SetHeight(double height) { _character.Height = height; return this; }
        public ICharacterBuilder SetBuild(string build) { _character.Build = build; return this; }
        public ICharacterBuilder SetHairColor(string color) { _character.HairColor = color; return this; }
        public ICharacterBuilder SetEyeColor(string color) { _character.EyeColor = color; return this; }
        
        public ICharacterBuilder AddInventoryItem(string item) 
        { 
            _character.Inventory.Add(item); 
            return this; 
        }

        public ICharacterBuilder AddDeed(string deed) 
        {
            _character.Deeds.Add("Good deed: " + deed);
            return this;
        }

        public Character GetResult() => _character;
    }

    public class EnemyBuilder : ICharacterBuilder
    {
        private Character _character = new Character { Type = "Enemy" };

        public void Reset() => _character = new Character { Type = "Enemy" };

        public ICharacterBuilder SetHeight(double height) { _character.Height = height; return this; }
        public ICharacterBuilder SetBuild(string build) { _character.Build = build; return this; }
        public ICharacterBuilder SetHairColor(string color) { _character.HairColor = color; return this; }
        public ICharacterBuilder SetEyeColor(string color) { _character.EyeColor = color; return this; }

        public ICharacterBuilder AddInventoryItem(string item)
        {
            _character.Inventory.Add(item);
            return this;
        }

        public ICharacterBuilder AddDeed(string deed)
        {
            _character.Deeds.Add("Evil deed: " + deed);
            return this;
        }

        public Character GetResult() => _character;
    }

    public class Director
    {
        private ICharacterBuilder _builder;

        public Director(ICharacterBuilder builder)
        {
            _builder = builder;
        }

        public void ChangeBuilder(ICharacterBuilder builder)
        {
            _builder = builder;
        }

        public void ConstructWarrior()
        {
            _builder.Reset();
            _builder.SetHeight(180)
                    .SetBuild("Muscular")
                    .SetHairColor("Black")
                    .SetEyeColor("Brown")
                    .AddInventoryItem("Sword")
                    .AddInventoryItem("Shield")
                    .AddDeed("Saved the village");
        }
        
        public void ConstructVillain()
        {
            _builder.Reset();
            _builder.SetHeight(190)
                    .SetBuild("Thin")
                    .SetHairColor("Grey")
                    .SetEyeColor("Red")
                    .AddInventoryItem("Dagger")
                    .AddDeed("Stole the treasure");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Builder\n");

            HeroBuilder heroBuilder = new HeroBuilder();
            EnemyBuilder enemyBuilder = new EnemyBuilder();
            Director director = new Director(heroBuilder);
            
            Console.WriteLine("Creating Hero via Director...");
            director.ConstructWarrior();
            Character hero = heroBuilder.GetResult();
            Console.WriteLine(hero);
            
            Console.WriteLine("Creating Enemy via Director...");
            director.ChangeBuilder(enemyBuilder);
            director.ConstructVillain();
            Character enemy = enemyBuilder.GetResult();
            Console.WriteLine(enemy);
            Console.WriteLine("Creating Custom Hero manually...");
            heroBuilder.Reset();
            Character myHero = heroBuilder.SetHeight(160)
                                          .SetBuild("Athletic")
                                          .SetHairColor("Blonde")
                                          .SetEyeColor("Blue")
                                          .AddInventoryItem("Bow")
                                          .AddDeed("Helped a cat")
                                          .GetResult();
            Console.WriteLine(myHero);

            Console.ReadKey();
        }
    }
}
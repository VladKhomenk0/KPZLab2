using System;
using System.Collections.Generic;

namespace Task4_Prototype
{
    public class Virus : ICloneable
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double Weight { get; set; }
        public string Type { get; set; }
        public List<Virus> Children { get; set; } = new List<Virus>();

        public Virus(string name, int age, double weight, string type)
        {
            Name = name;
            Age = age;
            Weight = weight;
            Type = type;
        }

        public void AddChild(Virus child)
        {
            Children.Add(child);
        }
        
        public object Clone()
        {
            Virus newVirus = new Virus(this.Name, this.Age, this.Weight, this.Type);
            
            foreach (var child in this.Children)
            {
                newVirus.AddChild((Virus)child.Clone());
            }

            return newVirus;
        }

        public override string ToString()
        {
            return $"{Name} (Type: {Type}, Children: {Children.Count})";
        }

        public void PrintHierarchy(string indent = "")
        {
            Console.WriteLine($"{indent}- {this}");
            foreach (var child in Children)
            {
                child.PrintHierarchy(indent + "  ");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Prototype\n");
            
            Virus grandParent = new Virus("GrandParent", 5, 0.5, "Covid");
            Virus parent1 = new Virus("Parent1", 3, 0.3, "Covid");
            Virus parent2 = new Virus("Parent2", 3, 0.3, "Covid");
            Virus child1 = new Virus("Child1", 1, 0.1, "Covid");

            grandParent.AddChild(parent1);
            grandParent.AddChild(parent2);
            parent1.AddChild(child1);

            Console.WriteLine("Original Virus Family:");
            grandParent.PrintHierarchy();
            
            Console.WriteLine("\nCloning GrandParent...");
            Virus clonedGrandParent = (Virus)grandParent.Clone();
            
            clonedGrandParent.Name = "Cloned_GrandParent";
            clonedGrandParent.Children[0].Name = "Cloned_Parent1"; 

            Console.WriteLine("\nCloned Virus Family (Modified):");
            clonedGrandParent.PrintHierarchy();

            Console.WriteLine("\nOriginal Virus Family (Unchanged check):");
            grandParent.PrintHierarchy();

            Console.ReadKey();
        }
    }
}
namespace Abstraction
{
  public abstract class Animal
  {
    protected string name;
    public void MakeSound()
    {
      Console.WriteLine("The animal is making a sound");
    }

    public abstract void Eat();
    
  }

  // public abstract class Dog: Animal
  public class Dog: Animal
  {
    public override void Eat()
    {
      Console.WriteLine("The dog is eating...");
    }
  }

  public class Bird: Animal
  {
    public override void Eat()
    {
      Console.WriteLine("You are about to feed a bird. What do you want to give it?");
      var food = Console.ReadLine();
      Console.WriteLine($"The bird is eating {food}");
    }
  }
}
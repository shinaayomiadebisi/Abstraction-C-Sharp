// See https://aka.ms/new-console-template for more information
using Abstraction;

Console.WriteLine("-----------------------------------");
Console.WriteLine("------------Abstraction------------");
var animal = new Dog();
animal.Eat();
animal.MakeSound();

// var bird = new Bird();
// bird.Eat();

Console.WriteLine("------------Shape Example------------");
var square = new Square(10);
Console.WriteLine(
  $"THe area of the square is: {square.Area()}\n" +
  $"The perimeter of the square is {square.Perimeter()}\n"
);

var rect = new Rectangle(10, 20);
Console.WriteLine(
  $"THe area of the rectangle is: {rect.Area()}\n" +
  $"The perimeter of the rectangle is {rect.Perimeter()}\n"
);
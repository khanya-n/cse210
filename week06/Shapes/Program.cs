using System;

class Program
{
    static void Main(string[] args)
    {
        Square square = new Square("red", 7.5);
        Rectangle rectangle = new Rectangle("yellow", 8.25, 4.5);
        Circle circle = new Circle("blue", 8.75);
        List<Shape> shapes = [square, rectangle, circle];

        foreach (Shape shape in shapes)
        {
            Console.WriteLine(shape.GetColor());
            Console.WriteLine(shape.GetArea());
        }
    }
}
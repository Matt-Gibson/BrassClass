// See https://aka.ms/new-console-template for more information
Console.WriteLine("Dan..... need I say more?");



// Required Creating of an instance of the class
Car car= new Car();


Console.WriteLine("Ok Dan, let's play nice..... just give me the Make of your car and then the model, no weird number junk");
Console.WriteLine("Make please: ");
car.Make = Console.ReadLine();
Console.WriteLine("And the model: ");
car.Model = Console.ReadLine();

Console.WriteLine("Now lets take her for a spin!");
car.Drive();

Console.WriteLine("Till next time Dan.");


// Required Class def with props and at least 1 method
public class Car
{
    public string Make { get; set;}
    public string Model { get; set;}

    public void Drive()
    {
        Console.WriteLine($"The {Make} {Model} zooms down the road!");
    }
}

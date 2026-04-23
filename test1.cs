string msg = "Hello, World!";
Console.WriteLine(msg);


var name = "Alice";
var age = 30;
string msg2 = $"Hello, World! My name is {name} and I am {age} years old.";
Console.WriteLine(msg2);

for (int i = 0; i < 5; i++)
{
    Console.WriteLine($"Iteration {i}");
}

int x = 0;
while (x < 5)
{
    Console.WriteLine($"x is {x}");
    x++;
}

// Create an instance of the class
Product p = new Product();
p.Name = "Keyboard";
p.Price = 49.99;
p.InStock = true;

Console.WriteLine(p.GetSummary());
// Output: Keyboard costs €49.99. In stock: True



public class Product
{
    // Properties — the data
    public string Name { get; set; }
    public double Price { get; set; }
    public bool InStock { get; set; }

    // Method — the behaviour
    public string GetSummary()
    {
        return $"{Name} costs €{Price}. In stock: {InStock}";
    }
}


public class Army
{
    public string Name { get; set; }
    public int Size { get; set; }
    public string Country { get; set; }

    public string GetSummary()
    {
        return $"{Name} is an army from {Country} with a size of {Size} soldiers.";
    }
}

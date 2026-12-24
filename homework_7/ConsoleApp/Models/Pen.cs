namespace ConsoleApp.Models;

public class Pen
{
    public string Name { get; set; }
    public string Colour { get; set; }
    public string Size { get; set; }
    public decimal Price { get; set; }

    public Pen(string name, string colour, string size, decimal price)
    {
        Name = name;
        Colour = colour;
        Size = size;
        Price = price;
    }
}

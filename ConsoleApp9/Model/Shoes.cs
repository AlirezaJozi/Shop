namespace ConsoleApp9;

public class Shoes : Item
{
    int size;
    string color;
    public Shoes(string name, int price ,int size, string color) : base(name, price)
    {
        this.size = size;
        this.color = color;
    }
}
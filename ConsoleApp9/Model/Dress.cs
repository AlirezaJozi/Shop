using System.Transactions;

namespace ConsoleApp9;

public class Dress : Item
{
    string color;
    public Dress(string name, int price, string color) : base(name, price)
    {
        this.color = color;
    }
}
public class Rectangle : Shape
{
    private double _Length;
    private double _breadth;

    public Rectangle(string color, double length, double breadth) : base (color)
    {
        _Length = length;
        _breadth = breadth;
    }

    public override double GetArea()
    {
        return _Length  * _breadth;
    }

}
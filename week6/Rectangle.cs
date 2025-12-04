namespace week6;

public class Rectangle
{
    public double Length { get; set; }
    public double Width { get; set; }

    // Expression-bodied properties
    public double Area => Length * Width;

    // Expression-bodied method
    public double GetArea() => Length * Width;

    // Perimeter (expression-bodied)
    public double GetPerimeter() => 2 * (Length + Width);
}

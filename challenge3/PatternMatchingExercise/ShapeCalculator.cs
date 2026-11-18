namespace OrderProcessing;

// Base class for shapes
public abstract class Shape
{
    public string Name { get; set; } = string.Empty;
}

// Different shape types
public class Circle : Shape
{
    public double Radius { get; set; }
}

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }
}

public class Triangle : Shape
{
    public double Base { get; set; }
    public double Height { get; set; }
}

public class Square : Shape
{
    public double Side { get; set; }
}

public class ShapeCalculator
{
    public void CalculateAreas()
    {
        List<Shape> shapes = GetSampleShapes();

        foreach (Shape shape in shapes)
        {
            // TODO: This type checking pattern is verbose - pattern matching would help!
            // Consider using type patterns with switch expressions
            CalculateAndPrintArea(shape);
        }
    }

    private void CalculateAndPrintArea(Shape shape)
    {
        double area = 0.0;
        string shapeType = string.Empty;

        // TODO: This is a classic scenario for switch expressions with type patterns
        // The repetitive type checking and casting can be eliminated

        if (shape.GetType() == typeof(Circle))
        {
            Circle circle = (Circle)shape;
            area = Math.PI * circle.Radius * circle.Radius;
            shapeType = "Circle";
        }
        else if (shape.GetType() == typeof(Rectangle))
        {
            Rectangle rectangle = (Rectangle)shape;
            area = rectangle.Width * rectangle.Height;
            shapeType = "Rectangle";
        }
        else if (shape.GetType() == typeof(Triangle))
        {
            Triangle triangle = (Triangle)shape;
            area = 0.5 * triangle.Base * triangle.Height;
            shapeType = "Triangle";
        }
        else if (shape.GetType() == typeof(Square))
        {
            Square square = (Square)shape;
            area = square.Side * square.Side;
            shapeType = "Square";
        }
        else
        {
            Console.WriteLine($"Unknown shape type: {shape.Name}");
            return;
        }

        Console.WriteLine($"{shapeType} '{shape.Name}': Area = {area:F2}");

        // TODO: Instead of if-else chains, consider using pattern matching with relational operators
        if (area < 10)
        {
            Console.WriteLine("  Classification: Small");
        }
        else if (area >= 10 && area < 50)
        {
            Console.WriteLine("  Classification: Medium");
        }
        else if (area >= 50 && area < 100)
        {
            Console.WriteLine("  Classification: Large");
        }
        else if (area >= 100)
        {
            Console.WriteLine("  Classification: Extra Large");
        }
    }

    private List<Shape> GetSampleShapes()
    {
        return
        [
            new Circle { Name = "Small Circle", Radius = 2.5 },
            new Circle { Name = "Large Circle", Radius = 8.0 },
            new Rectangle { Name = "Door", Width = 3.0, Height = 7.0 },
            new Rectangle { Name = "Window", Width = 4.0, Height = 3.0 },
            new Triangle { Name = "Roof", Base = 10.0, Height = 5.0 },
            new Square { Name = "Tile", Side = 2.0 },
            new Square { Name = "Canvas", Side = 12.0 }
        ];
    }
}

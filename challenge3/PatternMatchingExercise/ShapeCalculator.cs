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
        (double area, string shapeType) = shape switch
        {
            Circle circle => (Math.PI * circle.Radius * circle.Radius, "Circle"),
            Rectangle rectangle => (rectangle.Width * rectangle.Height, "Rectangle"),
            Triangle triangle => (0.5 * triangle.Base * triangle.Height, "Triangle"),
            Square square => (square.Side * square.Side, "Square"),
            _ => (0.0, string.Empty)
        };

        if (area is 0.0 && string.IsNullOrEmpty(shapeType))
        {
            Console.WriteLine($"Unknown shape type: {shape.Name}");
            return;
        }

        Console.WriteLine($"{shapeType} '{shape.Name}': Area = {area:F2}");

        Console.WriteLine(area switch
        {
            < 10 => "  Classification: Small",
            >= 10 and < 50 => "  Classification: Medium",
            >= 50 and < 100 => "  Classification: Large",
            >= 100 => "  Classification: Extra Large",
            double.NaN => throw new ArgumentException()
        });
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

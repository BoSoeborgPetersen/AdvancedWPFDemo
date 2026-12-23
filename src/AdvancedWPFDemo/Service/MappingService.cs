namespace AdvancedWPFDemo.Service;

public class MappingService()
{
    public static Diagram Map(IList<ShapeViewModel> shapes, IList<LineViewModel> lines) => new(
        shapes.Select<ShapeViewModel, Shape>(s => s is SquareViewModel ?
            new Square(s.Number, new((int)s.Position.X, (int)s.Position.Y), new((int)s.Size.Width, (int)s.Size.Height), s.Data) :
            new Circle(s.Number, new((int)s.Position.X, (int)s.Position.Y), new((int)s.Size.Width, (int)s.Size.Height), s.Data)).ToList(),
        lines.Select(l => l is DashLineViewModel ?
            new DashLine(l.From.Number, l.To.Number, l.Label) :
            new Line(l.From.Number, l.To.Number, l.Label)).ToList());

    public static (IList<ShapeViewModel>, IList<LineViewModel>) Unmap(Diagram diagram, bool keepNumbers = true)
    {
        var shapes = diagram.Shapes.Select<Shape, ShapeViewModel>(s => s is Square ?
            new SquareViewModel() { Position = new(s.Position.X, s.Position.Y), Size = new(s.Size.Width, s.Size.Height), Data = s.Data } :
            new CircleViewModel() { Position = new(s.Position.X, s.Position.Y), Size = new(s.Size.Width, s.Size.Height), Data = s.Data }).ToList();
        // Lines refer to the numbers in the diagram, which are not the numbers of the new shapes when pasting.
        var shapesByNumber = diagram.Shapes.Zip(shapes).ToDictionary(x => x.First.Number, x => x.Second);
        if (keepNumbers)
            foreach (var (number, shape) in shapesByNumber) shape.Number = number;

        var lines = diagram.Lines.Where(l => shapesByNumber.ContainsKey(l.FromNumber) && shapesByNumber.ContainsKey(l.ToNumber)).Select(l => l is DashLine ?
            new DashLineViewModel() { From = shapesByNumber[l.FromNumber], To = shapesByNumber[l.ToNumber], Label = l.Label } :
            new LineViewModel() { From = shapesByNumber[l.FromNumber], To = shapesByNumber[l.ToNumber], Label = l.Label }).ToList();
        return (shapes, lines);
    }
}

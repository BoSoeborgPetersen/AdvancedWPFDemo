namespace AdvancedWPFDemo.Model;

[JsonDerivedType(typeof(Circle), nameof(Circle))]
[JsonDerivedType(typeof(Square), nameof(Square))]
public abstract record Shape(int Number, Point Position, Size Size, List<string> Data);

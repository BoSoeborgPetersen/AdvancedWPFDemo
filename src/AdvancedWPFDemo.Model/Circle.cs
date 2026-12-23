namespace AdvancedWPFDemo.Model;

public record Circle(int Number, Point Position, Size Size, List<string> Data) : Shape(Number, Position, Size, Data);

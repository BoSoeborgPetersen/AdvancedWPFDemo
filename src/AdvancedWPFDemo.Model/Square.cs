namespace AdvancedWPFDemo.Model;

public record Square(int Number, Point Position, Size Size, List<string> Data) : Shape(Number, Position, Size, Data);

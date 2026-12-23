namespace AdvancedWPFDemo.Model;

[JsonDerivedType(typeof(DashLine))]
public record Line(int FromNumber, int ToNumber, string Label);

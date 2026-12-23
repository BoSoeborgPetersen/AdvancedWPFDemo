namespace AdvancedWPFDemo.Model;

[JsonDerivedType(typeof(DashLine), nameof(DashLine))]
public record Line(int FromNumber, int ToNumber, string Label);

namespace ToolsFramework.LinearyAlgebra
{
    public class Constraint
    {
        public required string ConstraintName { get; init; }

        public required Coefficient[] Coefficients { get; init; }

        public required float ConstantX { get; init; }

        public required float ConstantY { get; init; }
    }
}
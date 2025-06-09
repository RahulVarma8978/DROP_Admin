 namespace CPPA.SharedKernel.Filtering
{
    public class FilterCondition
    {
        public string PropertyName { get; set; } = string.Empty;
        public FilterOperator Operator { get; set; }
        public object? Value { get; set; }
        public object? Value2 { get; set; } // For BETWEEN operation
        public string? LogicalConnector { get; set; } = "AND"; // AND or OR
    }
}

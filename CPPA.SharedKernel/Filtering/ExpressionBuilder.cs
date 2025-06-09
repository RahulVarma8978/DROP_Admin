using System.Linq.Expressions;
using System.Reflection;

namespace CPPA.SharedKernel.Filtering
{
    public static class ExpressionBuilder
    {
        public static Expression<Func<T, bool>> BuildPredicate<T>(IList<FilterCondition> filters)
        {
            if (filters == null || filters.Count == 0)
                return x => true;

            ParameterExpression param = Expression.Parameter(typeof(T), "x");
            Expression? body = null;

            foreach (var filter in filters)
            {
                Expression? exp = BuildSingleExpression<T>(param, filter);

                if (exp == null)
                    continue;

                if (body == null)
                {
                    body = exp;
                }
                else
                {
                    if (filter.LogicalConnector?.ToUpper() == "OR")
                        body = Expression.OrElse(body, exp);
                    else
                        body = Expression.AndAlso(body, exp);
                }
            }

            return Expression.Lambda<Func<T, bool>>(body!, param);
        }

        private static Expression? BuildSingleExpression<T>(ParameterExpression param, FilterCondition filter)
        {
            PropertyInfo? property = typeof(T).GetProperty(filter.PropertyName);

            if (property == null)
                return null;

            MemberExpression member = Expression.Property(param, property);
            ConstantExpression constant = Expression.Constant(filter.Value);
            ConstantExpression? constant2 = filter.Value2 != null ? Expression.Constant(filter.Value2) : null;

            switch (filter.Operator)
            {
                case FilterOperator.Equals:
                    return Expression.Equal(member, Expression.Convert(constant, property.PropertyType));

                case FilterOperator.NotEquals:
                    return Expression.NotEqual(member, Expression.Convert(constant, property.PropertyType));

                case FilterOperator.Contains:
                case FilterOperator.StartsWith:
                case FilterOperator.EndsWith:
                    if (property.PropertyType != typeof(string))
                        throw new InvalidOperationException($"Operation {filter.Operator} only supported for strings.");
                    MethodInfo method = typeof(string).GetMethod(filter.Operator.ToString(), new[] { typeof(string) })!;
                    return Expression.Call(member, method, constant);

                case FilterOperator.GreaterThan:
                    return Expression.GreaterThan(member, Expression.Convert(constant, property.PropertyType));

                case FilterOperator.LessThan:
                    return Expression.LessThan(member, Expression.Convert(constant, property.PropertyType));

                case FilterOperator.GreaterThanOrEqual:
                    return Expression.GreaterThanOrEqual(member, Expression.Convert(constant, property.PropertyType));

                case FilterOperator.LessThanOrEqual:
                    return Expression.LessThanOrEqual(member, Expression.Convert(constant, property.PropertyType));

                case FilterOperator.Between:
                    if (constant2 == null)
                        throw new InvalidOperationException("Between operation needs two values.");
                    var greaterThanOrEqual = Expression.GreaterThanOrEqual(member, Expression.Convert(constant, property.PropertyType));
                    var lessThanOrEqual = Expression.LessThanOrEqual(member, Expression.Convert(constant2, property.PropertyType));
                    return Expression.AndAlso(greaterThanOrEqual, lessThanOrEqual);

                default:
                    throw new NotSupportedException($"Filter operation {filter.Operator} is not supported.");
            }
        }
    }
}

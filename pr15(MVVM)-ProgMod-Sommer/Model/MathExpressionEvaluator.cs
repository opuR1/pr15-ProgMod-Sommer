using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr15_MVVM__ProgMod_Sommer.Model
{
    public interface IExpressionEvaluator
    {
        double Evaluate(string expression);
    }

    public class MathExpressionEvaluator : IExpressionEvaluator
    {
        public double Evaluate(string expression)
        {
            try
            {
                string processedExpression = expression
                    .Replace("sin", "")
                    .Replace("cos", "")
                    .Replace("sqrt", "");

                var dataTable = new System.Data.DataTable();
                var result = dataTable.Compute(expression, string.Empty);
                return Convert.ToDouble(result);
            }
            catch (DivideByZeroException)
            {
                throw new InvalidExpressionException("Деление на ноль невозможно.", null);
            }
            catch (Exception ex)
            {
                throw new InvalidExpressionException($"Некорректное выражение: {ex.Message}", ex);
            }
        }
    }

    public class InvalidExpressionException : Exception
    {
        public InvalidExpressionException(string message, Exception inner) : base(message, inner) { }
    }
}

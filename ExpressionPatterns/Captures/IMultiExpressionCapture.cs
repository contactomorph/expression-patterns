using System.Linq.Expressions;

namespace ExpressionPatterns.Captures;

public interface IMultiExpressionCapture
{
    ExpressionCapture<Expression> this[MultiExpressionIndex index] { get; }
}
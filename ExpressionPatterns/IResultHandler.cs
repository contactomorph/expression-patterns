using System.Collections.Immutable;
using System.Linq.Expressions;
using ExpressionPatterns.Captures;

namespace ExpressionPatterns;

public interface IResultHandler
{
    Expression ParsedExpression { get; }
    
    TValue GetValue<TValue>(ITypedValueCapture<TValue> capture);
    object? GetDynamic<TMarked>(IDynamicValueCapture<TMarked> capture);
    
    TExpr Get<TExpr>(ExpressionCapture<TExpr> capture) where TExpr : Expression;
    ImmutableArray<Expression> GetAll(IMultiExpressionCapture capture);
}
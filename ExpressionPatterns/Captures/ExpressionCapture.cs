using System;
using System.Linq.Expressions;

namespace ExpressionPatterns.Captures;

public sealed class ExpressionCapture<TExpr> where TExpr : Expression
{
    public static ExpressionSpec<TExpr> operator&(
        ExpressionCapture<TExpr> capture,
        ExpressionCondition<TExpr> condition)
    {
        throw new NotImplementedException();
    }
}

public sealed class ExpressionCondition<TExpr> where TExpr : Expression
{
}

public sealed class ExpressionSpec<TExpr> where TExpr : Expression
{
    private ExpressionSpec() { }
    
    public static implicit operator ExpressionSpec<TExpr>(ExpressionCapture<TExpr> capture)
    {
        throw new NotImplementedException();
    }
    
    public static implicit operator ExpressionSpec<TExpr>(ExpressionCondition<TExpr> condition)
    {
        throw new NotImplementedException();
    }
}
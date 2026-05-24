using System;
using System.Linq.Expressions;
using ExpressionPatterns.Captures;

namespace ExpressionPatterns;

public static class ExParsing
{
    public static IExpressionShape<T> Declare<T>(Expression<Func<IExpressionHandler, T>> declaration)
    {
        throw new NotImplementedException();
    }

    public static IExpressionRule<T, TState> Either<T, TState>(IExpressionRule<T, TState> ex1, IExpressionRule<T, TState> ex2)
    {
        throw new NotImplementedException();
    }

    public static IExpressionRule<T, TState> Either<T, TState>(IExpressionRule<T, TState> ex1, IExpressionRule<T, TState> ex2, IExpressionRule<T, TState> ex3)
    {
        throw new NotImplementedException();
    }

    public static IExpressionRule<T, TState> Either<T, TState>(IExpressionRule<T, TState> ex1, IExpressionRule<T, TState> ex2, IExpressionRule<T, TState> ex3, IExpressionRule<T, TState> ex4)
    {
        throw new NotImplementedException();
    }

    public static IExpressionRule<T, TState> Either<T, TState>(IExpressionRule<T, TState> ex1, IExpressionRule<T, TState> ex2, IExpressionRule<T, TState> ex3, IExpressionRule<T, TState> ex4, IExpressionRule<T, TState> ex5)
    {
        throw new NotImplementedException();
    }

    public static IExpressionRule<T, TState> Either<T, TState>(IExpressionRule<T, TState> ex1, IExpressionRule<T, TState> ex2, IExpressionRule<T, TState> ex3, IExpressionRule<T, TState> ex4, IExpressionRule<T, TState> ex5, IExpressionRule<T, TState> ex6)
    {
        throw new NotImplementedException();
    }
    
    public static ITypedValueCapture<T> CreateValueCapture<T>()
    {
        throw new NotImplementedException();
    }

    public static IDynamicValueCapture<TMarked> CreateDynamicValueCapture<TMarked>()
    {
        throw new NotImplementedException();
    }

    public static ExpressionCapture<Expression> CreateCapture()
    {
        throw new NotImplementedException();
    }

    public static ExpressionCapture<TExpr> CreateCapture<TExpr>() where TExpr : Expression
    {
        throw new NotImplementedException();
    }

    public static IMultiExpressionCapture CreateMultiCapture()
    {
        throw new NotImplementedException();
    }
    
    public static IExpressionParser<T, TState> Compile<T, TState>(this IExpressionRule<T, TState> rule)
    {
        throw new NotImplementedException();
    }
}
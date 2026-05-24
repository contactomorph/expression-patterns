using System;

namespace ExpressionPatterns;

public interface IExpressionRule<T, out TState>
{
    IExpressionRule<T, TState2> Map<TState2>(Func<TState, TState2> transform);
}
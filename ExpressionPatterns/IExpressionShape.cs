using System;

namespace ExpressionPatterns;

public interface IExpressionShape<T>
{
    IExpressionRule<T, TState> Map<TState>(Func<IResultHandler, TState> transform);
}
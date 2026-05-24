using System;
using System.Linq.Expressions;

namespace ExpressionPatterns;

public interface IExpressionParser<T, TState>
{
    public ParsingResult<TState> TryParse(Expression<Func<T>> expression);
}

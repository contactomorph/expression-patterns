using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace ExpressionPatterns.Tests;

public sealed record NewWitness(
    Type ConstructedType,
    ConstructorInfo? Constructor,
    IReadOnlyList<Expression> Arguments,
    IReadOnlyList<MemberInfo> Members)
{
    public static NewWitness From(NewExpression expression, Expression[] arguments)
    {
        return new NewWitness(
            expression.Type,
            expression.Constructor,
            expression.Arguments,
            expression.Members is null
                ? (IReadOnlyList<MemberInfo>)Array.Empty<MemberInfo>()
                : expression.Members);
    }
}


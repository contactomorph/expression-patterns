using System;
using System.Linq.Expressions;
using System.Reflection;

namespace ExpressionPatterns.Tests;

public class Sql
{
    public static Sql Comp<T>(ParameterExpression p, MemberInfo access, ExpressionType nodeType, T value)
    {
        throw new NotImplementedException();
    }
    
    public static Sql BinaryBooleanOp(Sql left, ExpressionType nodeType, Sql right)
    {
        throw new NotImplementedException();
    }
    
    public static Sql Not(Sql exp)
    {
        throw new NotImplementedException();
    }

    public static Sql Contains<T>(ParameterExpression p, MemberInfo access, T value)
    {
        throw new NotImplementedException();
    }
}
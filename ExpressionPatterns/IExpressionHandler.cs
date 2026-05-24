using System;
using System.Linq.Expressions;
using ExpressionPatterns.Captures;
using ExpressionPatterns.MetaTypes;

namespace ExpressionPatterns;

public interface IExpressionHandler
{
    IParameterSet<T> AnyOf<T>(params T[] values);
    
    T Call<T, TState>(IExpressionRule<T, TState> rule, IValueCapture<TState> capture);
    
    T Either<T>(T x1, T x2);
    T Either<T>(T x1, T x2, T x3);
    T Either<T>(T x1, T x2, T x3, T x4);
    T Either<T>(T x1, T x2, T x3, T x4, T x5);
    T Either<T>(T x1, T x2, T x3, T x4, T x5, T x6);
    T Either<T>(T x1, T x2, T x3, T x4, T x5, T x6, T x7, params T[] others);
    
    T MatchAnyExp<T>();
    T MatchAnyExp<T>(ExpressionCapture<Expression> capture);
    DoesNotMatter MatchAnyExp();
    DoesNotMatter MatchAnyExp(ExpressionCapture<Expression> capture);
    
    T MatchLiteral<T>();
    T MatchLiteral<T>(IValueCapture<T> capture);
    T MatchLiteral<T>(ExpressionCapture<ConstantExpression> capture);
    DoesNotMatter MatchLiteral();
    DoesNotMatter MatchLiteral(IValueCapture<object?> capture);
    DoesNotMatter MatchLiteral(ExpressionCapture<ConstantExpression> capture);
    
    T MatchParameter<T>();
    T MatchParameter<T>(ExpressionCapture<ParameterExpression> capture);
    DoesNotMatter MatchParameter();
    DoesNotMatter MatchParameter(ExpressionCapture<ParameterExpression> capture);
    
    T MatchPropertyAccess<T>(object? target);
    T MatchPropertyAccess<T>(object? target, ExpressionCapture<MemberExpression> capture);
    DoesNotMatter MatchPropertyAccess(object? target);
    DoesNotMatter MatchPropertyAccess(object? target, ExpressionCapture<MemberExpression> capture);
    
    T MatchBinaryOperator<T>(IParameterSet<ExpressionType> allowedTypes, object? p1, object? p2);
    T MatchBinaryOperator<T>(IParameterSet<ExpressionType> allowedTypes, object? p1, object? p2, ExpressionCapture<BinaryExpression> capture);
    DoesNotMatter MatchBinaryOperator(IParameterSet<ExpressionType> allowedTypes, object? p1, object? p2);
    DoesNotMatter MatchBinaryOperator(IParameterSet<ExpressionType> allowedTypes, object? p1, object? p2, ExpressionCapture<BinaryExpression> capture);
    
    T MatchNew<T>(IDynamicSequence constructorParameters);
    T MatchNew<T>(IDynamicSequence constructorParameters, ExpressionCapture<NewExpression> capture);
    T MatchNew<T>(IDynamicSequence constructorParameters, IBindingSequence bindings);
    T MatchNew<T>(IDynamicSequence constructorParameters, IBindingSequence bindings, ExpressionCapture<NewExpression> capture);
    DoesNotMatter MatchNew(IDynamicSequence constructorParameters);
    DoesNotMatter MatchNew(IDynamicSequence constructorParameters, ExpressionCapture<NewExpression> capture);
    DoesNotMatter MatchNew(IDynamicSequence constructorParameters, IBindingSequence bindings);
    DoesNotMatter MatchNew(IDynamicSequence constructorParameters, IBindingSequence bindings, ExpressionCapture<NewExpression> capture);
    
    T MatchMethodCall<T>(IDynamicSequence constructorParameters);
    T MatchMethodCall<T>(IDynamicSequence constructorParameters, ExpressionCapture<NewExpression> capture);
    DoesNotMatter MatchMethodCall(IDynamicSequence constructorParameters);
    DoesNotMatter MatchMethodCall(IDynamicSequence constructorParameters, ExpressionCapture<NewExpression> capture);
    
    IDynamicSequence Exactly(params object?[] values);
    IDynamicSequenceBeginning StartingWith(params object?[] values);
    IDynamicSequence Many(Func<MultiExpressionIndex, object?> f);
    
    IBindingSequence Exactly(params IBinding[] values);
    IBindingSequence Many(Func<MultiExpressionIndex, IBinding> f);
    
    IBinding NewBinding();
    IBinding NewBinding(string propertyName, object? value);
}
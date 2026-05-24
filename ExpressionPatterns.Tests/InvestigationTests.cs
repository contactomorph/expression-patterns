using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ExpressionPatterns.MetaTypes;

namespace ExpressionPatterns.Tests;

public class InvestigationTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void NewApiTest1()
    {
        var byteConstant = ExParsing.CreateValueCapture<byte>();
        var subpattern = ExParsing.CreateCapture();
        var handlerParam = ExParsing.CreateCapture<ParameterExpression>();
        
        // Matching:
        // 20 + (⟨lit⟩ + 17 ⟨|⟩ 1) + Math.Min(200, ⟨lit⟩) - ⟨parameter⟩.GenerateString("Hello").Length - ⟨expr⟩
        var parser = ExParsing.Declare(h =>
                20 + h.Either(h.MatchLiteral(byteConstant) + 17, 1) +
                Math.Min(200, h.MatchLiteral<int>())
                - h.MatchParameter<IHandler>(handlerParam).GenerateString("Hello").Length
                + h.MatchAnyExp<int>(subpattern)
            )
            .Map(h => 3)
            .Compile();
        
        // same but decomposed
        
        var sumSubExp = ExParsing.Declare(h =>
                20 + h.Either(h.MatchLiteral(byteConstant) + 17, 1))
            .Map(h => 4);
        
        var eitherExp = ExParsing.CreateValueCapture<int>();
        var parser2 = ExParsing.Declare(h =>
             h.Call(sumSubExp, eitherExp) + Math.Min(200, h.MatchLiteral<int>())
             - h.MatchParameter<IHandler>(handlerParam).GenerateString("Hello").Length
             + h.MatchAnyExp<int>(subpattern))
            .Map(h => h.GetValue(eitherExp) + 3)
            .Compile();
    }
    
    [Test]
    public void NewApiTest2()
    {
        // SqlWhere : ISubEx<bool, SqlFragment>  (recursive)
        IExpressionRule<bool, Sql> sqlWhere = null!; // forward-declared for recursion
        var sqlCapture1 = ExParsing.CreateValueCapture<Sql>();
        var sqlCapture2 = ExParsing.CreateValueCapture<Sql>();
        
        var parameterCapture = ExParsing.CreateCapture<ParameterExpression>();
        var binaryCapture = ExParsing.CreateCapture<BinaryExpression>();
        var memberCapture = ExParsing.CreateCapture<MemberExpression>();
        var literalCapture = ExParsing.CreateDynamicValueCapture<Marker<Two>>();
        var literal2Capture = ExParsing.CreateDynamicValueCapture<Marker>();
        
        // Case 1: prop > literal  (and <, >=, <=, ==, !=)
        var compExpr = ExParsing.Declare(h =>
                h.MatchBinaryOperator<bool>(h.AnyOf(
                        ExpressionType.LessThan,
                        ExpressionType.LessThanOrEqual,
                        ExpressionType.GreaterThan,
                        ExpressionType.GreaterThanOrEqual,
                        ExpressionType.Equal,
                        ExpressionType.NotEqual
                    ),
                    h.MatchPropertyAccess<Marker>(
                        h.MatchParameter(parameterCapture),
                        memberCapture),
                    h.MatchLiteral(literalCapture),
                    binaryCapture)
                )
            .Map(h =>
                Sql.Comp(h.Get(parameterCapture),
                    h.Get(memberCapture).Member,
                    h.Get(binaryCapture).NodeType,
                    h.GetValue(literalCapture)));
        
        // Case 5: prop.Contains("x")
        var containsExpr = ExParsing.Declare(h =>
                h.MatchPropertyAccess<IEnumerable<Marker>>(
                        h.MatchParameter(parameterCapture),
                        memberCapture)
                    .Contains(h.MatchLiteral(literal2Capture)))
            .Map(h => Sql.Contains(
                h.Get(parameterCapture),
                h.Get(memberCapture).Member,
                h.GetDynamic(literal2Capture)));

        // Case 2 & 3: left && right, left || right
        var andOrExpr = ExParsing.Declare(h =>
                h.MatchBinaryOperator<bool>(
                    h.AnyOf(ExpressionType.AndAlso, ExpressionType.OrElse),
                    h.Call(sqlWhere, sqlCapture1),
                    h.Call(sqlWhere, sqlCapture2),
                    binaryCapture)
            )
            .Map(h => Sql.BinaryBooleanOp(
                h.GetValue(sqlCapture1),
                h.Get(binaryCapture).NodeType,
                h.GetValue(sqlCapture2)));
        
        // Case 4: !inner
        var notExpr = ExParsing.Declare(h =>
                !h.Call(sqlWhere, sqlCapture1))
            .Map(h => Sql.Not(h.GetValue(sqlCapture1)));
        
        // The recursive union — THIS is what "combinator" means
        sqlWhere = ExParsing.Either(compExpr, andOrExpr, notExpr, containsExpr);
    }

    [Test]
    public void NewApiTest3_LargeWhereShape()
    {
        // Representative large shape:
        // (A > 10 && A.Contains("x")) || (!(B == 0) && (C != 2 || D <= 7))
        IExpressionRule<bool, Sql> sqlWhere = null!;

        var parameterCapture = ExParsing.CreateCapture<ParameterExpression>();
        var memberCapture = ExParsing.CreateCapture<MemberExpression>();
        var binaryCapture = ExParsing.CreateCapture<BinaryExpression>();

        var typedLiteralCapture = ExParsing.CreateValueCapture<object>();
        var dynamicLiteralCapture = ExParsing.CreateDynamicValueCapture<Marker>();

        var leftSqlCapture = ExParsing.CreateValueCapture<Sql>();
        var rightSqlCapture = ExParsing.CreateValueCapture<Sql>();

        var compExpr = ExParsing.Declare(h =>
                h.MatchBinaryOperator<bool>(h.AnyOf(
                        ExpressionType.LessThan,
                        ExpressionType.LessThanOrEqual,
                        ExpressionType.GreaterThan,
                        ExpressionType.GreaterThanOrEqual,
                        ExpressionType.Equal,
                        ExpressionType.NotEqual
                    ),
                    h.MatchPropertyAccess<object>(
                        h.MatchParameter<object>(parameterCapture),
                        memberCapture),
                    h.MatchLiteral(typedLiteralCapture),
                    binaryCapture)
                )
            .Map(h => Sql.Comp(
                h.Get(parameterCapture),
                h.Get(memberCapture).Member,
                h.Get(binaryCapture).NodeType,
                h.GetValue(typedLiteralCapture)));

        var containsExpr = ExParsing.Declare(h =>
                h.MatchPropertyAccess<IEnumerable<Marker?>>(
                        h.MatchParameter<object>(parameterCapture),
                        memberCapture)
                    .Contains(h.MatchLiteral(dynamicLiteralCapture)))
            .Map(h => Sql.Contains(
                h.Get(parameterCapture),
                h.Get(memberCapture).Member,
                h.GetDynamic(dynamicLiteralCapture)));

        var andOrExpr = ExParsing.Declare(h =>
                h.MatchBinaryOperator<bool>(
                    h.AnyOf(ExpressionType.AndAlso, ExpressionType.OrElse),
                    h.Call(sqlWhere, leftSqlCapture),
                    h.Call(sqlWhere, rightSqlCapture),
                    binaryCapture)
            )
            .Map(h => Sql.BinaryBooleanOp(
                h.GetValue(leftSqlCapture),
                h.Get(binaryCapture).NodeType,
                h.GetValue(rightSqlCapture)));

        var notExpr = ExParsing.Declare(h =>
                !h.Call(sqlWhere, leftSqlCapture))
            .Map(h => Sql.Not(h.GetValue(leftSqlCapture)));

        sqlWhere = ExParsing.Either(compExpr, containsExpr, andOrExpr, notExpr);
        var parser = sqlWhere.Compile();
    }

    [Test]
    public void NewApiTest4_Constructor()
    {
        var newExpressionCapture = ExParsing.CreateCapture<NewExpression>();
        var ctorParametersCapture = ExParsing.CreateMultiCapture();

        var parser = ExParsing.Declare(h =>
                h.MatchNew(
                    h.Many(i => h.MatchAnyExp(ctorParametersCapture[i])),
                    h.Many(i => h.NewBinding()),
                    newExpressionCapture))
            .Map(h =>
                NewWitness.From(
                    h.Get(newExpressionCapture),
                    h.GetAll(ctorParametersCapture).ToArray()))
            .Compile();
    }
}

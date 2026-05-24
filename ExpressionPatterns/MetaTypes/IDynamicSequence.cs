namespace ExpressionPatterns.MetaTypes;

public interface IDynamicSequence { }

public interface IDynamicSequenceBeginning
{
    IDynamicSequence ThenExactly(params object?[] values);
}

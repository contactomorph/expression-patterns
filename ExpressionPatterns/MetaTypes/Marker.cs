using System;

namespace ExpressionPatterns.MetaTypes;

public abstract class Marker
{
    protected Marker(Unconstructable unconstructable) {}
}

public abstract class Marker<Tn> : Marker where Tn : MetaNumber
{
    protected Marker(Unconstructable unconstructable) : base(unconstructable) { }
}

public abstract class Marker<Tn, T> : Marker where Tn : MetaNumber
{
    protected Marker(Unconstructable unconstructable) : base(unconstructable) { }
    
    public T AsSubType => throw new InvalidOperationException();
}

public abstract class Marker<Tn, T1, T2> : Marker where Tn : MetaNumber
{
    protected Marker(Unconstructable unconstructable) : base(unconstructable) { }
    
    public T1 AsSubType1 => throw new InvalidOperationException();
    
    public T2 AsSubType2 => throw new InvalidOperationException();
}

public sealed class Unconstructable
{
    private Unconstructable() {}
}
using System;

namespace ExpressionPatterns;

public readonly struct ParsingResult<T>
{
    public static readonly ParsingResult<T> UnspecifiedFailure = default;
    
    private const string DefaultErrorMessage = "Parsing failed.";
    private readonly T? _value;
    private readonly string? _errorMessage;
    public bool Successful { get; }

    private ParsingResult(bool successful, T? value, string? errorMessage)
    {
        Successful = successful;
        _value = value;
        _errorMessage = errorMessage;
    }

    public static ParsingResult<T> Success(T value) => new(true, value, null);

    public static ParsingResult<T> Failure(string message)
    {
        if (message == null) throw new ArgumentNullException(nameof(message));
        return new ParsingResult<T>(false, default, message);
    }

    public T Value
    {
        get
        {
            if (!Successful)
                throw new InvalidOperationException();
            return _value!;
        }
    }
    
    public string ErrorMessage
    { 
        get
        {
            if (Successful)
                throw new InvalidOperationException();
            return _errorMessage ?? DefaultErrorMessage;
        }
    }
    
    public TOutput Match<TOutput>(Func<T, TOutput> onSuccess, Func<string, TOutput> onFailure)
    {
        if (onSuccess is null) throw new ArgumentNullException(nameof(onSuccess));
        if (onFailure is null) throw new ArgumentNullException(nameof(onFailure));
        return Successful ? onSuccess(_value!) : onFailure(_errorMessage ?? DefaultErrorMessage);
    }
    
    public void Switch(Action<T>? onSuccess = null, Action<string>? onFailure = null)
    {
        if (Successful)
            onSuccess?.Invoke(_value!);
        else
            onFailure?.Invoke(_errorMessage ?? DefaultErrorMessage);
    }
    
    public ParsingResult<TOutput> Map<TOutput>(Func<T, TOutput> mapper)
    {
        if (mapper is null) throw new ArgumentNullException(nameof(mapper));
        return Successful ? new(true, mapper(_value!), null) : new(false, default, _errorMessage);
    }
    
    public ParsingResult<TOutput> Map<TOutput>(Func<T, ParsingResult<TOutput>> mapper)
    {
        if (mapper is null) throw new ArgumentNullException(nameof(mapper));
        return Successful ? mapper(_value!) : new(false, default, _errorMessage);
    }
    
    public static ParsingResult<T> UpcastFrom<TSpecific>(ParsingResult<TSpecific> result) where TSpecific : T
    {
        return result.Successful ? new(true, result._value, null) : new(false, default, result._errorMessage);
    }

    public override string ToString() => Successful ? $"\u2713 {_value}" : $"\u2717 {_errorMessage}";
}

public static class ParsingResult
{
    public static ParsingResult<T> Success<T>(T value) => ParsingResult<T>.Success(value);
}
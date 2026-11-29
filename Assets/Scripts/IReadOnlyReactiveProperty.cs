using System;

public interface IReadOnlyReactiveProperty<T>
{
    public T Value{get;}
    public event Action<T> Changed;
}



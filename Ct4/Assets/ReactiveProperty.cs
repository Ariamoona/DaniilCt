using System;

public class ReactiveProperty<T>
{
    private int maxHP;

    public ReactiveProperty(int maxHP)
    {
        this.maxHP = maxHP;
    }

    public object Value { get; internal set; }

    internal object Select(Func<object, bool> value)
    {
        throw new NotImplementedException();
    }
}
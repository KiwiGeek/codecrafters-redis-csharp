using System.Numerics;

namespace CodeCrafters.Redis.Interfaces;

public interface INumberable
{
    T JustGiveMeAFuckingNumber<T>() where T : INumber<T>;
}

public interface ILongable
{
    long JustGiveMeAFuckingLong();
}
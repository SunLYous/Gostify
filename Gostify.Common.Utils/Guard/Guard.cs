using System.Diagnostics.CodeAnalysis;

namespace Gostify.Common.Utils.Guard;

public static class Guard
{
    public static T NotNull<T>([NotNull] T? param, string paramName)
    {
        if (param == null)
        {
            throw new ArgumentNullException(paramName);
        }

        return param;
    }

    public static T NotNull<T>([NotNull] T? param, string paramName)
        where T : struct
    {
        if (!param.HasValue)
        {
            throw new ArgumentNullException(paramName);
        }

        return param.Value;
    }

    public static string NotNullOrWhiteSpace([NotNull] string? param, string paramName)
    {
        NotNull(param, nameof(param));

        if (string.IsNullOrWhiteSpace(param))
        {
            throw new ArgumentException("Value should not be empty or whitespace", paramName);
        }

        return param;
    }

    public static short Positive(short param, string paramName)
    {
        if (param < 1)
        {
            throw new ArgumentException("Value should be positive", paramName);
        }

        return param;
    }

    public static ushort Positive(ushort param, string paramName)
    {
        if (param < 1)
        {
            throw new ArgumentException("Value should be positive", paramName);
        }

        return param;
    }

    public static int Positive(int param, string paramName)
    {
        if (param < 1)
        {
            throw new ArgumentException("Value should be positive", paramName);
        }

        return param;
    }

    public static uint Positive(uint param, string paramName)
    {
        if (param < 1)
        {
            throw new ArgumentException("Value should be positive", paramName);
        }

        return param;
    }

    public static long Positive(long param, string paramName)
    {
        if (param < 1)
        {
            throw new ArgumentException("Value should be positive", paramName);
        }

        return param;
    }

    public static ulong Positive(ulong param, string paramName)
    {
        if (param < 1)
        {
            throw new ArgumentException("Value should be positive", paramName);
        }

        return param;
    }

    public static double Positive(double param, string paramName)
    {
        if (param < 1)
        {
            throw new ArgumentException("Value should be positive", paramName);
        }

        return param;
    }

    public static float Positive(float param, string paramName)
    {
        if (param < 1)
        {
            throw new ArgumentException("Value should be positive", paramName);
        }

        return param;
    }

    public static decimal Positive(decimal param, string paramName)
    {
        if (param < 1)
        {
            throw new ArgumentException("Value should be positive", paramName);
        }

        return param;
    }

    public static ICollection<T> NotNullOrEmpty<T>([NotNull] ICollection<T>? collection, string collectionName)
    {
        NotNull(collection, collectionName);

        if (collection.Count == 0)
        {
            throw new ArgumentException("Collection should have values", collectionName);
        }

        return collection;
    }

    public static IReadOnlyCollection<T> NotNullOrEmpty<T>([NotNull] IReadOnlyCollection<T>? collection, string collectionName)
    {
        NotNull(collection, collectionName);

        if (collection.Count == 0)
        {
            throw new ArgumentException("Collection should have values", collectionName);
        }

        return collection;
    }

    public static IEnumerable<T> NotNullOrEmpty<T>([NotNull] IEnumerable<T>? collection, string collectionName)
    {
        NotNull(collection, nameof(collection));

        if (!collection.Any())
        {
            throw new ArgumentException("Collection should have values", collectionName);
        }

        return collection;
    }

    public static IList<T> NotNullOrEmpty<T>([NotNull] IList<T>? collection, string collectionName)
    {
        NotNull(collection, nameof(collection));
        if (!collection.Any())
        {
            throw new ArgumentException("Collection should have values", collectionName);
        }

        return collection;
    }
}
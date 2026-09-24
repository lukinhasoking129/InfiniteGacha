using System;
using System.Collections.Generic;

/// <summary>
/// Gerador pseudoaleatorio pequeno cujo estado pode ser salvo junto da campanha.
/// Isso impede que reiniciar o jogo repita ou altere silenciosamente a sequencia
/// de herois que ainda sera gerada.
/// </summary>
[Serializable]
public sealed class DeterministicRandom
{
    private uint state;

    public int State => unchecked((int)state);

    public DeterministicRandom(int seed)
    {
        state = unchecked((uint)seed);
        if (state == 0)
            state = 0x6D2B79F5u;
    }

    public uint NextUInt()
    {
        // xorshift32: simples, rapido e deterministico em todas as plataformas.
        uint x = state;
        x ^= x << 13;
        x ^= x >> 17;
        x ^= x << 5;
        state = x == 0 ? 0x6D2B79F5u : x;
        return state;
    }

    public float Value01()
    {
        return (NextUInt() & 0x00FFFFFFu) / 16777216f;
    }

    public int Range(int minInclusive, int maxExclusive)
    {
        if (maxExclusive <= minInclusive)
            return minInclusive;

        uint span = (uint)(maxExclusive - minInclusive);
        return minInclusive + (int)(NextUInt() % span);
    }

    public bool Chance(float probability)
    {
        if (probability <= 0f) return false;
        if (probability >= 1f) return true;
        return Value01() < probability;
    }

    public T Pick<T>(IList<T> values)
    {
        if (values == null || values.Count == 0)
            return default(T);

        return values[Range(0, values.Count)];
    }
}

using System.Buffers.Binary;
using System.Text;

namespace CloudriseReborn;

/// <summary>
/// The programs of the skills, buffs and passives. The client carries them inside its own exe, compiled and packed, and runs its half of them itself.
/// They are read from the player's own copy when the game data is read, like the tables. None of them is part of this project.
/// </summary>
static class ClientScripts
{
    /// <summary>
    /// All programs with a wanted name. The exe has a list of them in its data: name, u32 size, u32 whether another piece follows, place of the data; 24 bytes each.
    /// Further pieces are entries of their own, behind it and without a name. The data: at 16 u64 its size, at 24 u32 the room it needs unpacked and at 32 u32 the packed size, from 36 on LZ4.
    /// </summary>
    public static SortedDictionary<string, byte[]> Read(byte[] exe, Func<string, bool> wanted)
    {
        const ulong Base = 0x140000000;
        const int Piece = 16380;
        var found = new SortedDictionary<string, byte[]>(StringComparer.Ordinal);
        int U16(int at) => BinaryPrimitives.ReadUInt16LittleEndian(exe.AsSpan(at));
        uint U32(int at) => BinaryPrimitives.ReadUInt32LittleEndian(exe.AsSpan(at));
        ulong U64(int at) => BinaryPrimitives.ReadUInt64LittleEndian(exe.AsSpan(at));
        if (exe.Length < 1024 || exe[0] != 'M' || exe[1] != 'Z') throw new InvalidDataException("this is no program for Windows");
        int pe = (int)U32(60), count = U16(pe + 6), first = pe + 24 + U16(pe + 20);
        var sections = new (uint At, uint Size, uint File)[count];
        for (int i = 0; i < count; i++) sections[i] = (U32(first + 40 * i + 12), U32(first + 40 * i + 16), U32(first + 40 * i + 20));

        int Place(ulong address)
        {
            if (address < Base) return -1;
            ulong at = address - Base;
            foreach (var s in sections) if (at >= s.At && at < (ulong)s.At + s.Size && at - s.At + s.File < (ulong)exe.Length - 64) return (int)(at - s.At + s.File);
            return -1;
        }
        string? Name(int at)
        {
            int end = at;
            while (end < exe.Length && exe[end] is >= 32 and < 127 && end - at < 300) end++;
            return end > at + 4 && exe[end] == 0 ? Encoding.ASCII.GetString(exe, at, end - at) : null;
        }

        foreach (var s in sections)
        {
            int last = (int)Math.Min(s.File + (long)s.Size, exe.Length) - 24;
            for (int q = (int)s.File; q <= last; q += 8)
            {
                uint size = U32(q + 8), more = U32(q + 12);
                if (size is < 48 or > 0x4000000 || more > 1) continue;
                int name = Place(U64(q)), data = name < 0 ? -1 : Place(U64(q + 16));
                if (data < 0 || U64(data + 16) != size || Name(name) is not { } called || !wanted(called) || found.ContainsKey(called)) continue;
                var packed = new byte[size];
                int left = packed.Length, to = 0;
                for (int k = q; left > 0 && k <= last; k += 24)
                {
                    int from = Place(U64(k + 16)), part = U32(k + 12) == 0 ? left : Math.Min(left, Piece);
                    if (from < 0 || from + part > exe.Length) break;
                    exe.AsSpan(from, part).CopyTo(packed.AsSpan(to));
                    (left, to) = (left - part, to + part);
                }
                if (left > 0) continue;
                int whole = BinaryPrimitives.ReadInt32LittleEndian(packed.AsSpan(24)), length = BinaryPrimitives.ReadInt32LittleEndian(packed.AsSpan(32));
                if (whole is <= 0 or > 0x4000000 || length <= 0 || length > packed.Length - 36) continue;
                if (Unpack(packed.AsSpan(36, length), whole) is { } program) found[called] = program;
            }
        }
        return found;
    }

    /// <summary>LZ4 without a frame. Null if it is broken. The size is the room for it, a very small one is shorter.</summary>
    public static byte[]? Unpack(ReadOnlySpan<byte> s, int size)
    {
        var r = new byte[size];
        int i = 0, p = 0;
        while (i < s.Length && p < size)
        {
            int token = s[i++], n = token >> 4;
            if (n == 15 && !More(s, ref i, ref n) || n > s.Length - i || n > size - p) return null;
            s.Slice(i, n).CopyTo(r.AsSpan(p));
            i += n;
            p += n;
            if (p >= size || i >= s.Length) break;
            if (i + 2 > s.Length) return null;
            int back = s[i] | s[i + 1] << 8;
            i += 2;
            n = token & 15;
            if (n == 15 && !More(s, ref i, ref n) || back == 0 || back > p) return null;
            for (n = Math.Min(n + 4, size - p); n > 0; n--, p++) r[p] = r[p - back];
        }
        return p == size ? r : size <= 128 && i >= s.Length ? r[..p] : null;
    }

    static bool More(ReadOnlySpan<byte> s, ref int i, ref int n)
    {
        while (i < s.Length)
        {
            byte b = s[i++];
            if ((n += b) < 0) return false;
            if (b != 255) return true;
        }
        return false;
    }
}

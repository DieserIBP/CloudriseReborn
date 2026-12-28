using System.Buffers.Binary;

namespace CloudriseReborn;

/// <summary>
/// Spots of a map one can stand on: the nodes of the client's waypoint net, asset/hmaps/&lt;map&gt;/waypoints.graph.
/// Checked against the known places of NPCs: the heights fit within about ten units.
/// </summary>
sealed class Ground
{
    readonly (float X, float Y, float Z)[] _nodes;
    public (float X, float Y, float Z)[] Spots => _nodes;
    readonly int[][] _links; // per node the ones next to it

    /// <summary>
    /// graph: u32, u32 nodes, u32 edges, 8 bytes, u16; per node u32; u16; per edge u32; u16; then per node: u16 cell x, y, u16 height,
    /// 6 bytes, u16 count, that many u32, the numbers of its edges. Every edge is named by two nodes. The height is signed. info: 9 bytes, then the origin as float x, y. A cell is 25 units, a height step 10.
    /// </summary>
    public Ground(byte[] info, byte[] graph)
    {
        float x0 = BinaryPrimitives.ReadSingleLittleEndian(info.AsSpan(9)), y0 = BinaryPrimitives.ReadSingleLittleEndian(info.AsSpan(13));
        int U16(int at) => BinaryPrimitives.ReadUInt16LittleEndian(graph.AsSpan(at));
        int nodes = BinaryPrimitives.ReadInt32LittleEndian(graph.AsSpan(4)), edges = BinaryPrimitives.ReadInt32LittleEndian(graph.AsSpan(8));
        int p = 26 + 4 * nodes + 4 * edges;
        _nodes = new (float, float, float)[nodes];
        var ends = new (int First, int Second)[edges];
        Array.Fill(ends, (-1, -1));
        for (int i = 0; i < nodes; i++)
        {
            _nodes[i] = (x0 + U16(p) * 25, y0 + U16(p + 2) * 25, (short)U16(p + 4) * 10);
            int count = U16(p + 12);
            for (int k = 0; k < count; k++)
                if (BinaryPrimitives.ReadUInt32LittleEndian(graph.AsSpan(p + 14 + 4 * k)) is var edge && edge < edges)
                    ends[edge] = ends[edge].First < 0 ? (i, -1) : (ends[edge].First, i);
            p += 14 + 4 * count;
        }
        var links = new List<int>[nodes];
        for (int i = 0; i < nodes; i++) links[i] = [];
        foreach (var (first, second) in ends)
            if (second >= 0) { links[first].Add(second); links[second].Add(first); }
        _links = [.. links.Select(l => l.ToArray())];
    }

    /// <summary>Every spot one can walk to from a place and how far that is, the closest first. Empty if the place is not on the net.</summary>
    public List<(float[] At, double Far)> Around(float[] from, double farthest)
    {
        var all = new List<(float[], double)>();
        double Off((float X, float Y, float Z) n) => Math.Abs(n.X - from[0]) + Math.Abs(n.Y - from[1]) + Math.Abs(n.Z - from[2]);
        if (_nodes.Length == 0) return all;
        int start = Enumerable.Range(0, _nodes.Length).MinBy(i => Off(_nodes[i]));
        if (Off(_nodes[start]) > 1000) return all;
        var next = new PriorityQueue<int, double>();
        var done = new HashSet<int>();
        next.Enqueue(start, 0);
        while (next.TryDequeue(out int at, out double far))
        {
            if (!done.Add(at)) continue;
            var a = _nodes[at];
            all.Add(([a.X, a.Y, a.Z], far));
            foreach (int to in _links[at])
            {
                var b = _nodes[to];
                double way = far + Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y) + (a.Z - b.Z) * (a.Z - b.Z));
                if (way <= farthest && !done.Contains(to)) next.Enqueue(to, way);
            }
        }
        return all;
    }

    /// <summary>A point whose height is not known, with the height of the closest spot. The direction is 0. Null if there is none nearby.</summary>
    public float[]? At(float x, float y)
    {
        var n = _nodes.MinBy(n => (n.X - x) * (n.X - x) + (n.Y - y) * (n.Y - y));
        return Math.Abs(n.X - x) < 500 && Math.Abs(n.Y - y) < 500 ? [x, y, n.Z, 0] : null;
    }

    /// <summary>The spot closest to the wanted distance and direction from a place, on about the same height. Null if there is none nearby.</summary>
    public float[]? Near(float[] at, double distance, double angle)
    {
        double x = at[0] + distance * Math.Cos(angle), y = at[1] + distance * Math.Sin(angle), best = double.MaxValue;
        (float X, float Y, float Z)? found = null;
        foreach (var n in _nodes)
        {
            double fromAt = Math.Sqrt((n.X - at[0]) * (n.X - at[0]) + (n.Y - at[1]) * (n.Y - at[1])), up = Math.Abs(n.Z - at[2]);
            if (fromAt < 200 || fromAt > distance * 3 || up > 100 + fromAt * 0.6) continue;
            double way = Math.Sqrt((n.X - x) * (n.X - x) + (n.Y - y) * (n.Y - y)) + up;
            if (way < best) (best, found) = (way, n);
        }
        return found is { } f ? [f.X, f.Y, f.Z] : null;
    }
}

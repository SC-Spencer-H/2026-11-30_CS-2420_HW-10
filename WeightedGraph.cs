public class WeightedGraph
{
    public Dictionary<int, List<Edge>> Graph { get; set; } = new();

    public void AddVertex(int v)
    {
        if (!Graph.ContainsKey(v))
            Graph[v] = new List<Edge>();
    }

    public void AddEdge(int u, int v, int weight)
    {
        AddVertex(u);
        AddVertex(v);

        if (!Graph[u].Any(e => e.To == v))
            Graph[u].Add(new Edge(v, weight));
        if (!Graph[v].Any(e => e.To == u))
            Graph[v].Add(new Edge(u, weight));
    }

    public void Print()
    {
        foreach (KeyValuePair<int, List<Edge>> kvPair in Graph)
        {
            List<string> neighborsWithWeights = kvPair.Value.Select(e => $"{e.To}({e.Weight})").ToList();
            string joinedNeighborsWithWeights = $"{string.Join(", ", neighborsWithWeights)}";
            Console.WriteLine($"{kvPair.Key} -> {joinedNeighborsWithWeights}");
        }
    }

    public List<MstEdge> Prim(int start)
    {
        HashSet<int> visited = new();
        PriorityQueue<MstEdge, int> queue = new();
        List<MstEdge> mst = new();

        visited.Add(start);
        foreach (Edge edge in Graph[start])
        {
            queue.Enqueue(new MstEdge(start, edge.To, edge.Weight), edge.Weight);
        }

        while (queue.Count > 0)
        {
            MstEdge mstEdge = queue.Dequeue();

            if (visited.Contains(mstEdge.To))
                continue;

            mst.Add(mstEdge);
            visited.Add(mstEdge.To);

            foreach (Edge edge in Graph[mstEdge.To])
            {
                if (!visited.Contains(edge.To))
                    queue.Enqueue(new MstEdge(mstEdge.To, edge.To, edge.Weight), edge.Weight);
            }
        }

        if (mst.Count != Graph.Count - 1)
            throw new InvalidDataException("The graph is not connected, so there is no spanning tree");
            
        return mst;
    }
}
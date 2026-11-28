// PART A
//
// A1)
// A spanning tree is a tree that visits all the nodes in a given graph. Being a tree, there
// are no cycles. A minimum spanning tree achieves this with the lowest overall weight across edges.
//
// A2) 
// The MST of this graph will have 5 edges, since there are 6 vertices. The number of edges is always
// 1 less than the number of vertices since each edge connects two vertices. 
//
// A3) 
// Step | Towns connected | Cheapest edge leaving | Cost | Running total
// 1    | {0}             | 0-1                   | 7    | 7
// 2    | {0,1}           | 0-2                   | 9    | 16
// 3    | {0,1,2}         | 2-3                   | 5    | 21
// 4    | {0,1,2,3}       | 3-4                   | 10   | 31
// 5    | {0,1,2,3,4}     | 1-5                   | 20   | 51
//
// - Edges: [0-1,0-2,2-3,3-4,1-5]
// - Total: 51
// 
// A4)
// Step | Towns connected | Cheapest edge leaving | Cost | Running total
// 1    | {5}             | 1-5                   | 20   | 20
// 2    | {5,1}           | 0-1                   | 7    | 27
// 3    | {5,1,0}         | 0-2                   | 9    | 36
// 4    | {5,1,0,2}       | 2-3                   | 5    | 41
// 5    | {5,1,0,2,3}     | 3-4                   | 10   | 51 
//
// - Edges: [1-5,0-1,0-2,2-3,3-4]
// - Total: 51
// - Different order of edges, same total
// - Prim's algorithm always finds the cheapest path, no matter where you start or what order
//
// A5) 
// - The priority queue makes it easy to see what the next cheapest edge is.
// - Without it, you would have to linearly search through all available edges every time to find the cheapest.
//
// A6)
// - This MST spans 0 to 4 in this order: 0 -> 2 -> 3 -> 4
// - It costs 24, twice as much as the direct edge 0-4
// - MST does not use the direct edge because this route minimizes the overall cost across all edges

internal class Program
{
    static void Main()
    {
        
    }
}
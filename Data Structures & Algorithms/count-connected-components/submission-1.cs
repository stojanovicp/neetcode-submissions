public class Solution {
    public class UnionFind
    {
        private Dictionary<int,int> parent;
        private Dictionary<int,int> rank;

        public UnionFind(int n)
        {
            parent = new();
            rank = new();

            for(int i = 0; i < n; i++)
            {
                parent[i] = i;
                rank[i] = 0;
            }
        }

        public int FindParent(int current)
        {
            if(current != parent[current])
                parent[current] = FindParent(parent[current]);
            
            return parent[current];
        }

        public void Union(int node1, int node2)
        {
            int parent1 = FindParent(node1);
            int parent2 = FindParent(node2);

            if(parent1 == parent2)
                return;

            if(rank[parent1] > rank[parent2])
            {
                parent[parent2] = parent1;
            }
            else if(rank[parent2] > rank[parent1])
            {
                parent[parent1] = parent2;
            }
            else
            {
                parent[parent2] = parent1;
                rank[parent1] ++;
            }
        }
    }
    public int CountComponents(int n, int[][] edges) {
        UnionFind uf = new UnionFind(n);

        foreach(int[] edge in edges)
        {
            uf.Union(edge[0],edge[1]);
        }

        HashSet<int> seenRoots = new();
        int componentCount = 0;

        for(int i = 0; i < n; i++)
        {
            int parent = uf.FindParent(i);

            if(seenRoots.Add(parent))
            {
                componentCount++;
            }
        }

        return componentCount;
    }
}

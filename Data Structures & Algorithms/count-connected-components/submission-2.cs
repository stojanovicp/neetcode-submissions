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

        public bool TryUnion(int node1, int node2)
        {
            int parent1 = FindParent(node1);
            int parent2 = FindParent(node2);

            if(parent1 == parent2)
                return false;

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
            return true;
        }
    }
    public int CountComponents(int n, int[][] edges) {
        UnionFind uf = new UnionFind(n);
        int componentCount = n;

        foreach(int[] edge in edges)
        {
            if(uf.TryUnion(edge[0],edge[1]))
                componentCount--;
        }

        return componentCount;
    }
}

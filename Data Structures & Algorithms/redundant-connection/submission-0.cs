public class Solution {
    public class UnionFind
    {
        private Dictionary<int,int> parent;
        private Dictionary<int,int> rank;

        public UnionFind(int n)
        {
            this.parent = new();
            this.rank = new();

            for(int i = 1; i <= n; i++)
            {
                parent[i] = i;
                rank[i] = 0;
            }
        }

        private int FindParent(int current)
        {
            if(current != parent[current])
            {
                parent[current] = FindParent(parent[current]); 
            }
            return parent[current];
        }

        public bool Union(int node1, int node2)
        {
            int parent1 = FindParent(node1);
            int parent2 = FindParent(node2);

            if(parent1 == parent2)
                return false;
            
            if(rank[parent1] > rank[parent2])
            {
                parent[parent2] = parent1;
            }
            else if(rank[parent1] < rank[parent2])
            {
                parent[parent1] = parent2;
            }
            else
            {
                rank[parent1]++;
                parent[parent2] = parent1;
            }
            return true;
        }
    }

    public int[] FindRedundantConnection(int[][] edges) {
        int n = edges.Length;

        UnionFind unionFind = new UnionFind(n);

        for(int i = 0; i < n; i++)
        {
            if(!unionFind.Union(edges[i][0], edges[i][1]))
                return edges[i];
        }
        return new int[] {-1, -1};
    }
}

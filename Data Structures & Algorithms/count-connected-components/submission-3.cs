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
            int root1 = FindParent(node1);
            int root2 = FindParent(node2);

            if(root1 == root2)
                return false;

            if(rank[root1] > rank[root2])
            {
                parent[root2] = root1;
            }
            else if(rank[root2] > rank[root1])
            {
                parent[root1] = root2;
            }
            else
            {
                parent[root2] = root1;
                rank[root1] ++;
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

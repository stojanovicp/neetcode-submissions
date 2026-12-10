class SegmentTree {
    int sum;
    SegmentTree right;
    SegmentTree left;
    int L;
    int R;

    private SegmentTree(int total, int L , int R) {
        this.sum = total;
        this.left = null;
        this.right = null;
        this.L = L;
        this.R = R;
    }

    public static SegmentTree build(int[] nums, int L, int R) {
        if(L == R)
        {
            return new SegmentTree(nums[L], L, R);
        }

        int M = (L + R) / 2;

        SegmentTree root = new SegmentTree(0, L, R);

        root.left = build(nums, L, M);
        root.right = build(nums, M+1, R);

        root.sum = root.left.sum + root.right.sum;

        return root;
    }


    public SegmentTree(int[] nums) {
        SegmentTree root = build(nums, 0, nums.Length - 1);
        this.sum = root.sum;
        this.left = root.left;
        this.right = root.right;
        this.L = root.L;
        this.R = root.R;
    }

    public void update(int index, int val) {
        if(this.L == this.R)
        {
            this.sum = val;
            return;
        }
        
        int M = (this.L + this.R) / 2;

        if(index > M)
            this.right.update(index,val);
        else
            this.left.update(index,val);

        this.sum = this.left.sum + this.right.sum;
    }

    public int query(int L, int R) {
        if(L == this.L && R == this.R)
            return this.sum;

        int M = (this.L + this.R) / 2;

        if(L > M)
            return this.right.query(L,R);
        
        if(R <= M)
            return this.left.query(L,R);
        
        return this.left.query(L, M) + this.right.query(M + 1, R);
    }
}

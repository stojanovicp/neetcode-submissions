/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
public class BSTIterator {
    Stack<TreeNode> stack;
    TreeNode root;
    TreeNode curr;

    public BSTIterator(TreeNode root) {
        stack = new();
        this.root = root;
        this.curr = root;
    }
    
    public int Next() {
        while(curr != null)
        {
            stack.Push(curr);
            curr = curr.left;
        }

        curr = stack.Pop();
        int result = curr.val;
        curr = curr.right;

        return result;
    }
    
    public bool HasNext() {
        return curr != null || stack.Count > 0;
    }
}

/**
 * Your BSTIterator object will be instantiated and called as such:
 * BSTIterator obj = new BSTIterator(root);
 * int param_1 = obj.Next();
 * bool param_2 = obj.HasNext();
 */
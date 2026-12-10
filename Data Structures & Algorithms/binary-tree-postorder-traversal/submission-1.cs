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
public class Solution {
    public List<int> PostorderTraversal(TreeNode root) {
        Stack<TreeNode> stack = new();
        Stack<bool> visit = new();
        List<int> result = new();

        stack.Push(root);
        visit.Push(false);

        while(stack.Count > 0)
        {
            TreeNode curr = stack.Pop();
            bool visited = visit.Pop();

            if(curr == null)
                continue;

            if(visited)
                result.Add(curr.val);
            else
            {
                stack.Push(curr);
                visit.Push(true);
                stack.Push(curr.right);
                visit.Push(false);
                stack.Push(curr.left);
                visit.Push(false);
            }
        }
        return result;
    }
}
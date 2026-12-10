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
    public List<int> PreorderTraversal(TreeNode root) {
        Stack<TreeNode> stack = new();
        TreeNode curr = root;
        List<int> result = new();

        while(curr != null || stack.Count > 0)
        {
            if(curr != null)
            {
                result.Add(curr.val);
                stack.Push(curr);
                curr = curr.left;
            }
            else
            {
                curr = stack.Pop();
                curr = curr.right;
            }
        }
        return result;
    }
}
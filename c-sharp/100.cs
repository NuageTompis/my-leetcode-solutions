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
    public bool IsSameTree(TreeNode p, TreeNode q) {
        Stack<(TreeNode,TreeNode)> toCheck = new Stack<(TreeNode,TreeNode)>();
        toCheck.Push((p,q));
        while (toCheck.Count > 0) {
            var pair = toCheck.Pop();
            bool p_null = pair.Item1 == null;
            bool q_null = pair.Item2 == null;
            if (p_null ^ q_null) {
                return false;
            }
            if (!p_null) {
                if (pair.Item1.val != pair.Item2.val) { return false; }
                toCheck.Push((pair.Item1.left, pair.Item2.left));
                toCheck.Push((pair.Item1.right, pair.Item2.right));
            }
        }
        return true;
    }
}

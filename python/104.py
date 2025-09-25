# Definition for a binary tree node.
# class TreeNode:
#     def __init__(self, val=0, left=None, right=None):
#         self.val = val
#         self.left = left
#         self.right = right
class Solution:
    def maxDepth(self, root):
        if root == None:
            return 0

        to_check = [(root, 0)] # (Node, depth)
        max_depth = 0
        while len(to_check) > 0:
            (node, depth) = to_check.pop()
            depth += 1
            max_depth = max(max_depth, depth)
            if node.left != None:
                to_check.append((node.left, depth))
            if node.right != None:
                to_check.append((node.right, depth))
            
        return max_depth

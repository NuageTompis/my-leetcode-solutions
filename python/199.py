# Definition for a binary tree node.
# class TreeNode:
#     def __init__(self, val=0, left=None, right=None):
#         self.val = val
#         self.left = left
#         self.right = right
class Solution:
    def rightSideView(self, root: Optional[TreeNode]) -> List[int]:
        res = []
        if root == None:
            return res
        layer = [root]
        while len(layer) > 0:
            res.append(layer[0].val)
            new_layer = []
            for node in layer:
                if node.right != None:
                    new_layer.append(node.right)
                if node.left != None:
                    new_layer.append(node.left)
            layer = new_layer
        return res

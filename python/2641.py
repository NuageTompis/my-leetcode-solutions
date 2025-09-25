class Solution:
    def replaceValueInTree(self, root):
        if root == None:
            return root
        
        layer = [[root]]
        while len(layer) != 0:
            if len(layer) == 1:
                nodes = layer.pop()
                for node in nodes:
                    node.val = 0
                    if node.left != None and node.right != None:
                        layer.append([node.left, node.right])
                    elif node.left != None:
                        layer.append([node.left])
                    elif node.right != None:
                        layer.append([node.right])
            else:
                new_layer = []
                l = len(layer)
                values = [0] * l
                for i in range(l):
                    sum = 0
                    for node in layer[i]:
                        sum += node.val
                    values[i] = sum
                new_values = sum_but_self(values)
                for i in range(l):
                    for node in layer[i]:
                        node.val = new_values[i]
                        if node.left != None and node.right != None:
                            new_layer.append([node.left, node.right])
                        elif node.left != None:
                            new_layer.append([node.left])
                        elif node.right != None:
                            new_layer.append([node.right])
                        
                layer = new_layer
                

        return root

def sum_but_self(arr):
    l = len(arr)
    new_arr = [0] * l
    sum = 0
    for k in range(1, l):
        sum += arr[k-1]
        new_arr[k] += sum
    sum = 0
    for k in range(l-1, 0, -1):
        sum += arr[k]
        new_arr[k-1] += sum
    return new_arr

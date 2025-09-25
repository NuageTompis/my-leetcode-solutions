class Solution:
    def copyRandomList(self, head):
        map = {None: None}
        prev = None
        curr = head

        while curr:
            node = Node(curr.val)
            map[curr] = node
            curr = curr.next

        curr = head
        while curr:
            map[curr].next = map[curr.next]
            map[curr].random = map[curr.random]
            curr = curr.next
            
        return map[head]


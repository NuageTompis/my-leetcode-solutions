class Solution(object):
    def rotateRight(self, head, k):
        if head == None or head.next == None or k == 0:
            return head
        l = 1
        curr = head
        while curr.next:
            l += 1
            curr = curr.next
        curr.next = head
        
        curr = head
        for _ in range(l-(k%l)-1):
            curr = curr.next
        
        head = curr.next
        curr.next = None
        return head

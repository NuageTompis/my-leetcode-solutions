class Solution(object):
    def partition(self, head, x):
        """
        :type head: Optional[ListNode]
        :type x: int
        :rtype: Optional[ListNode]
        """
        low_head = ListNode(0)
        high_head = ListNode(0)
        low = low_head
        high = high_head
        
        curr = head
        while curr:
            tmp = curr.next
            if curr.val < x:
                low.next = curr
                low = curr
            else:
                high.next = curr
                high = curr
                
            curr = tmp
        
        high.next = None
        
        low.next = high_head.next
        return low_head.next

class Solution(object):
    def deleteDuplicates(self, head):
        if not head or not head.next:
            return head
        
        seen = set()
        duplicates = set()
        
        curr = head
        while curr:
            if curr.val in seen:
                duplicates.add(curr.val)
            else:
                seen.add(curr.val)
            curr = curr.next
        
        temp = ListNode(0)
        last = temp
        curr = head
        while curr:
            if not curr.val in duplicates:
                last.next = curr
                last = curr
            curr = curr.next
        
        last.next = None
        return temp.next

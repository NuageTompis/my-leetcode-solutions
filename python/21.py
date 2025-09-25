# Definition for singly-linked list.
# class ListNode:
#     def __init__(self, val=0, next=None):
#         self.val = val
#         self.next = next
class Solution:
    def mergeTwoLists(self, list1: Optional[ListNode], list2: Optional[ListNode]) -> Optional[ListNode]:
        if list1 == None:
            return list2
        res = list1
        p1 = list1
        p2 = list2
        last_p1 = p1
        while p1 != None and p2 != None:
            if p2.val < p1.val:
                new_node = ListNode(p1.val, p1.next)
                p1.val = p2.val
                p1.next = new_node
                p2 = p2.next
            else:
                last_p1 = p1
                p1 = p1.next
        if p1 == None:
            last_p1.next = p2

        return res
        

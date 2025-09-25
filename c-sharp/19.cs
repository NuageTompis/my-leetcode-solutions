public class Solution {
    public ListNode RemoveNthFromEnd(ListNode head, int n) {
        int l = 1;
        ListNode curr = head.next;
        while (curr != null) {
            curr = curr.next;
            l++;
        }

        int ndx = l - n;
        if (ndx == 0) return head.next;

        curr = head;
        while (--ndx > 0) {
            curr = curr.next;
        }

        curr.next = curr.next.next;
        return head;
    }
}

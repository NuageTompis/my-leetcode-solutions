public class Solution {
    public ListNode ReverseBetween(ListNode head, int left, int right) {
        Stack<int> stack = new Stack<int>();

        ListNode curr = head;
        for (int i = 1; i < left; i++) {
            curr = curr.next;
        }

        ListNode first = curr;
        for (int i = left; i <= right; i++) {
            stack.Push(curr.val);
            curr = curr.next;
        }

        curr = first;
        for (int i = left; i <= right; i++) {
            curr.val = stack.Pop();
            curr = curr.next;
        }


        return head;
    }
}

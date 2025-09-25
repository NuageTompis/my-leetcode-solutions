public class Solution {
    public ListNode ReverseKGroup(ListNode head, int k) {
        int l = 0;
        ListNode curr = head;
        while (curr != null) {
            curr = curr.next;
            l++;
        }
        int reps = l / k;

        ListNode left = head;
        for (int i = 0; i < reps; i++) {
            curr = left;
            Stack<int> stack = new Stack<int>();
            for (int j = 0; j < k; j++) {
                stack.Push(curr.val);
                curr = curr.next;
            }
            curr = left;
            for (int j = 0; j < k; j++) {
                curr.val = stack.Pop();
                curr = curr.next;
            }
            left = curr;
        }

        return head;
    }
}

/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution {
    public int PairSum(ListNode head) {
        ListNode slow = head;
        ListNode fast = head;

        while(fast != null && fast.next != null)
        {
            fast = fast.next.next;
            slow = slow.next;
        }

        ListNode previousNode = null;
        ListNode currentNode = slow;

        while(currentNode != null)
        {
            ListNode nextNode = currentNode.next;
            currentNode.next = previousNode;
            previousNode = currentNode;
            currentNode = nextNode;
        }

        int maxSum = 0;
        ListNode left = head;
        ListNode right = previousNode;

        while(right != null && left != null)
        {
            maxSum = Math.Max(left.val+right.val, maxSum);
            left = left.next;
            right = right.next;
        }

        return maxSum;
    }
}
public class Solution {
    public int FindMaximizedCapital(int k, int w, int[] profits, int[] capital) {
        PriorityQueue<int,int> maxHeap = new();
        int affordable = 0;

        Array.Sort(capital, profits);
        
        for(int i = 0; i < k; i++)
        {
            while (affordable < capital.Length && capital[affordable] <= w)
            {
                int profit = profits[affordable];
                maxHeap.Enqueue(profit, -profit);
                affordable++;
            }
            if (maxHeap.Count == 0)
                break;

            w += maxHeap.Dequeue();
        }

        return w;
    }
}
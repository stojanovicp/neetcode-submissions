public class MedianFinder {
    PriorityQueue<int,int> small;
    PriorityQueue<int,int> large;

    public MedianFinder() {
        small = new();
        large = new();
    }
    
    public void AddNum(int num) {
        if(large.Count > 0 && num < large.Peek())
        {
            small.Enqueue(num,-num);

            if(small.Count > large.Count + 1)
            {
                int number = small.Dequeue();
                large.Enqueue(number,number);
            }
        }
        else
        {
            large.Enqueue(num,num);

            if(large.Count > small.Count + 1)
            {
                int number = large.Dequeue();
                small.Enqueue(number,-number);
            }
        }
    }
    
    public double FindMedian() {
        if(small.Count == large.Count)
        {
            return ((double)small.Peek() + large.Peek()) / 2;
        }
        else if(small.Count > large.Count)
        {
            return small.Peek();
        }
        else
        {
            return large.Peek();
        }

    }
}

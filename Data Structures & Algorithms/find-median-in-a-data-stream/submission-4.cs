public class MedianFinder {
    PriorityQueue<int,int> lowerHalf;
    PriorityQueue<int,int> upperHalf;

    public MedianFinder() {
        lowerHalf = new();
        upperHalf = new();
    }
    
    public void AddNum(int num) {
        if(upperHalf.Count > 0 && num < upperHalf.Peek())
            lowerHalf.Enqueue(num,-num);
        else
            upperHalf.Enqueue(num,num);

        Balance();
    }
    private void Balance()
    {
        if(lowerHalf.Count > upperHalf.Count + 1)
        {
            int number = lowerHalf.Dequeue();
            upperHalf.Enqueue(number,number);
        }
        else if(upperHalf.Count > lowerHalf.Count + 1)
        {
            int number = upperHalf.Dequeue();
            lowerHalf.Enqueue(number,-number);
        }
    }
    public double FindMedian() {
        if(lowerHalf.Count == upperHalf.Count)
        {
            return ((double)lowerHalf.Peek() + upperHalf.Peek()) / 2;
        }
        else if(lowerHalf.Count > upperHalf.Count)
        {
            return lowerHalf.Peek();
        }
        else
        {
            return upperHalf.Peek();
        }

    }
}

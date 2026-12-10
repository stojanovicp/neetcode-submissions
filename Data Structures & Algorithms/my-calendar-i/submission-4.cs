public class Booking
{
    public int Start { get; set; }
    public int End { get; set; }
    public Booking(int start, int end)
    {
        Start = start;
        End = end;
    }
}

public class MyCalendar {
    SortedList<int,Booking> booked;

    public MyCalendar() {
        booked = new();
    }
    
    public bool Book(int startTime, int endTime) {
        Booking newBooking = new Booking(startTime, endTime);

        if (booked.Count == 0)
        {
            booked.Add(startTime, newBooking);
            return true;
        }

        int index = SearchInsertPosition(startTime);

        bool fitsAfterPrevious = index == 0 || startTime >= booked.Values[index - 1].End;
        bool fitsBeforeNext = index == booked.Count || endTime <= booked.Values[index].Start;

        if (!fitsAfterPrevious || !fitsBeforeNext)
        {
            return false;
        }

        booked.Add(startTime, new Booking(startTime, endTime));
        return true;
    }

    private int SearchInsertPosition(int target)
    {
        int left = 0;
        int right = booked.Count - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (booked.Values[mid].Start < target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return left;
    }
}

/**
 * Your MyCalendar object will be instantiated and called as such:
 * MyCalendar obj = new MyCalendar();
 * bool param_1 = obj.Book(startTime,endTime);
 */
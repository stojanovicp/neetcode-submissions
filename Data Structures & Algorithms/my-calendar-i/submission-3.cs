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
    List<Booking> booked;

    public MyCalendar() {
        booked = new();
    }
    
    public bool Book(int startTime, int endTime) {
        Booking newBooking = new(startTime, endTime);

        foreach(Booking booking in booked)
        {
            if(!CanBook(booking, newBooking))
                return false;
        }
        booked.Add(newBooking);
        return true;
    }

    private bool CanBook(Booking first, Booking second)
    {
        return first.End <= second.Start || first.Start >= second.End;
    }
}

/**
 * Your MyCalendar object will be instantiated and called as such:
 * MyCalendar obj = new MyCalendar();
 * bool param_1 = obj.Book(startTime,endTime);
 */
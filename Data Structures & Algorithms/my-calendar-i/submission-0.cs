public class MyCalendar {
    HashSet<int> booked;

    public MyCalendar() {
        booked = new();
    }
    
    public bool Book(int startTime, int endTime) {
        for(int i = startTime; i < endTime; i++)
        {
            if(booked.Contains(i))
                return false;
        }
        for(int i = startTime; i < endTime; i++)
        {
            booked.Add(i);
        }
        return true;
    }
}

/**
 * Your MyCalendar object will be instantiated and called as such:
 * MyCalendar obj = new MyCalendar();
 * bool param_1 = obj.Book(startTime,endTime);
 */
public class Result
{
    private int pid;
    private string condition;
    private int virtuality;
    private int iconSet;
    private int sequence;
    private int block;
    private int trial;
    private int objectToSelect;
    private int objectSelected;
    private bool correct;
    private long timeStart;
    private long timeEnd;
    private string readableTimeStamp;


    public Result() { }


    public int Pid
    {
        get { return pid; }
        set { pid = value; }
    }

    public string Condition
    {
        get { return condition; }
        set { condition = value; }
    }

    public int Virtuality
    {
        get { return virtuality; }
        set { virtuality = value; }
    }

    public int IconSet
    {
        get { return iconSet; }
        set { iconSet = value; }
    }
    public int Sequence
    {
        get { return sequence; }
        set { sequence = value; }
    }

    public int Block
    {
        get { return block; }
        set { block = value; }
    }

    public int Trial
    {
        get { return trial; }
        set { trial = value; }
    }

    public int ObjectToSelect
    {
        get { return objectToSelect; }
        set { objectToSelect = value; }
    }

    public int ObjectSelected
    {
        get { return objectSelected; }
        set { objectSelected = value; }
    }

    public bool Correct
    {
        get { return correct; }
        set { correct = value; }
    }

    public long TimeStart
    {
        get { return timeStart; }
        set { timeStart = value; }
    }

    public long TimeEnd
    {
        get { return timeEnd; }
        set { timeEnd = value; }
    }

    public string ReadableTimeStamp
    {
        get { return readableTimeStamp; }
        set { readableTimeStamp = value; }
    }


}

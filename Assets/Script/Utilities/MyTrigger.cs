
public class MyTrigger
{
    private bool lastState;
    public MyTrigger()
    {
        lastState = false;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="initialState">…Ë÷√≥ı º÷µ</param>
    public MyTrigger(bool initialState)
    {
        lastState = initialState;
    }
    public bool Onenter(bool newState)
    {
        if(newState&&(newState!=lastState))
        {
            lastState = newState;
            return true;
        }
        lastState = newState;
        return false;
    }
    public bool Onexit(bool newState)
    {
        if (!newState && (newState != lastState))
        {
            lastState = newState;
            return true;
        }
        lastState = newState;
        return false;
    }
    public void SetState(bool newState)
    {
        lastState = newState;
    }
}

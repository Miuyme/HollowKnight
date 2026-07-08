using UnityEngine;
public class MyTimer 
{
    private float TotalTime;
    private float time;
    private bool isPause;
    public MyTimer(float time)
    {
        this.TotalTime = time;
        time = 0;
        isPause = false;
    }

    public bool Do()
    {
        if(!isPause&&time<TotalTime)
            time+=Time.deltaTime;
        return time>=TotalTime?true:false;
    }
    public void Pause()
    {
        isPause = true;
    }
    public void Resume()
    {
        isPause = false;
    }
    public void Reset()
    {
        time = 0;
        isPause = false;
    }
    /// <summary>
    /// 直接将计时器设置为完成
    /// </summary>
    public void Cplt()
    {
        time = TotalTime;
    }

    public void SetTime(float time)
    {
        this.TotalTime = time;
        time = 0;
        isPause = false;
    }
}


using System;

public interface IMicrophoneInputHandler
{
    public void Start();

    public void Stop();

    public float MeasureLoudness();

    public bool IsReady();

    public float GetLastRms();
}

/// <summary>
/// What the opt-in needs from the platform measurements: start/stop them and know when they're ready.
/// Implemented in Platform by MeasurementController.
/// </summary>
public interface IMeasurementSource
{
    bool IsRunning { get; }
    bool IsMicrophoneReady { get; }
    void Start();
    void Stop();
}
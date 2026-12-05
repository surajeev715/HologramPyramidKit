
public class DoubleClapSensorDecorator : IClapSensor
{
    private readonly IClapSensor _sensor;
    private const float MAX_DURATION_BETWEEN_CLAPS_IN_SECONDS = 1.0f;
    private const float MIN_DURATION_BETWEEN_CLAPS_IN_SECONDS = 0.2f;

    private float _firstClapOccuredTimeInSeconds = 0.0f;
    private bool _hasFirstClapOccured = false;

    public DoubleClapSensorDecorator(IClapSensor sensor)
    {
        _sensor = sensor;
    }

    public bool Detect(float ratioRmsToBackground, float currentTimeInSeconds)
    {
        //The inner sensor is a state machine, so it has to see every frame.
        bool isClap = _sensor.Detect(ratioRmsToBackground, currentTimeInSeconds);
        bool result = false;

        float durationSinceFirstClap = currentTimeInSeconds - _firstClapOccuredTimeInSeconds;

        if (_hasFirstClapOccured && _isTooLateForSecondClap(durationSinceFirstClap))
        {
            //Waited too long: forget the first clap.
            _hasFirstClapOccured = false;
            _firstClapOccuredTimeInSeconds = 0.0f;
        }

        if (isClap && !_hasFirstClapOccured)
        {
            _hasFirstClapOccured = true;
            _firstClapOccuredTimeInSeconds = currentTimeInSeconds;
        }
        else if (isClap && _hasFirstClapOccured && _isValidDurationBetweenClaps(durationSinceFirstClap))
        {
            _hasFirstClapOccured = false;
            _firstClapOccuredTimeInSeconds = 0.0f;
            result = true;
        }
        //A clap that comes too fast after the first one is ignored, the first clap stays.

        return result;
    }

    private bool _isValidDurationBetweenClaps(float durationInSeconds) =>
        (durationInSeconds >= MIN_DURATION_BETWEEN_CLAPS_IN_SECONDS) && (durationInSeconds <= MAX_DURATION_BETWEEN_CLAPS_IN_SECONDS);

    private bool _isTooLateForSecondClap(float durationInSeconds) =>
        durationInSeconds > MAX_DURATION_BETWEEN_CLAPS_IN_SECONDS;
}
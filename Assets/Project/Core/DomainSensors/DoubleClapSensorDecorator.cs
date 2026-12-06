public class DoubleClapSensorDecorator : IClapSensor
{
    private readonly IClapSensor _sensor;
    private const float MAX_DURATION_BETWEEN_CLAPS_IN_SECONDS = 1.0f;
    private const float MIN_DURATION_BETWEEN_CLAPS_IN_SECONDS = 0.2f;
    private const float RESET_AFTER_DOUBLE_CLAP_IN_SECONDS = 1.0f;   

    private float _firstClapOccuredTimeInSeconds = 0.0f;
    private float _secondClapOccuredTimeInSeconds = 0.0f;
    private bool _hasFirstClapOccured = false;
    private bool _hasSecondClapOccured = false;

    public DoubleClapSensorDecorator(IClapSensor sensor)
    {
        _sensor = sensor;
    }

    public bool Detect(float ratioRmsToBackground, float currentTimeInSeconds)
    {
        //The inner sensor is a state machine, so it has to see every frame.
        bool isClap = _sensor.Detect(ratioRmsToBackground, currentTimeInSeconds);
        bool result = false;

        //A finished double clap stays visible for a moment, then both claps are reset.   ← new
        if (_hasSecondClapOccured && currentTimeInSeconds - _secondClapOccuredTimeInSeconds > RESET_AFTER_DOUBLE_CLAP_IN_SECONDS)
        {
            _hasFirstClapOccured = false;
            _hasSecondClapOccured = false;
        }

        float durationSinceFirstClap = currentTimeInSeconds - _firstClapOccuredTimeInSeconds;
        bool isWaitingForSecondClap = _hasFirstClapOccured && !_hasSecondClapOccured;

        if (isWaitingForSecondClap && _isTooLateForSecondClap(durationSinceFirstClap))
        {
            //Waited too long: forget the first clap.
            _hasFirstClapOccured = false;
            isWaitingForSecondClap = false;
        }

        if (isClap && !isWaitingForSecondClap)
        {
            //Start a new round (also after a finished double clap).
            _hasFirstClapOccured = true;
            _hasSecondClapOccured = false;
            _firstClapOccuredTimeInSeconds = currentTimeInSeconds;
        }
        else if (isClap && isWaitingForSecondClap && _isValidDurationBetweenClaps(durationSinceFirstClap))
        {
            _hasSecondClapOccured = true;
            _secondClapOccuredTimeInSeconds = currentTimeInSeconds;   // ← new
            result = true;
        }
        //A clap that comes too fast after the first one is ignored, the first clap stays.

        return result;
    }

    private bool _isValidDurationBetweenClaps(float durationInSeconds) =>
        (durationInSeconds >= MIN_DURATION_BETWEEN_CLAPS_IN_SECONDS) && (durationInSeconds <= MAX_DURATION_BETWEEN_CLAPS_IN_SECONDS);

    private bool _isTooLateForSecondClap(float durationInSeconds) =>
        durationInSeconds > MAX_DURATION_BETWEEN_CLAPS_IN_SECONDS;

    public bool HasFirstClapHappened() => _hasFirstClapOccured;

    public bool HasSecondClapHappened() => _hasSecondClapOccured;
}
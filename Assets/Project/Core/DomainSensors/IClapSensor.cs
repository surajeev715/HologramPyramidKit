using System;
using System.Collections.Generic;
using System.Text;

public interface IClapSensor
{
    public bool Detect(float ratioRmsToBackground, float currentTimeInSeconds);
}

using UnityEngine;

public class ActionContext
{
    public bool HasClap { get; set; }
    public bool HasBlow { get; set; }
    public bool HasLight { get; set; }

    public bool IsCalibrating { get; set; }
    // later: brightness, loudness, whatever new inputs you add

    public ActionContext(bool hasClap, bool hasBlow, bool hasLight, bool isCalibrating)
    {
        HasClap = hasClap;
        HasBlow = hasBlow;
        HasLight = hasLight;
        IsCalibrating = isCalibrating;
    }

    public ActionContext() : this(false, false, false, false)
    {
    }

    public void SetToCalibrationContext()
    {
        HasClap = false;
        HasBlow = false;
        HasLight = false;
        IsCalibrating = true;
    }

    public void SetToNonCalibrationContext()
    {
        IsCalibrating = false;
    }

    public ActionContext Copy()
    {
        return new ActionContext(HasClap, HasBlow, HasLight, IsCalibrating);
    }
}

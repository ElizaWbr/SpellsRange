using UnityEngine;

public class SchoolBase
{
    public GameObject currentStaff;
    public virtual void OnSchoolEnter(GameObject staff)
    {
        currentStaff = staff;
        currentStaff.SetActive(true);
    }
    public virtual void OnSchoolExit()
    {
        currentStaff.SetActive(false);
    }
}

public class SchoolYellow : SchoolBase
{
    public override void OnSchoolEnter(GameObject staff)
    {
        base.OnSchoolEnter(staff);
        Debug.Log("Yellow");
    }
}
public class SchoolPink : SchoolBase
{
    public override void OnSchoolEnter(GameObject staff)
    {
        base.OnSchoolEnter(staff);
        Debug.Log("Pink");
    }
}
public class SchoolBlue : SchoolBase
{
    public override void OnSchoolEnter(GameObject staff)
    {
        base.OnSchoolEnter(staff);
        Debug.Log("Blue");
    }
}
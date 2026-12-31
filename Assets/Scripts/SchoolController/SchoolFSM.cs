using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SchoolFSM : SchoolInputs
{
    public GameObject player;
    public GameObject speelPrefab;

    [Header("Positions")]
    public Transform staffSpawnPoint;

    [Header("Staffs")]
    public GameObject yellowStaff;
    public GameObject pinkStaff;
    public GameObject blueStaff;
    
    public Dictionary<States, SchoolBase> dictionaryState;
    public Dictionary<States, GameObject> dictionaryStaffs;

    private SchoolBase _currentState;
    
    private void Awake()
    {
        SetInputActions();

        dictionaryStaffs = new Dictionary<States, GameObject>();
        dictionaryStaffs.Add(States.YELLOW, PoolStaff(yellowStaff));
        dictionaryStaffs.Add(States.PINK, PoolStaff(pinkStaff));
        dictionaryStaffs.Add(States.BLUE, PoolStaff(blueStaff));

        dictionaryState = new Dictionary<States, SchoolBase>();
        dictionaryState.Add(States.YELLOW, new SchoolYellow());
        dictionaryState.Add(States.PINK, new SchoolPink());
        dictionaryState.Add(States.BLUE, new SchoolBlue());

        SwitchStates(States.BLUE);
    }

    private GameObject PoolStaff(GameObject staff)
    {
        GameObject newStaff = Instantiate(staff, staffSpawnPoint);
        newStaff.SetActive(false);
        return newStaff;
    }

    protected override void SwitchStates(States state)
    {
        if (_currentState != null)
        {
            _currentState.OnSchoolExit();
        }
        _currentState = dictionaryState[state];
        _currentState.OnSchoolEnter(dictionaryStaffs[state]);
    }
}

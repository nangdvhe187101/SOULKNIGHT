using System;
using System.Collections;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    public GameObject[] doors;
    public bool isClosed;
    private void Start()
    {
        isClosed = false;
        foreach(var d in doors)
        {
            d.GetComponentInChildren<Animator>().enabled = false;
        }
    }

    public void CloseDoor()
    {
        foreach(var d in doors)
        {
            d.GetComponentInChildren<Animator>().enabled = true;
            d.GetComponentInChildren<Animator>().Play("DoorClose");
        }
        isClosed = true;
    }
    
    public void OpenDoor()
    {
        foreach(var d in doors)
        {
            d.GetComponentInChildren<Animator>().Play("DoorOpen");
            d.GetComponentInChildren<Animator>().enabled = false;
        }
        isClosed = false;
    }
}

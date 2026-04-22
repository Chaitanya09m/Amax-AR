using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Request : MonoBehaviour
{
    public string Url;

    public void Open()
    {
        string t = "mailto:amaxmajor@gmail.com?subject=Request%20for%20more%20models";
        Application.OpenURL(t);
    }

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MutantsVariables : MonoBehaviour
{
    public static bool canPlayChaseSound;

    private void Awake()
    {
        canPlayChaseSound = true;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotTool : MonoBehaviour
{
    [SerializeField] private GameObject tool;
    [SerializeField] private GameObject desoration;
    [SerializeField] private Camera camera;
    [SerializeField] private Transform toolViewpoint;

    public static bool toolIsActive;
    private bool isPicking;

    private void Awake()
    {
        tool.SetActive(false);
        toolIsActive = false;
        isPicking = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            RaycastHit hit;

            if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, 4))
            {
                if (hit.transform.tag == "RobotTool" && RobotActive.robotIsActive)
                {
                    tool.SetActive(true);
                    desoration.SetActive(false);
                    toolIsActive = true;
                    isPicking = true;
                    toolViewpoint.transform.position = new Vector3 (0, 0, 0);
                }
            }
        }

        if (RobotActive.robotIsActive && isPicking)
        {
            tool.SetActive(true);
        }
        else
        {
            tool.SetActive(false);
        }
    }
}

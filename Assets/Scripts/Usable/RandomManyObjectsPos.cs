using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class RandomManyObjectsPos : MonoBehaviour
{
    [SerializeField] private Transform[] objectsPositions;
    [SerializeField] private GameObject[] objects;
    private bool objPosInUsedPos;
    private int[] usedPositions = new int[20];
    private int position;

    private void Start()
    {
        for (int i = 0; i < objects.Length; i++)
        {
            objPosInUsedPos = true;

            while (objPosInUsedPos)
            {
                position = Random.Range(0, objectsPositions.Length);

                objPosInUsedPos = HasNumberInArray(position);
            }

            usedPositions.Append(position);

            objects[i].transform.position = objectsPositions[position].position;
        }
    }

    private bool HasNumberInArray(int position)
    {
        for (int j = 0; j < usedPositions.Length; j++)
        {
            if (position == usedPositions[j])
            {
                return true;
            }
        }

        return false;
    }
}

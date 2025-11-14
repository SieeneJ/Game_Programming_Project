using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public int cropCount = 0;

    public void AddCrop(int value)
    {
        cropCount += value;
        Debug.Log("Crop harvested: " + cropCount);
    }
}

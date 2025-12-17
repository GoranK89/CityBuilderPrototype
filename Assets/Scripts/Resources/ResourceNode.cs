using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ResourceNode : MonoBehaviour
{
    public ResourceTypeSO resourceType;
    private int resourceAmount;

    private void Start()
    {
        // resourceAmount = resourceType.baseAmount;
    }

    public void TakeResource()
    {
        resourceAmount -= 1;
    }
}

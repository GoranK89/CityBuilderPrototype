using UnityEngine;

[System.Serializable]
public struct ResourceCost
{
    public ResourceTypeSO resourceType;
    public int cost;
}

[CreateAssetMenu(fileName = "BuildingDataSO", menuName = "Scriptable Objects/BuildingDataSO")]

public class BuildingDataSO : ScriptableObject
{
    public string buildingName;
    public string buildingDescription;
    public ResourceCost[] buildingCosts;
    public int maxOccupancy;
    public int storageSpace;
    public Transform prefab;
    public Sprite sprite;
}

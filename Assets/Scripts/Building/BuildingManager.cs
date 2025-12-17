using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BuildingManager : MonoBehaviour
{
    public static BuildingManager Instance { get; private set; }


    public event EventHandler<OnActiveBuildingTypeChangedEventArgs> OnActiveBuildingTypeChanged;

    public class OnActiveBuildingTypeChangedEventArgs : EventArgs
    {
        public BuildingDataSO activeBuildingType;
    }

    private Camera mainCamera;
    private BuildingTypeListSO buildingTypeList;
    private ResourceTypeListSO resourceTypeList;
    private BuildingDataSO activeBuildingType;

    private void Awake()
    {
        Instance = this;


        buildingTypeList = Resources.Load<BuildingTypeListSO>(typeof(BuildingTypeListSO).Name);
        resourceTypeList = Resources.Load<ResourceTypeListSO>(typeof(ResourceTypeListSO).Name);
    }

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
        {
            if (activeBuildingType != null && CanSpawnBuilding(activeBuildingType, UtilsClass.GetMouseWorldPosition()))
            {
                Instantiate(activeBuildingType.prefab, UtilsClass.GetMouseWorldPosition(), Quaternion.identity);

                // Deduct resources
                foreach (ResourceCost resourceCost in activeBuildingType.buildingCosts)
                {
                    ResourceTypeSO resourceType = resourceTypeList.list.Find(x => x == resourceCost.resourceType);
                    if (resourceType != null)
                    {
                        ResourceManager.Instance.ReduceResource(resourceType, resourceCost.cost);
                    }
                }
            }
        }
    }

    public void SetActiveBuildingType(BuildingDataSO buildingType)
    {
        activeBuildingType = buildingType;
        OnActiveBuildingTypeChanged?.Invoke(this, new OnActiveBuildingTypeChangedEventArgs { activeBuildingType = activeBuildingType });
    }

    public BuildingDataSO GetActiveBuildingType()
    {
        return activeBuildingType;
    }

    private bool CanSpawnBuilding(BuildingDataSO buildingType, Vector3 position)
    {
        // Check if enough resources
        foreach (ResourceCost resource in activeBuildingType.buildingCosts)
        {
            if (ResourceManager.Instance.GetResourceAmount(resource.resourceType) < resource.cost)
            {
                Debug.Log("Not enough " + resource.resourceType);
                return false;
            }

        }

        BoxCollider2D boxCollider2D = buildingType.prefab.GetComponent<BoxCollider2D>();

        Collider2D[] collider2DArray = Physics2D.OverlapBoxAll(position + (Vector3)boxCollider2D.offset, boxCollider2D.size, 0);

        bool isAreaClear = collider2DArray.Length == 0;
        if (!isAreaClear) return false;

        foreach (Collider2D collider2D in collider2DArray)
        {
            // Colliders inside the contruction radius
            BuildingDataHolder buildingTypeHolder = collider2D.GetComponent<BuildingDataHolder>();

            if (buildingTypeHolder != null)
            {
                // Has a BuildinTypeHolder
                if (buildingTypeHolder.buildingData == buildingType)
                {
                    // Theres already a building of this type within the construction radius!
                    return false;
                }
            }
        }

        float maxConstructionRadius = 25f;
        collider2DArray = Physics2D.OverlapCircleAll(position, maxConstructionRadius);

        foreach (Collider2D collider2D in collider2DArray)
        {
            // Colliders inside the contruction radius
            BuildingDataHolder buildingTypeHolder = collider2D.GetComponent<BuildingDataHolder>();
            if (buildingTypeHolder != null)
            {
                // Its a building
                return true;
            }
        }

        return false;
    }
}

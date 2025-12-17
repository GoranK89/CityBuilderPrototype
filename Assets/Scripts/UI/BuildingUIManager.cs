using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class BuildingUIManager : MonoBehaviour
{
    public static BuildingUIManager Instance { get; private set; }

    private Transform BuildingInfoUI;
    private TextMeshProUGUI textBuildingName;
    private TextMeshProUGUI textBuildingInfo;

    [Header("Events")]
    public UnityEvent<string> OnWorkplaceSelected;
    public UnityEvent OnWorkplaceDeselected;

    private void Awake()
    {
        Instance = this;

        BuildingInfoUI = transform.Find("BuildingInfoUI");
        BuildingInfoUI.gameObject.SetActive(false);

        textBuildingName = BuildingInfoUI.Find("textBuildingName").GetComponent<TextMeshProUGUI>();
        textBuildingInfo = BuildingInfoUI.Find("textBuildingInfo").GetComponent<TextMeshProUGUI>();
    }


    private void Update()
    {
        SelectBuilding();
    }

    private void SelectBuilding()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // Skip world raycast if the mouse is over a UI element (buttons or panels)
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            Vector3 currentMousePosition = UtilsClass.GetMouseWorldPosition();
            RaycastHit2D hit = Physics2D.Raycast(currentMousePosition, Vector2.zero);
            bool isBuilding = hit.transform != null && hit.transform.GetComponent<BuildingDataHolder>() != null;

            if (hit.transform == null || !isBuilding)
            {
                BuildingInfoUI.gameObject.SetActive(false);
                OnWorkplaceDeselected?.Invoke();
                return;
            }

            if (isBuilding)
            {
                Transform currentActiveBuildingPrefab = hit.transform;
                BuildingDataHolder buildingDataHolder = currentActiveBuildingPrefab?.GetComponent<BuildingDataHolder>();

                // Set building data to UI
                textBuildingName.text = buildingDataHolder.buildingData.buildingName;
                textBuildingInfo.text = buildingDataHolder.buildingData.buildingDescription;

                BuildingInfoUI.gameObject.SetActive(true);

                string selectedWorkplace = buildingDataHolder.buildingData.buildingName;
                OnWorkplaceSelected?.Invoke(selectedWorkplace);
                return;
            }
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RTSUnitSelectionSystem : MonoBehaviour
{
    [SerializeField] private Transform selectionAreaTransform;

    private Vector3 startPosition;
    private List<string> villagersSelectedList;

    private void Awake()
    {
        villagersSelectedList = new List<string>();
        selectionAreaTransform.gameObject.SetActive(false);
    }

    private void Update()
    {
        SelectTarget();
    }

    private void SelectTarget()
    {
        if (Input.GetMouseButton(0))
        {
            Vector3 currentMousePosition = UtilsClass.GetMouseWorldPosition();
            Vector3 lowerLeft = new Vector3(
                Mathf.Min(startPosition.x, currentMousePosition.x),
                Mathf.Min(startPosition.y, currentMousePosition.y));

            Vector3 upperRight = new Vector3(
                Mathf.Max(startPosition.x, currentMousePosition.x),
                Mathf.Max(startPosition.y, currentMousePosition.y));

            selectionAreaTransform.position = lowerLeft;
            selectionAreaTransform.localScale = upperRight - lowerLeft;
        }

        if (Input.GetMouseButtonDown(0))
        {
            selectionAreaTransform.gameObject.SetActive(true);
            startPosition = UtilsClass.GetMouseWorldPosition();
        }


        if (Input.GetMouseButtonUp(0))
        {
            selectionAreaTransform.gameObject.SetActive(false);
            Collider2D[] collider2DArray = Physics2D.OverlapAreaAll(startPosition, UtilsClass.GetMouseWorldPosition());


            // Deselect all previously selected villagers
            foreach (string villager in villagersSelectedList)
            {
                // villager.SetSelectedVisible(false); - implement in Unit.cs
            }
            villagersSelectedList.Clear();

            // Select new villagers within the selection area
            foreach (Collider2D collider2D in collider2DArray)
            {
                string villagersSelected = collider2D.GetComponent<string>();
                if (villagersSelected != null)
                {
                    // villagersSelected.SetSelectedVisible(true); - implement in Unit.cs
                    villagersSelectedList.Add(villagersSelected);
                }
            }
        }

    }
}

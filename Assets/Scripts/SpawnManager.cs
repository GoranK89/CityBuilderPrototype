using System;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }
    public UnityEngine.Events.UnityEvent<Unit> OnUnitSpawned = new UnityEngine.Events.UnityEvent<Unit>();

    [SerializeField] GameObject unitPrefab;

    private void Awake()
    {
        Instance = this;
    }

    public void SpawnNewUnit(Transform spawnPosition, int numOfUnits = 5)
    {
        for (int i = 0; i < numOfUnits; i++)
        {

            Unit newUnit = new Unit();
            newUnit.unitName = newUnit.GenerateRandomName();
            newUnit.age = newUnit.GenerateRandomAdultAge();

            // Randomize spawn position with offset
            Vector3 randomOffset = new Vector3(UnityEngine.Random.Range(-10f, 10f), UnityEngine.Random.Range(-10f, 10f), 0f);
            Vector3 randomSpawnPosition = spawnPosition.position + randomOffset;

            // instantiate game object and link data to it
            GameObject villagerGO = Instantiate(unitPrefab, randomSpawnPosition, Quaternion.identity);
            VillagerDataHolder villagerDataView = villagerGO.GetComponent<VillagerDataHolder>();
            if (villagerDataView != null)
            {
                villagerDataView.villagerData = newUnit;
            }
            OnUnitSpawned.Invoke(newUnit);

        }
    }
}

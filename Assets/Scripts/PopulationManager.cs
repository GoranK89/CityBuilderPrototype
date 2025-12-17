using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class PopulationManager : MonoBehaviour
{
    public static PopulationManager Instance { get; private set; }

    [Header("Tracking")]
    [SerializeField] private List<Unit> allVillagers = new List<Unit>();

    [SerializeField] private Transform spawnPoint;

    // Fast lookups
    private Dictionary<Unit, Assignment> unitAssignments = new Dictionary<Unit, Assignment>();

    [Header("Events")]
    public UnityEvent<Unit> OnUnitSpawned;
    public UnityEvent<Unit> OnUnitAssigned;
    public UnityEvent<Unit> OnUnitDeregistered;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SpawnManager.Instance.OnUnitSpawned.AddListener(RegisterVillager);

        SpawnManager.Instance.SpawnNewUnit(spawnPoint, 10);
    }


    public void RegisterVillager(Unit villager)
    {
        if (allVillagers.Contains(villager) || villager == null) return;

        allVillagers.Add(villager);
    }

    public void DeregisterVillager(Unit villager)
    {
        if (!allVillagers.Contains(villager)) return;

        allVillagers.Remove(villager);
        unitAssignments.Remove(villager);
        OnUnitDeregistered?.Invoke(villager);
    }
}

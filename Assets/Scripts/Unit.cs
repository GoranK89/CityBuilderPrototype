using UnityEngine;

public class Unit
{
    [Header("Basic Info")]
    public string unitName;
    public int age;
    public bool isAdult => age >= 18;

    [Header("Relationships")]
    public Unit partner; // For pairing
    // public Family currentFamily;

    public string GenerateRandomName()
    {
        string[] names = { "Kora", "Tano", "Lira", "Mako", "Nira", "Saru", "Vala", "Zeno" };
        return names[Random.Range(0, names.Length)];
    }

    public int GenerateRandomAdultAge()
    {
        return Random.Range(18, 60);
    }
}

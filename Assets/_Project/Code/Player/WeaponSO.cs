using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]
public class WeaponSO : ScriptableObject
{
    public string name;
    public string type;
    public float rate;
    public int damage;
    public int range;
}

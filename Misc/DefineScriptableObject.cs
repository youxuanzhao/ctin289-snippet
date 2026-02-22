using UnityEngine;

[CreateAssetMenu(fileName = "ScriptableObjectName", menuName = "MenuPath/ScriptableObjectName")]
public class ScriptableObjectName : ScriptableObject
{
    [SerializeField] private int intValue;
    public int getIntValue() { return intValue; }
    public int setIntValue(int newValue) { intValue = newValue; return intValue; }
}
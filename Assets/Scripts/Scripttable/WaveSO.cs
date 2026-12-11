using UnityEngine;

[CreateAssetMenu(fileName = "WaveSO", menuName = "Scriptable Objects/WaveSO")]
public class WaveSO : ScriptableObject
{
    public EnemyData[] enemies;
    public WaveType waveType;
    public Vector3[] staticPositions;
    public bool instantWave;
    public float timeBetweenEnemies;
}

public enum EnemyType
{
    Regular,
    Tank,
    Quick,
}

public enum WaveType
{
    Static,
    Random,
}
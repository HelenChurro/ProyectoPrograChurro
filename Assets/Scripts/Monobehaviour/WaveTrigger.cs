using UnityEngine;

public class WaveTrigger : MonoBehaviour
{
    [SerializeField] private bool waveSpawned = false;

    [SerializeField] private Spawner spawner;
    [SerializeField] private WaveSO[] waveInformation;

    private void OnTriggerEnter(Collider other)
    {
        if (waveSpawned) { return; }

        if (!other.CompareTag("Player")) { return; }

        spawner.StartSpawning(waveInformation);

        waveSpawned = true;
    }
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}

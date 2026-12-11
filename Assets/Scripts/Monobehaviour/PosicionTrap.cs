using UnityEngine;

public class PosicionTrap : MonoBehaviour, IInteractable
{

    [Header("Construccion")]
    [SerializeField] private GameObject trapPrefab;
    [SerializeField] private int materialCost = 5;

    [Header("Interaccion")]
    [SerializeField] private GameObject ImagenE;
    [SerializeField] private float interactionRange = 2f;

    private PlayerController player;
    private GameObject Einteractuable;
    private bool built;

    private void Start()
    {
        player = FindAnyObjectByType<PlayerController>();

        if (ImagenE != null)
        {
            Einteractuable = Instantiate(
                ImagenE,
                transform.position + Vector3.up * 2f,
                Quaternion.identity
            );

            Einteractuable.SetActive(false);
        }
    }

    private void Update()
    {
        if (player == null || built) return;

        float distance = Vector3.Distance(
            transform.position,
            player.transform.position
        );

        if (Einteractuable != null)
        {
            Einteractuable.SetActive(distance <= interactionRange);
        }
    }

    public void Interact()
    {
        if (built||player == null) return;

        if (player.totalResources >= materialCost)
        {
            player.totalResources -= materialCost;

            Instantiate(
                trapPrefab,
                transform.position,
                transform.rotation
            );

            built = true;

            if (Einteractuable != null)
            {
                Destroy(Einteractuable);
            }

            Debug.Log("SeConstruyo la Trampa");
            Debug.Log("Quedan... " + player.totalResources);
        }
        else
        {
            Debug.Log("FaltanMateriales");
        }
    }

    private void OnDestroy()
    {
        if (Einteractuable != null)
        {
            Destroy(Einteractuable);
        }
    }
}


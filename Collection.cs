using UnityEngine;

public class Collection : MonoBehaviour
{
    public Transform Consumable;
    public float consumableRadius;
    public float pointAddition;
    public LayerMask playerLayer;

    public bool isActivated;
    void Update()
    {
        Collider[] sensed = Physics.OverlapSphere(Consumable.transform.position, consumableRadius, playerLayer);

        if (sensed.Length > 0 && !isActivated)
        {
            isActivated = true;
            PlayerMovement.points += pointAddition * PlayerMovement.pointMultiplier;
            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public class WoodItem : MonoBehaviour
{
    public float flyOutTime = 0.3f;
    public float attractSpeed = 4f;
    public float attractDistance = 2f;
    public float flyOutDistanceMin = 0.8f;
    public float flyOutDistanceMax = 1.5f;

    private Vector2 targetPos;
    private bool isFlyingOut = false;
    private bool isAttracting = false;
    private float timer = 0f;

    private Transform player;
    private ItemData itemData;

    public void InitFlyOut()
    {
        Vector2 dir = Random.insideUnitCircle.normalized;
        float dist = Random.Range(flyOutDistanceMin, flyOutDistanceMax);
        targetPos = (Vector2)transform.position + dir * dist;
        isFlyingOut = true;
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        itemData = GetComponent<InventoryItem>()?.itemData;
    }

    void Update()
    {
        if (isFlyingOut)
        {
            timer += Time.deltaTime;
            transform.position = Vector2.Lerp(transform.position, targetPos, timer / flyOutTime);

            if (timer >= flyOutTime)
            {
                isFlyingOut = false;
                isAttracting = true;
            }

            return;
        }

        if (isAttracting && player != null)
        {
            float dist = Vector2.Distance(transform.position, player.position);
            if (dist < attractDistance)
            {
                transform.position = Vector2.MoveTowards(transform.position, player.position, attractSpeed * Time.deltaTime);

                if (dist < 0.2f)
                {
                    if (itemData != null && InventoryManager.Instance != null)
                    {
                        InventoryManager.Instance.AddItem(itemData);
                    }

                    Destroy(gameObject);
                }
            }
        }
    }
}

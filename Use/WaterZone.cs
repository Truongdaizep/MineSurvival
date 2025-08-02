using UnityEngine;

public class WaterSource : MonoBehaviour
{
    public GameObject collectWaterButton;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            collectWaterButton.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            collectWaterButton.SetActive(false);
        }
    }
}

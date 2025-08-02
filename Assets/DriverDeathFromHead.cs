using UnityEngine;

public class DriverDeathFromHead : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Ground"))
        {
            GameManager.Instance.GameOver();
        }
    }

}

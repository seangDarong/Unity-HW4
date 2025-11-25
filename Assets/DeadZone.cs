using UnityEngine;

public class DeathZone : MonoBehaviour
{
    public LogicManager logicManager; // drag your LogicManager here

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("cat"))
        {
            logicManager.gameOver();
        }
    }
}

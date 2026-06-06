using UnityEngine;

public class ZonaMuerte : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();

            if (GetComponent<JefeCangrejo>() != null || CompareTag("Enemigo"))
            {
                if (player != null)
                {
                    player.RecibirDano(3);
                }
                return;
            }

            SistemaCristales sistema = collision.GetComponent<SistemaCristales>();

            if (sistema != null)
            {
                sistema.Reaparecer();
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            }

            if (player != null)
            {
                player.StopFallingScream();
            }
        }
    }
}
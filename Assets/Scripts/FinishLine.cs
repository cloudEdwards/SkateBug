using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class FinishLine : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player")) {
            gameObject.GetComponentInChildren<ParticleSystem>().Play();
            StartCoroutine(StopPlayer(other));
            Invoke("Respawn", 2f);
        }
    }

    IEnumerator StopPlayer(Collider2D other)
    {
        while (true) {
            yield return new WaitForSeconds(0.5f);
            other.GetComponent<PlayerController>().isStopped = true;
        }
    }

    public void Respawn()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

using System.Collections;
using UnityEngine;

public class Building : MonoBehaviour
{
    [SerializeField] private GameObject fire;
    [SerializeField] private float checkInterval = 1f;

    public bool isBurning = false;

    private void Start()
    {
        isBurning = false;
        if (fire != null) fire.SetActive(false);

        StartCoroutine(FireCheckRoutine());
    }

    private IEnumerator FireCheckRoutine()
    {
        while (!isBurning)
        {
            yield return new WaitForSeconds(checkInterval);

            // Random.Range with ints excludes the max, so (0, 20) gives 0-19
            int roll = Random.Range(0, 20);

            if (roll == 0)
            {
                isBurning = true;
                if (fire != null) fire.SetActive(true);

                // Tell the manager a fire started
                if (GameManager.Instance != null)
                    GameManager.Instance.FireStarted();
            }
        }
        // Loop exits once isBurning is true, so the "timer" stops on its own
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (isBurning && other.CompareTag("Player"))
        {
            Extinguish();
        }
    }

    public void Extinguish()
    {
        isBurning = false;
        if (fire != null) fire.SetActive(false);
        Debug.Log($"{name} was extinguished", gameObject);

        // Tell the manager a fire was put out (+100)
        if (GameManager.Instance != null)
            GameManager.Instance.FireExtinguished();

        // Optional: let the building catch fire again later
        StartCoroutine(FireCheckRoutine());
    }
}
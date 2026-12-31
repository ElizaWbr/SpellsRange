using UnityEngine;

public class MagicSpell : MonoBehaviour
{
    public float timeToReset = 5f;
    public string tagToLook = "Tower";

    private Vector3 dir;

    private void Awake()
    {
        dir = new Vector3(5, 0, 0);
    }

    void Update()
    {
        transform.Translate(dir * Time.deltaTime);
    }

    public void StartSpell()
    {
        Invoke(nameof(FinishUsage), timeToReset);
    }

    private void FinishUsage()
    {
        gameObject.SetActive(false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == tagToLook)
        {
            FinishUsage();
        }
    }
}

using UnityEngine;

public class NoGoZone : MonoBehaviour
{
    public SpriteRenderer sprite;
    public Transform target;
    public float shakeIntensity = 1f;
    bool isWin;

    private void Update()
    {
        if (target != null)
        {
            var distance = Mathf.Sqrt(Mathf.Pow(target.position.x - this.transform.position.x, 2) + Mathf.Pow(target.position.y - this.transform.position.y, 2));
            var vectorDist = Vector3.Distance(target.position, this.transform.position);
            Debug.Log($"Distance {distance:f2}, Vector {vectorDist:F2}");

            if (1 > distance)
            {
                target.transform.position = Vector3.zero;
            }
            if (3 > distance)
            {
                sprite.color = Color.red;
                Shake();

            }
            else 
            {
                sprite.color = Color.white;
            }

        }
    }

    private void Shake()
    {
        float x = Random.Range(-10f, 10f);
        float y = Random.Range(-10f, 10f);
        float z = Random.Range(-10f, 10f);
        Quaternion targetRot = Quaternion.Euler(x, y, z);
        this.transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRot, Time.deltaTime * 10f);

    }

    private void TriggerCondition(bool isWin = false) 
    {

    }

}

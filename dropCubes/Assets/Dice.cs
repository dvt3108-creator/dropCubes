using UnityEngine;

public class Dice : MonoBehaviour
{
    [SerializeField] private Transform[] faces; 
    private Rigidbody rb;

    private void Awake() => rb = GetComponent<Rigidbody>();

    public void Throw(float minForce, float maxForce)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        var force = new Vector3(
            Random.Range(-1f, 1f),
            Random.Range(0.5f, 1f),
            Random.Range(-1f, 1f)
        ).normalized * Random.Range(minForce, maxForce);

        var torque = Random.insideUnitSphere * Random.Range(minForce, maxForce);

        rb.AddForce(force, ForceMode.Impulse);
        rb.AddTorque(torque, ForceMode.Impulse);
    }

    public int GetTopFaceValue()
    {
        Transform topFace = null;
        var maxY = float.MinValue;

        foreach (var f in faces)
        {
            if (f.position.y > maxY)
            {
                maxY = f.position.y;
                topFace = f;
            }
        }

        return topFace != null && int.TryParse(topFace.name, out var val) ? val : 0;
    }

    public bool IsStopped(float threshold = 0.01f) =>
        rb.linearVelocity.magnitude < threshold && rb.angularVelocity.magnitude < threshold;
}


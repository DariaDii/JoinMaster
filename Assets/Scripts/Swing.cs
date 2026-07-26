using UnityEngine;

public class Swing : MonoBehaviour
{
    [SerializeField] private float _pushForce;
    [SerializeField] private float _maxAngle;
    [SerializeField] private Rigidbody _rigidbody;

    private float _minPushAngle = 5f;

    public void Move()
    {
        float currentAngle = GetCurrentAngle();

        if (Mathf.Abs(currentAngle) >= _maxAngle)
            return;

        Vector3 direction = currentAngle > _minPushAngle ? -Vector3.right : Vector3.right;

        _rigidbody.AddRelativeForce(direction * _pushForce, ForceMode.Impulse);
    }

    private float GetCurrentAngle()
    {
        float angle = transform.localEulerAngles.z;
        if (angle > 180) angle -= 360;
        return angle;
    }
}
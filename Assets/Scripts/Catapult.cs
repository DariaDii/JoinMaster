using System.Collections;
using UnityEngine;

public class Catapult : MonoBehaviour
{
    [SerializeField] private Rigidbody _restPosition;
    [SerializeField] private Rigidbody _endAttackPosition;
    [SerializeField] private SpringJoint _springJoint;
    [SerializeField] private float _spring;
    [SerializeField] private Transform _spawnBallposition;
    [SerializeField] private Ball _ballPrefab;
    [SerializeField] private float _arrivalThreshold = 0.1f;
    [SerializeField] private Transform _armTip;

    private float _thresholdSqr;

    private void Start()
    {
        _thresholdSqr = _arrivalThreshold * _arrivalThreshold;

        _springJoint.connectedBody = _restPosition;
        _springJoint.spring = _spring;

        CreateBall();
    }

    public void Attack()
    {
        _springJoint.connectedBody = _endAttackPosition;
    }

    public void Restart()
    {
        _springJoint.connectedBody = _restPosition;
        StartCoroutine(ReloadAfterLower());
    }

    private IEnumerator ReloadAfterLower()
    {
        while ((_armTip.position - _restPosition.position).sqrMagnitude > _thresholdSqr)
        {
            yield return null;
        }

        CreateBall();
    }

    private void CreateBall()
    {
        Instantiate(_ballPrefab, _spawnBallposition.position, _spawnBallposition.rotation);
    }
}
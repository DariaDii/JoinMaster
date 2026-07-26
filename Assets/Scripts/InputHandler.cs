using UnityEngine;

public class InputHandler : MonoBehaviour
{
    [SerializeField] private Catapult _catapult;
    [SerializeField] private Swing _swing;
    [SerializeField] private InputReader _inputReader;

    private void OnEnable()
    {
        _inputReader.Attacked += _catapult.Attack;
        _inputReader.CatapultReset += _catapult.Restart;
        _inputReader.Interacted += _swing.Move;
    }

    private void OnDisable()
    {
        _inputReader.Attacked -= _catapult.Attack;
        _inputReader.CatapultReset -= _catapult.Restart;
        _inputReader.Interacted -= _swing.Move;
    }
}
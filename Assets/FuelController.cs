using UnityEngine;
using UnityEngine.UI;

public class FuelController : MonoBehaviour
{
    public static FuelController Instance;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    [SerializeField] private Image _fuelBar;
    [SerializeField,Range(0.1f, 5f)] private float _fuelDrainRate = 1f;
    [SerializeField] private float _maxFuelAmt = 100f;

    [SerializeField] private Gradient _fuelGradient;

    private float _currentFuelAmt;

    private void Start()
    {
        _currentFuelAmt = _maxFuelAmt;
        UpdateUI();
    }

    private void UpdateUI(){
        _fuelBar.fillAmount = (_currentFuelAmt / _maxFuelAmt); 
        _fuelBar.color = _fuelGradient.Evaluate(_fuelBar.fillAmount);
    }

    private void Update()
    {
        _currentFuelAmt -= _fuelDrainRate * Time.deltaTime;
        UpdateUI();
        if(_currentFuelAmt <= 0f)
        {
            GameManager.Instance.GameOver();
        }
    }
    public void FillFuel()
    {
        _currentFuelAmt = _maxFuelAmt;
        UpdateUI();
    }

}

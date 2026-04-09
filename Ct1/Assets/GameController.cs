using UnityEngine;

public class GameController : MonoBehaviour
{
    public TMPro.TMP_Text scoreText;
    public TMPro.TMP_Text timeText;

    private GameData _data;
    private ISaveService _saveService;

    private float _pressStartTime;
    private bool _isHolding;

    void Awake()
    {
        _saveService = new JsonFileSaveService();

        _data = _saveService.Load();
    }

    void Update()
    {
        _data.PlayTime += Time.deltaTime;

        UpdateUI();
    }

    void UpdateUI()
    {
        scoreText.text = $"Score: {_data.Score:F1}";
        timeText.text = $"Time: {_data.PlayTime:F1}s";
    }

    public void OnPointerDown()
    {
        _isHolding = true;
        _pressStartTime = Time.time;
    }

    public void OnPointerUp()
    {
        if (!_isHolding) return;

        float holdTime = Time.time - _pressStartTime;

        float points = CalculatePoints(holdTime);

        _data.Score += points;

        _isHolding = false;
    }

    float CalculatePoints(float holdTime)
    {
        float basePoints = 10f;
        return basePoints * holdTime;
    }

    void OnApplicationQuit()
    {
        Save();
    }

    public void Save()
    {
        _saveService.Save(_data);
    }
}

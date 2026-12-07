using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] private GameObject _startGameUI;
    [SerializeField] private GameObject _gameOverUI;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _pointsText;
    [SerializeField] private TMP_Text _commonText;
    [SerializeField] private TMP_Text _uncommonText;
    [SerializeField] private TMP_Text _rareText;
    [SerializeField] private TMP_Text _finalCommonText;
    [SerializeField] private TMP_Text _finalUncommonText;
    [SerializeField] private TMP_Text _finalRareText;
    [SerializeField] private TMP_Text _finalTotalText;

    // Add member variables to store references to all of the UI text.

    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;

    private float _timeRemaining;
    private bool _runGame;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        SetGameEnabled(false);
        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        if (_runGame)
        {
            _timeRemaining -= Time.deltaTime;

            // Update the game timer text.
            _timerText.text = Mathf.Max(0, _timeRemaining).ToString("0.0");

            if (_timeRemaining <= 0)
            {
                EndGame();
            }
        }
    }

    // ------------------------------------------------------------------------
    public void StartGame()
    {
        _startGameUI.SetActive(false);
        _gameOverUI.SetActive(false);
        
        SetGameEnabled(true);

        _timeRemaining = _maxTimeSeconds;

        // Update the game timer text.
        _timerText.text = Mathf.Max(0, _timeRemaining).ToString("0.0");
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    // ------------------------------------------------------------------------
    private void EndGame()
    {
        SetGameEnabled(false);
        _gameOverUI.SetActive(true);

        int finalTotal = _commonPoints + _uncommonPoints * 2 + _rarePoints * 3;

        _finalCommonText.text = "Common: " + _commonPoints;
        _finalUncommonText.text = "Uncommon: " + _uncommonPoints;
        _finalRareText.text = "Rare: " + _rarePoints;
        _finalTotalText.text = "Total: " + finalTotal;
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void SetGameEnabled(bool enabled)
    {
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        _player.enabled = enabled;
        _runGame = enabled;
    }

    // ------------------------------------------------------------------------
    // Add a paramter to this method to represent the item's rarity.
    public void CollectItem (Rarity rarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        Debug.Log("Collected: " + rarity);
        switch (rarity)
        {
            case Rarity.Common: _commonPoints++; break;
            case Rarity.Uncommon: _uncommonPoints++; break;
            case Rarity.Rare: _rarePoints++; break;
        }

        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    public void RemoveItem (Rarity rarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch (rarity)
        {
            case Rarity.Common: _commonPoints--; break;
            case Rarity.Uncommon: _uncommonPoints--; break;
            case Rarity.Rare: _rarePoints--; break;
        }
        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void UpdatePointsText()
    {
        _commonText.text = $"Common: {_commonPoints}";
        _uncommonText.text = $"Uncommon: {_uncommonPoints}";
        _rareText.text = $"Rare: {_rarePoints}";

        // Common×1, Uncommon×2, Rare×3
        int total = _commonPoints + _uncommonPoints * 2 + _rarePoints * 3;
        _pointsText.text = $"Points: {total}";
    }
}
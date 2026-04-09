using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

public class GameController : MonoBehaviour
{
    public List<CardData> Cards;

    public TMP_Text cardText;
    public TMP_Text statsText;

    private Dictionary<string, CardData> _cardMap;
    private GameState _state;
    private GameHistory _history;

    void Start()
    {
        _history = new GameHistory();

        _cardMap = Cards.ToDictionary(c => c.Id, c => c);

        _state = new GameState
        {
            Stats = new Stats { People = 50, Army = 50, Gold = 50, Faith = 50 },
            CurrentCardId = Cards[0].Id
        };

        ShowCard();
    }

    public void ChooseLeft()
    {
        ApplyChoice(CurrentCard.LeftChoice);
    }

    public void ChooseRight()
    {
        ApplyChoice(CurrentCard.RightChoice);
    }

    void ApplyChoice(CardChoice choice)
    {
        _history.Push(_state);

        _state = new GameState
        {
            Stats = _state.Stats,
            CurrentCardId = choice.NextCardId
        };

        _state.Stats.Apply(choice.Effect);

        ShowCard();
    }

    public void Undo()
    {
        var prev = _history.Undo();

        if (prev != null)
        {
            _state = prev;
            ShowCard();
        }
    }

    CardData CurrentCard => _cardMap[_state.CurrentCardId];

    void ShowCard()
    {
        var card = CurrentCard;

        cardText.text = card.Description;

        statsText.text =
            $"People: {_state.Stats.People}\n" +
            $"Army: {_state.Stats.Army}\n" +
            $"Gold: {_state.Stats.Gold}\n" +
            $"Faith: {_state.Stats.Faith}";
    }
}

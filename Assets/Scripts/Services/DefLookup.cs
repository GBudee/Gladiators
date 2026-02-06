using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using State;
using State.CardScripts;
using UnityEngine;
using Utilities;

public class DefLookup : MonoBehaviour
{
    private Dictionary<int, string> _tags = new();
    private Dictionary<string, Sprite> _sprites = new();
    private Dictionary<int, CardDef> _cardDefs = new();
    private Dictionary<int, DeckDef> _deckDefs = new();
    
    private class TagDef
    {
        public readonly int ID;
        public readonly string Name;
    }
    
    public void LoadAll()
    {
        // Load Card Sprites
        var sprites = Resources.LoadAll<Sprite>("Card Art/");
        foreach (var element in sprites)
        {
            _sprites.Add(element.name, element);
        }
        
        // Load Design Data
        if (CSVParser.Parse<TagDef>("Design Data/Tags", out var tagDefResult))
            foreach (var element in tagDefResult)
            {
                _tags.Add(element.ID, element.Name);
            }

        if (CSVParser.Parse<CardDef>("Design Data/Cards", out var cardDefResult))
            foreach (var element in cardDefResult)
            {
                if (_sprites.TryGetValue(element.SpriteName, out var result)) element.Sprite = result;
                _cardDefs.Add(element.ID, element);
            }

        if (CSVParser.Parse<DeckDef>("Design Data/Decks", out var deckResult))
            foreach (var element in deckResult)
            {
                _deckDefs.Add(element.ID, element);
            }
        
        var cardScriptClasses = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.BaseType == typeof(CardScript));
        foreach (var element in cardScriptClasses)
        {
            var cardScript = Activator.CreateInstance(element) as CardScript;
            if (cardScript == null) continue;
            var cardDef = GetCardDef(cardScript.CardDefID);
            if (cardDef == null) continue;
            cardDef.Script = cardScript;
        }
    }
    
    public string GetTag(int id) => _tags.TryGetValue(id, out var result) ? result : "Invalid";
    public CardDef GetCardDef(int id) => _cardDefs.TryGetValue(id, out var result) ? result : null;
    public DeckDef GetDeckDef(int id) => _deckDefs.TryGetValue(id, out var result) ? result : null;
}
    
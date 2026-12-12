using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class DialogueManager : MonoBehaviour
{
    public RuntimeDialogueGraph RuntimeGraph;

    [Header("UI Components")]
    public GameObject DialoguePanel;
    public TextMeshProUGUI SpeakerNameText;
    public TextMeshProUGUI DialogueText;

    [Header("Choice Button UI")]
    public Button ChoiceButtonPrefab;
    public Transform ChoiceButtonContainer;

    private Dictionary<string, RuntimeDialogueNode> _nodeLookup = new Dictionary<string, RuntimeDialogueNode>();
    private RuntimeDialogueNode _currentNode;

    private void Start()
    {
        foreach (var node in RuntimeGraph.AllNodes)
        {
            _nodeLookup[node.NodeID] = node;
        }
        if (!string.IsNullOrEmpty(RuntimeGraph.EntryNodeID))
        {
            ShowNode(RuntimeGraph.EntryNodeID);
        }
        else
        {
            EndDialogue();
        }
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && _currentNode !=null && _currentNode.Choices.Count == 0)
        {
            if(!string.IsNullOrEmpty(_currentNode.NextNodeID))
            {
                ShowNode(_currentNode.NextNodeID);
            }
            else
            {
                EndDialogue();
            }
        }
    }
    private async void ShowNode(string nodeID)
    {
        if(!_nodeLookup.ContainsKey(nodeID))
        {
            EndDialogue();
            return;
        }
        _currentNode = _nodeLookup[nodeID];

        DialoguePanel.SetActive(true);
        SpeakerNameText.SetText(_currentNode.SpeakerName);
        string DialogueLenguaje = await GetText(_currentNode);
        DialogueText.SetText(DialogueLenguaje);

        foreach (Transform child in ChoiceButtonContainer)
        {
            Destroy(child.gameObject);
        }

        if (_currentNode.Choices.Count>0)
        {
            foreach (var choice in _currentNode.Choices)
            {
                Button button = Instantiate(ChoiceButtonPrefab, ChoiceButtonContainer);

                TextMeshProUGUI buttonText = button.GetComponent<TextMeshProUGUI>();
                if(buttonText != null)
                {
                    buttonText.text = choice.ChoiceText;
                }
                if (button != null)
                {
                    button.onClick.AddListener(() =>
                    {
                        if (!string.IsNullOrEmpty(choice.DestinationID))
                        {
                            ShowNode(choice.DestinationID);
                        }
                        else
                        {
                            EndDialogue() ;
                        }
                    });
                }
        }
    }
    }
    private async Awaitable<string> GetText(RuntimeDialogueNode line)
    {
        string original = line.DialogueText ?? string.Empty;
        if (string.IsNullOrEmpty(line.KeyID)) return original;
        try
        {
            var op = LocalizationSettings.StringDatabase.GetLocalizedStringAsync("Idioma", line.KeyID);
            await op.Task;
            string texto = op.Result;
            return string.IsNullOrEmpty(texto) || texto.StartsWith("No translation found") ? original : texto;
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning("DialogueManager: no se pudo traducir. " + ex.Message);
            return original;
        }
    }

    private void EndDialogue()
    {
        DialoguePanel.SetActive(false);
        _currentNode = null;

        foreach (Transform child in ChoiceButtonContainer)
        {
            Destroy(child.gameObject);
        }
    }
}

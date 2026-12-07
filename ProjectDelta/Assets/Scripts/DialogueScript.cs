using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;
using Unity.VisualScripting;

public class DialogueScript : MonoBehaviour
{
    private BoxCollider dialogueTrigger; // Reference to the BoxCollider that triggers the dialogue
    public TextMeshProUGUI textComponent; // Reference to the TextMeshProUGUI component that displays the dialogue text
    public TextMeshProUGUI speakerName; // Reference to the TextMeshProUGUI component that displays the speaker's name
    public Image textBorder; // Reference to the Image component that serves as the border for the dialogue text
    public string[] lines;
    public float textSpeed = 0.05f; // Speed at which the text is displayed (in seconds per character)
    public int textIndex; // Index of the current line of dialogue being displayed
    public MovePlayer player; // Reference to the MovePlayer script to control player movement during dialogue
    public bool isDialogueActive; // Flag to indicate if dialogue is currently active



    void Awake()
    {
        dialogueTrigger = GetComponent<BoxCollider>(); // Get the BoxCollider component attached to this GameObject
        // Ensure the dialogue trigger is set to trigger mode
        if (dialogueTrigger != null)
        {
            dialogueTrigger.isTrigger = true;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textBorder.gameObject.SetActive(false); // Deactivate the text border at the start
        textComponent.text = string.Empty; // Clear the text component at the start
        speakerName.text = this.transform.parent.name; // Set the speaker's name to the name of the GameObject this script is attached to
        player = GameObject.FindAnyObjectByType<MovePlayer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && isDialogueActive) // Check if the mouse exists and left-click was pressed this frame
        {
            if (textComponent.text == lines[textIndex]) // Check if the current line of dialogue has finished displaying
            {
                indexLine(); // Move to the next line of dialogue when the left mouse button is clicked
            }
            else
            {
                StopAllCoroutines(); // Stop all coroutines to prevent overlapping text display
                textComponent.text = lines[textIndex]; // Display the current line of dialogue immediately without typing effect
            }
        }
    }

    void StartDialogue()
    {
        textIndex = 0; // Reset the text index to the first line of dialogue
        player.StateInteract(); // Change the player's state to Interacting when dialogue starts
        textBorder.gameObject.SetActive(true); // Activate the text border when dialogue starts
        textComponent.gameObject.SetActive(true); // Activate the text component when dialogue starts
        isDialogueActive = true; // Set the dialogue active flag to true
        StartCoroutine(TypeLine()); // Start the coroutine to display the dialogue text
    }

    IEnumerator TypeLine()
    {
        // Loop through each character in the current line of dialogue
        foreach (char c in lines[textIndex].ToCharArray())
        {
            textComponent.text += c; // Add the character to the text component
            yield return new WaitForSeconds(textSpeed); // Wait for the specified text speed before displaying the next character
        }
    }

    void indexLine()
    {
        if (textIndex < lines.Length - 1) // Check if there are more lines of dialogue to display
        {
            textIndex++; // Move to the next line of dialogue
            textComponent.text = string.Empty; // Clear the text component for the new line
            StartCoroutine(TypeLine()); // Start the coroutine to display the new line of dialogue
        }
        else
        {
            textComponent.gameObject.SetActive(false); // Deactivate the text component when all lines of dialogue have been displayed
            textBorder.gameObject.SetActive(false); // Deactivate the text border when all lines of dialogue have been displayed
            player.StateIdle(); // Change the player's state back to Idle when dialogue ends
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Check if the object that entered the trigger is tagged as "Player"
        {
            StartDialogue(); // Start the dialogue when the player enters the trigger
        }
    }
}

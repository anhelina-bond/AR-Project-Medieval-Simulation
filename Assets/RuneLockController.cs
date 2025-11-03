using UnityEngine;
using TMPro; // Or using UnityEngine.UI;
using System.Collections.Generic;

public class RuneLockController : MonoBehaviour
{
    [Header("Puzzle Setup")]
    [Tooltip("Drag the three rune objects here in the CORRECT order for the solution.")]
    public List<RuneController> correctSequence;

    [Header("Feedback")]
    [Tooltip("The UI Text object for showing instructions.")]
    public TextMeshProUGUI feedbackText;
    public Material correctMaterial; // A material to show a correct selection (e.g., Gold)
    public Material defaultMaterial; // The original material of the runes

    [Header("On Success")]
    [Tooltip("Assign the lid object that has the ChestLidController script.")]
    public ChestLidController lidController;

    private List<RuneController> playerInputSequence = new List<RuneController>();
    private int currentStep = 0;

    void Start()
    {

        feedbackText.text = "Select the runes in the correct order.";
    }

    // This function is called by a RuneController when it is clicked
    public void RuneSelected(RuneController selectedRune)
    {
        // Check if the selected rune is the next correct one in the sequence
        if (selectedRune == correctSequence[currentStep])
        {
            // --- THIS IS A STEP OF SELECTION ---
            playerInputSequence.Add(selectedRune);
            selectedRune.GetComponent<Renderer>().material = correctMaterial; // Give positive feedback
            currentStep++;

            feedbackText.text = $"Correct! {currentStep} of {correctSequence.Count} runes selected.";

            // Check if the puzzle is complete
            if (currentStep >= correctSequence.Count)
            {
                PuzzleSolved();
            }
        }
        else
        {
            // Player selected the wrong rune, so reset the puzzle
            feedbackText.text = "Incorrect sequence. Try again!";
            currentStep = 0;
            playerInputSequence.Clear();

            // Reset the material of all runes
            foreach (var rune in correctSequence)
            {
                rune.GetComponent<Renderer>().material = defaultMaterial;
            }
        }
    }

    void PuzzleSolved()
    {
        feedbackText.text = "The chest is unlocked!";

        // Open the chest lid
        if (lidController != null)
        {
            lidController.OpenLid();
        }

        // Disable the runes so they can't be clicked anymore
        foreach (var rune in correctSequence)
        {
            rune.gameObject.SetActive(false);
        }

        // --- NEW LINE ---
        // Notify the GameManager that the puzzle is complete.
        GameManager.instance.OnPuzzleSolved();
    }
}
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI Elements")]
    public TextMeshProUGUI instructionText;
    public GameObject initialTextObject;
    public GameObject backToMenuButton;

    [Header("Quest Objects")]
    public KeyController key; // Direct reference to the key

    [Header("Key Placement Settings")]
    [Tooltip("The maximum distance from the camera where the key can appear.")]
    public float spawnRadius = 2.0f;
    [Tooltip("How far in front of the camera the center of the spawn area should be.")]
    public float spawnDistance = 2.5f;

    [Header("Rune Puzzle")]
    public GameObject runePuzzleGroup;
    public List<RuneController> correctSequence;
    public Material correctMaterial;
    public Material defaultMaterial;

    [Header("Chest")]
    public ChestLidController lidController;

    // Private State Variables
    private Camera mainCamera;
    private enum GameState { FindKey, SolvePuzzle, QuestComplete }
    private GameState currentState;
    private int puzzleStep = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        mainCamera = Camera.main;
        currentState = GameState.FindKey;

        // --- INITIAL SCENE STATE (ALL HIDDEN) ---
        initialTextObject.SetActive(false);
        instructionText.gameObject.SetActive(false);
        runePuzzleGroup.SetActive(false);
        backToMenuButton.SetActive(false);
        key.gameObject.SetActive(false); // Key is also hidden initially

        // --- SETUP THE SCENE ---
        PlaceKeyInWorld(); // Randomly place the key

        // Now that the key is placed, show the initial UI and the key.
        initialTextObject.SetActive(true);
        key.gameObject.SetActive(true); 
    }

    void Update()


    {
        Debug.Log("GameManager Update is running! Current state: " + currentState);

        
        if (currentState == GameState.QuestComplete) return;

        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            HandleTap();
        }
    }

    void PlaceKeyInWorld()
    {
        Vector3 spawnCenter = mainCamera.transform.position + (mainCamera.transform.forward * spawnDistance);
        Vector3 randomOffset = Random.insideUnitSphere * spawnRadius;
        Vector3 finalPosition = spawnCenter + randomOffset;

        key.transform.position = finalPosition;
        key.transform.LookAt(mainCamera.transform);
    }

    void HandleTap()
    {
        Ray ray = mainCamera.ScreenPointToRay(Pointer.current.position.ReadValue());
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (currentState == GameState.FindKey)
            {
                if (hit.collider.gameObject == key.gameObject)
                {
                    OnKeyPickedUp();
                }
            }
            else if (currentState == GameState.SolvePuzzle)
            {
                RuneController rune = hit.collider.GetComponent<RuneController>();
                if (rune != null)
                {
                    OnRuneSelected(rune);
                }
            }
        }
    }

    void OnKeyPickedUp()
    {
        currentState = GameState.SolvePuzzle;
        key.PickUp(mainCamera);

        initialTextObject.SetActive(false);
        instructionText.gameObject.SetActive(true);
        instructionText.text = "The key reveals a magical lock! Solve the runes.";
        runePuzzleGroup.SetActive(true);
    }

    void OnRuneSelected(RuneController selectedRune)
    {
        if (selectedRune == correctSequence[puzzleStep])
        {
            selectedRune.GetComponent<Renderer>().material = correctMaterial;
            puzzleStep++;
            instructionText.text = $"Correct! {puzzleStep} of {correctSequence.Count} runes selected.";

            if (puzzleStep >= correctSequence.Count)
            {
                OnPuzzleSolved();
            }
        }
        else
        {
            instructionText.text = "Incorrect sequence. Try again!";
            puzzleStep = 0;
            foreach (var rune in correctSequence)
            {
                rune.GetComponent<Renderer>().material = defaultMaterial;
            }
        }
    }

    public void OnPuzzleSolved()
    {
        currentState = GameState.QuestComplete;
        instructionText.text = "Quest Complete!";

        lidController.OpenLid();
        Destroy(key.gameObject);
        runePuzzleGroup.SetActive(false);
        backToMenuButton.SetActive(true);
    }
}
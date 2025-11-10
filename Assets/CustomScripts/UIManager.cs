using Oculus.Interaction;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks; 
using System.Xml;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Rendering.Universal;





public class UIManager : MonoBehaviour
{
    // Optional Setting
    public bool random = true;

    // Data Logger Integration
    private DataLogger dataLogger = new DataLogger();

    // ExperimentManager
    private ExperimentManager expManager = new ExperimentManager();

    // The following three have to be of the same length
    public List<GameObject> RayInteractableObjects;
    //The actual rendering agent of the sprites
    private List<SpriteRenderer> Renderers = new List<SpriteRenderer>();
    private List<Sprite> CopyOfRenderers;
    private List<changeSprite> changeSpriteScripts = new List<changeSprite>();



    // Default Sprite
    public Sprite whiteSprite;
    public Sprite greenSprite;
    public Sprite redSprite;

    // Sprites
    public List<SpriteRenderer> TargetRenderers;
    private int numOfIconRenderers;
    private List<Sprite> Answers_Sprite;
    private List<int> Answers_IntValue;
    private Sprite CurrentTarget;
    private Dictionary<int, List<Sprite>> spriteSets = new Dictionary<int, List<Sprite>>();
    private List<string> ConditionSprites = new List<string>();
    private string currentSpriteSet;

    // Variable to flag system if an item is selected for Coroutine
    private bool isSelected = false;
    private bool TargetIsUpdated = false;
    private bool displayTargetCooldown = false;


    // Menu and ID input Related
    public TextMeshProUGUI output;
    public GameObject continueMenu;
    public GameObject continueButton;
    public Keypad3Input KeypadScript;

    private bool menuVisible = false;
    private bool targetsVisible = false;

    private bool IDReceivedFromUser = false;
    private bool isInitialized = false;

    private bool showingInstructions = false;

    // Script for the virtuality controller
    public VirtualityManager virtualityController;


    // For logging
    public long timeTrialStart;

    // Trigger Memory task
    // if block == 4
    // if block == 8
    // if block == 12
    // do memory task 
    // 


    void Start()
    {

        //Define the files used for each block
        ConditionSprites.Add("images/animals");
        ConditionSprites.Add("images/food");
        ConditionSprites.Add("images/music");
        ConditionSprites.Add("images/transportation");


        //Get the renderer and sprite of the current answer 
        numOfIconRenderers = RayInteractableObjects.Count;

        // Hide continueMenu if it is visible
        HideMenu();
    }


    /**
     * 
     * Main update loop 
     * 
     */
    private void Update()
    {
        // Wait until user inputs ID
        if (!IDReceivedFromUser) { return; }

        if (!isInitialized) { Initialize(); return; }

    }


    // Initialize the experiment
    private void Initialize()
    {
        isInitialized = true;

        // Initialize interactables
        InitializeInteractables();
        // Attach listeners to interactables
        AttachListenersToInteractables();

        ShowMainInstructions();

    }



    // Load the icon set and virtuality
    private void LoadCondition()
    {
        
        int nextIconSet = expManager.GetIconSetID();
        int nextVirtuality = expManager.GetVirtualityID();
       
        Debug.Log($" * * * in LoadCondition(): {expManager.GetConditionString()}");
        
        LoadSprites(GetSpritesFromFileName(nextIconSet));
        virtualityController.ChangeVirtuality(nextVirtuality);
        
    }




    // Given a directory, loads the sprite assets from that directory
    private void LoadSprites(string directory)
    {

        Sprite[] allSprites = Resources.LoadAll<Sprite>(directory);
        foreach (var sprite in allSprites)
        {
            // Match name pattern like "12_A"
            Match match = Regex.Match(sprite.name, @"(\d+)_([A-C])");

            if (!match.Success)
                continue;

            int id = int.Parse(match.Groups[1].Value);
            char type = match.Groups[2].Value[0];

            if (!spriteSets.ContainsKey(id))
            {
                spriteSets[id] = new List<Sprite>(new Sprite[3]); // index 0 = A, 1 = B, 2 = C
            }

            int index = type switch
            {
                'A' => 0,
                'B' => 1,
                'C' => 2,
                _ => -1
            };

            if (index >= 0)
                spriteSets[id][index] = sprite;
        }
    }



    private void InitializeInteractables()
    {
        // Collect renderers and rayInteractable scripts
        for (int i = 0; i < RayInteractableObjects.Count; i++)
        {
            Renderers.Add(RayInteractableObjects[i].GetComponentInChildren<SpriteRenderer>());
            changeSpriteScripts.Add(RayInteractableObjects[i].GetComponentInChildren<changeSprite>());
        }
    }

    private void AttachListenersToInteractables()
    {
        // Subscribe to the RayInteractables; basically listen to the rayinteractables
        for (int i = 0; i < changeSpriteScripts.Count; i++)
        {
            int index = i; // Capture loop index safely
            var interactable = changeSpriteScripts[i];
            interactable.OnVisualUpdated += () => OnVisualUpdated(index);
        }
    }

  


    /**
     * 
     * Menu box interactions
     * 
     */

    //method called from the id input script (externally)
    public void IDRecievedFromUser(int id)
    {
        expManager.SetupParticipant(id);
        IDReceivedFromUser = true;

    }


    private void HideMenu()
    {
        continueMenu.SetActive(false);
        menuVisible = false;
    }

    // Show menu
    private void ShowMenu() {
        HideTargets();
        
        continueMenu.SetActive(!continueMenu.activeSelf);
        menuVisible = true;
        
    }

    // Show this once we have finished the trial
    private void ShowFinishedTrial()
    {
        output.text = $"Trial: {expManager.Trial+1}/{expManager.GetNumberOfTrials()}";
        ShowMenu();
    }

    // Show this once we have finished the block
    private void ShowFinishedBlock()
    {
        showingInstructions = true;
        output.text = $"Finished Block: {expManager.Block + ExperimentManager.NUM_BLOCKS * expManager.Sequence}/{ExperimentManager.NUM_BLOCKS*ExperimentManager.NUM_SEQUENCES}\nYou may take a break, press continue when you are ready.";
        ShowMenu();
    }

    // Show this once we have finished the block
    private void ShowFinishedSequence()
    {
        showingInstructions = true;
        output.text = $"Finished Block: {expManager.Block + ExperimentManager.NUM_BLOCKS * (expManager.Sequence-1)}/{ExperimentManager.NUM_BLOCKS * ExperimentManager.NUM_SEQUENCES}\nYou may take a break, press continue when you are ready.";
        ShowMenu();
    }

    // Show this once we have finished the condition
    private void ShowFinishedCondition()
    {
        showingInstructions = true;
        output.text = $"Please remove the headset. Do not press continue until instructed to do so.";
        ShowMenu();
    }
 
    // Show this for the memory task
    private void ShowMemoryTask() {
        showingInstructions = true;
        output.text = $"Finished Block: {expManager.Block + ExperimentManager.NUM_BLOCKS*expManager.Sequence}/{ExperimentManager.NUM_BLOCKS * ExperimentManager.NUM_SEQUENCES}\nPlease select the target's previous location as accurately as possible.";
        ShowMenu();
    }

    // Show instructions
    private void ShowMainInstructions()
    {
        showingInstructions = true; 
        output.text = $"Beginning Condition: {expManager.ConditionIndex+1}. Please select the targets as quickly and accurately as possible.";
        ShowMenu();
    }



    // Continue button on menu
    public void Continue()
    {
        HideMenu();

        if (showingInstructions) {

            showingInstructions = false;

            if (expManager.IsFirstBlockOfCondition()) {

                StartNextCondition(); 

                Debug.Log("Starting condition");
                Debug.Log("ConditionIndex: " + expManager.ConditionIndex);
                Debug.Log("Block: " + expManager.Block);
                Debug.Log("Trial: " + expManager.Trial);
            
            }
            else if (expManager.IsFinishedCondition()) {
                Debug.Log("About to show main instructions: " + expManager.ConditionIndex);
                expManager.Sequence = 0;
                expManager.Block = 0;
                ShowMainInstructions();

            } else if (expManager.IsFinishedSequence()) {


                Debug.Log("About to show main instructions: " + expManager.ConditionIndex);
                expManager.Block = 0;
                StartNextBlock();

            } else if (expManager.IsFinishedBlock()) {
                
                StartNextBlock(); 

                Debug.Log("Start next block in showingInstructions");
                Debug.Log("ConditionIndex: " + expManager.ConditionIndex);
                Debug.Log("Sequence: " + expManager.Sequence);
                Debug.Log("Block: " + expManager.Block);
                Debug.Log("Trial: " + expManager.Trial);
            }
            return;
        }  


        expManager.Trial++;

        if (expManager.IsFinishedBlock())
        {
            // Load next block
            expManager.Block++;

            if (expManager.IsLastBlock())
            {
                expManager.IsMemoryTask = true;
                ShowMemoryTask();
            } 
            else 
            {
                expManager.IsMemoryTask = false;
                
                if (expManager.IsFinishedSequence())
                {
                    // Load next sequence
                    expManager.Sequence++;

                    if (expManager.IsFinishedCondition())
                    {
                        expManager.ConditionIndex++;
                        ShowFinishedCondition();

                    }
                    else
                    {
                        ShowFinishedSequence();
                    }
                }
                else {
                    ShowFinishedBlock();
                }
            }

            Debug.Log("FinishedBlock " + expManager.Block);

        }
        else 
        {

            StartNextTrial();
        }

        
    }


    // Start the next condition
    private void StartNextCondition()
    {

        // Load Condition
        LoadCondition();
        // Assign all the sprite renders a sprite
        RenderCondition();
      
        StartNextBlock();
    }


    // Start the next block
    private void StartNextBlock()
    {
        expManager.Trial = 0;

        expManager.SetupTargets();

        StartNextTrial();
    }


    private void StartNextTrial()
    {
        Debug.Log("IsMemoryTask " + expManager.IsMemoryTask);
        if (!expManager.IsMemoryTask) { UnhideTargets(); }

        int targetID = expManager.GetTargetIndex();
        CurrentTarget = GetSprite(targetID, 0);
        

        foreach (var renderer in TargetRenderers)
        {
            renderer.sprite = CurrentTarget;
        }
  
        TargetIsUpdated = true;

        // Time start of trial
        timeTrialStart = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
 
    }




    private void UpdateTarget()
    {
        int targetID = expManager.GetTargetIndex();
        CurrentTarget = GetSprite(targetID, 0);
        

        foreach (var renderer in TargetRenderers)
        {
            renderer.sprite = CurrentTarget;
        }
  
        TargetIsUpdated = true;
    }

  
    private void UpdateTargetsWithSprite(Sprite givenSprite)
    {
        foreach (var renderer in TargetRenderers)
        {
            renderer.sprite = givenSprite;
        }
    }

    private void ResetTarget()
    {
        foreach (var renderer in Renderers)
        {
            renderer.sprite = whiteSprite;
        }
        TargetIsUpdated = false;
    }



    private void HideTargets()
    {
        if (targetsVisible) {

            CopyOfRenderers = Renderers.Select(r => r.sprite).ToList();

            ResetTarget();
            targetsVisible = false;
       
        }

    }

    private void UnhideTargets()
    {
        if (!targetsVisible) {
            for (int i = 0; i < Renderers.Count; i++)
            {
                Renderers[i].sprite = CopyOfRenderers[i];
            }
            targetsVisible = true;
            
        }

    }
    

    private void RenderCondition()
    {

        for (int i = 0; i < numOfIconRenderers; i++)
        {
            Renderers[i].sprite = GetSprite(i, 0);
        }
        CopyOfRenderers = Renderers.Select(r => r.sprite).ToList();
        
    }


    private async void OnVisualUpdated(int index)
    {
        if (menuVisible) return;
        if (displayTargetCooldown) return;
        if (isSelected) return;

        long timeTrialEnd = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
 



        SpriteRenderer currRenderer = Renderers[index];
        
      
        string rendererSpriteName = GetID(currRenderer.sprite.name);
        string answerSpriteName = GetID(CurrentTarget.name);

        bool isCorrect = index == expManager.GetTargetIndex();
      

        TargetIsUpdated = false;



        // LOGGING BLOCK
        // Could def be cleaner
        Result result = new Result();
        result.Pid = expManager.Pid;

        result.Virtuality = expManager.GetVirtualityID();
        result.IconSet = expManager.GetIconSetID();
        result.Condition = expManager.GetConditionString();

        result.Sequence = expManager.Sequence;
        result.Block = expManager.Block;
        result.Trial = expManager.Trial;
        result.ObjectToSelect = expManager.GetTargetIndex();
        result.ObjectSelected = index;
        result.Correct = isCorrect;

        result.TimeStart = timeTrialStart;
        result.TimeEnd = timeTrialEnd;

        DateTime now = DateTime.Now;
        result.ReadableTimeStamp = now.ToString("yyyy-MM-dd HH:mm:ss");


        dataLogger.SaveResultsToCSV(result);




        if (isCorrect)
        {
            if (expManager.IsMemoryTask)
            {
                Sprite defaultSprite = whiteSprite;

                // Change to green
                currRenderer.sprite = greenSprite;
                isSelected = true;

                await ResetSpriteAfterDelayAsync(currRenderer, defaultSprite, 0.5f);
                // Update all targets to white before cooldown
                UpdateTargetsWithSprite(whiteSprite);

            }
            else
            {
                Sprite defaultSprite = GetSprite(int.Parse(rendererSpriteName), 0);

                // Change to green
                currRenderer.sprite = GetSprite(int.Parse(rendererSpriteName), 2);
                isSelected = true;

                await ResetSpriteAfterDelayAsync(currRenderer, defaultSprite, 0.5f);
                UpdateTargetsWithSprite(whiteSprite);
            }
        }
        else // Incorrect selection
        {
            if (expManager.IsMemoryTask)
            {
                Sprite defaultSprite = whiteSprite;

                // Change to red
                currRenderer.sprite = redSprite;
                isSelected = true;

                await ResetSpriteAfterDelayAsync(currRenderer, defaultSprite, 0.3f);
                UpdateTargetsWithSprite(whiteSprite);
            }
            else
            {
                Sprite defaultSprite = GetSprite(int.Parse(rendererSpriteName), 0);

                // Change to red
                currRenderer.sprite = GetSprite(int.Parse(rendererSpriteName), 1);
                isSelected = true;

                await ResetSpriteAfterDelayAsync(currRenderer, defaultSprite, 0.3f);
                UpdateTargetsWithSprite(whiteSprite);
            }
        }

        
        ShowFinishedTrial();

    }

    // 1. Run a function after a delay
    private async Task RunFunctionAfterAsync(Action functionToRun, float delaySeconds)
    {
        await Task.Delay((int)(delaySeconds * 1000));
        functionToRun?.Invoke();
    }



    // 3. Reset a sprite after a delay
    private async Task ResetSpriteAfterDelayAsync(SpriteRenderer spriteRenderer, Sprite originalSprite, float delay)
    {
        await Task.Delay((int)(delay * 1000));
        spriteRenderer.sprite = originalSprite;
        isSelected = false;
    }



    private IEnumerator RunFunctionAfter(Action functionToRun, float delaySeconds)
    {
        yield return new WaitForSeconds(delaySeconds);
        functionToRun?.Invoke();
    }

    private IEnumerator RunDisplayCooldown(float delay)
    {
        displayTargetCooldown = true;
        yield return new WaitForSeconds(delay);
        displayTargetCooldown = false;
    }

    private IEnumerator ResetSpriteAfterDelay(SpriteRenderer _spriteRenderer, Sprite originalSprite, float delay)
    {
        yield return new WaitForSeconds(delay);

        _spriteRenderer.sprite = originalSprite;

        isSelected = false;
    }



    private string GetSpritesFromFileName(int _iconCode)
    {
        int iconCode = _iconCode;
        // Default method to get a new set of icons after condition
        // Pops the sprites at the end of the list of blocks
        if (ConditionSprites.Count > 0)
        {
            // Gets the name of the next set of file (address)
            string conditionSpritesFileName = ConditionSprites[iconCode];
            return conditionSpritesFileName;
        }
        else
        {
            Debug.Log("No Sprite Set Left");
            return "NULL";
        }
    }

    // given a name like "1_B", returns 1
    private string GetID(string name)
    {
        string[] parts = name.Split('_');
        return parts[0];
    }

    // given a name like "1_B", returns B
    private string GetType(string name)
    {
        string[] parts = name.Split('_');
        return parts[1];
    }

    // Given the sprite ID and action id (0[default],1[red],2[green]), returns the right sprite
    private Sprite GetSprite(int id, int action)
    {
        if (spriteSets.TryGetValue(id, out var list))
        {
            Sprite mySprite = list[action];
            if (mySprite != null)
            {
                return mySprite;
            }
            else
            {
                return whiteSprite;
            }
        }
        else
        {
            return whiteSprite;
        }
    }


}
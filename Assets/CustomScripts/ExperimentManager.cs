using UnityEngine;
using System.Collections.Generic;


public class ExperimentManager
{
    // Constants
    public const int NUM_BLOCKS = 3;
    public const int NUM_SEQUENCES = 3;

    // Private fields
    private int block = 0;
    private int sequence = 0;
    private int conditionIndex = 0;
    private int trial = 0;
    
    private int pid;
    private List<(int, int)> conditionOrder;
    private List<int> currentTargets;


    private bool isMemoryTask = false;
    
    // 4x4 Latin Square

    // 4 Conditions:
    // +--------------+---------+-----------+
    // | Condition ID |  Walls  | Landmarks |
    // +--------------+---------+-----------+
    // |      0       | Real    | Real      |
    // |      1       | Real    | None      |
    // |      2       | Virtual | Virtual   |
    // |      3       | Virtual | None      |
    // +--------------+---------+-----------+

    // 4 Icon sets:
    // +-------------+-----------+
    // | Icon set ID | Icon set  |
    // +-------------+-----------+
    // |     0       | Animals   |
    // |     1       | Music     |
    // |     2       | Vehicles  |
    // |     3       | Food      |
    // +-------------+-----------+

    // Full counter balance.
    // (If we just do a multiple of 4, it's still balanced*)
    // +----+---------+---------+---------+---------+
    // | P# | Trial1  | Trial2  | Trial3  | Trial4  |
    // +----+---------+---------+---------+---------+
    // |  1 |   0,0   |   1,1   |   2,2   |   3,3   |
    // |  2 |   1,2   |   0,3   |   3,0   |   2,1   |
    // |  3 |   2,3   |   3,2   |   0,1   |   1,0   |
    // |  4 |   3,1   |   2,0   |   1,3   |   0,2   |
    // +----+---------+---------+---------+---------+
    // |  5 |   0,1   |   1,2   |   2,3   |   3,0   |
    // |  6 |   1,3   |   0,0   |   3,1   |   2,2   |
    // |  7 |   2,0   |   3,3   |   0,2   |   1,1   |
    // |  8 |   3,2   |   2,1   |   1,0   |   0,3   |
    // +----+---------+---------+---------+---------+
    // |  9 |   0,2   |   1,3   |   2,0   |   3,1   |
    // | 10 |   1,0   |   0,1   |   3,2   |   2,3   |
    // | 11 |   2,1   |   3,0   |   0,3   |   1,2   |
    // | 12 |   3,3   |   2,2   |   1,1   |   0,0   |
    // +----+---------+---------+---------+---------+
    // | 13 |   0,3   |   1,0   |   2,1   |   3,2   |
    // | 14 |   1,1   |   0,2   |   3,3   |   2,0   |
    // | 15 |   2,2   |   3,1   |   0,0   |   1,3   |
    // | 16 |   3,0   |   2,3   |   1,2   |   0,1   |
    // +----+---------+---------+---------+---------+


    // Master Latin Square for all condition orderings that we will use
    public static List<List<(int, int)>> CONDITION_ORDERINGS = new List<List<(int condition, int icon)>> 
    {
        new List<(int, int)> { (0, 0), (1, 1), (2, 2), (3, 3) }, // P1
        new List<(int, int)> { (1, 2), (0, 3), (3, 0), (2, 1) }, // P2
        new List<(int, int)> { (2, 3), (3, 2), (0, 1), (1, 0) }, // P3
        new List<(int, int)> { (3, 1), (2, 0), (1, 3), (0, 2) }, // P4
        new List<(int, int)> { (0, 1), (1, 2), (2, 3), (3, 0) }, // P5
        new List<(int, int)> { (1, 3), (0, 0), (3, 1), (2, 2) }, // P6
        new List<(int, int)> { (2, 0), (3, 3), (0, 2), (1, 1) }, // P7
        new List<(int, int)> { (3, 2), (2, 1), (1, 0), (0, 3) }, // P8
        new List<(int, int)> { (0, 2), (1, 3), (2, 0), (3, 1) }, // P9
        new List<(int, int)> { (1, 0), (0, 1), (3, 2), (2, 3) }, // P10
        new List<(int, int)> { (2, 1), (3, 0), (0, 3), (1, 2) }, // P11
        new List<(int, int)> { (3, 3), (2, 2), (1, 1), (0, 0) }, // P12
        new List<(int, int)> { (0, 3), (1, 0), (2, 1), (3, 2) }, // P13
        new List<(int, int)> { (1, 1), (0, 2), (3, 3), (2, 0) }, // P14
        new List<(int, int)> { (2, 2), (3, 1), (0, 0), (1, 3) }, // P15
        new List<(int, int)> { (3, 0), (2, 3), (1, 2), (0, 1) }, // P16
    };


    // // 5 targets that we will ask for in each trial
    public List<List<int>> targetsByCondition = new List<List<int>>
    {
        new List<int> { 0, 7, 13, 19, 6, 1, 11 },
        new List<int> { 2, 5, 14, 18, 16, 1, 11 },
        new List<int> { 3, 9, 10, 17, 6, 1, 11 },
        new List<int> { 4, 8, 12, 15, 16, 1, 11 }
    };

    // For testing
    //public List<List<int>> targetsByCondition = new List<List<int>>
    // {
    //        // new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19 }

    //     new List<int> { 0 },
    //     new List<int> { 0 },
    //     new List<int> { 0 },
    //     new List<int> { 0 }
    // };


    // 7 targets that we will ask for in memory trial



    public ExperimentManager() {}


    // Participant ID
    public int Pid
    {
        get { return pid; }
        private set { pid = value; } // only set internally
    }

    // Current block
    public int Block
    {
        get { return block; }
        set { block = value; }
    }

    // Current sequence
    public int Sequence
    {
        get { return sequence; }
        set { sequence = value; }
    }

    // Current trial number
    public int Trial
    {
        get { return trial; }
        set { trial = value; }
    }

    // Current condition index
    public int ConditionIndex
    {
        get { return conditionIndex; }
        set { conditionIndex = value; }
    }

    // Whether we are in a memory task
    public bool IsMemoryTask {
        get { return isMemoryTask; }
        set { isMemoryTask = value; }
    }


    // Setup participant’s condition order based on PID
    public void SetupParticipant(int mPid)
    {
        pid = mPid;
        SetupConditionOrdering(mPid);
        Shuffle(targetsByCondition);
    }

    // Setup condition ordering
    private void SetupConditionOrdering(int mPid)
    {
        // Get the specific condition ordering for this participant
        int latinSquareIndex = (mPid-1) % CONDITION_ORDERINGS.Count;
        conditionOrder =  CONDITION_ORDERINGS[latinSquareIndex];

    }

    // Helper method to get readable condition string for logging
    public string GetConditionString()
    {
        int virt = GetVirtualityID();
        int icon = GetIconSetID();

        string virtuality = virt switch { 0 => "Real-Real", 1 => "Real-None", 2 => "Virtual-Virtual", 3 => "Virtual-None", _ => "Unknown" };
        string icons = icon switch { 0 => "Animals", 1 => "Music", 2 => "Vehicles", 3 => "Food", _ => "Unknown" };
        return $"{virtuality}-{icons}";
    }

    // Returns A B C or D
    public int GetIconSetID()
    {
        return conditionOrder[conditionIndex].Item2;
    }

    // Returns 0, 1, 2 or 3
    public int GetVirtualityID()
    {
        return conditionOrder[conditionIndex].Item1;
    }

    // Get number of conditions
    public int GetNumberOfConditions() {
        return conditionOrder.Count;
    }

    // Check if finished block
    public bool IsFinishedBlock() {
        return trial == currentTargets.Count;
    }

    // Check if condition finished
    public bool IsFinishedCondition() {
        return sequence == NUM_SEQUENCES;
    }

    // Check if condition finished
    public bool IsFinishedSequence()
    {
        return block == NUM_BLOCKS;
    }

    // Check if this should be a memory task
    public bool IsLastBlock() {
        return (block%NUM_BLOCKS) == NUM_BLOCKS-1;
    }

    // Check if its the first block and condition
    public bool IsFirstBlockOfCondition() {
        return sequence == 0 && block == 0;
    }

    // Setup targets for this block
    public void SetupTargets() {
        currentTargets = targetsByCondition[ConditionIndex];
        Shuffle(currentTargets);
    }

    // Get next target
    public int GetTargetIndex() {
        return currentTargets[trial];
    }

    // Get number of trials 
    public int GetNumberOfTrials() {
        return currentTargets.Count;
    }

    // Fisher-Yates shuffle algorithm from ChatGPT
    private void Shuffle<T>(List<T> list)
    {
        System.Random rng = new System.Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            (list[n], list[k]) = (list[k], list[n]);
        }
    }

}

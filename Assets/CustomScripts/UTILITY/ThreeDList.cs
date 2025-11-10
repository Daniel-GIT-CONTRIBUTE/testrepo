using System;
using System.Collections.Generic;
using System.Diagnostics;


public class AnswerManager
{
    
    public List<Condition> Conditions { get; private set; } = new List<Condition>();    
    private int _conditions;
    private int _blocksPerCondition;
    private int _answerPerBlock;
    private int _numOfTargets;

    public AnswerManager(int conditions, int blocksPerCondition, int answersPerBlock, int numOfTargets)
    {
        _conditions = conditions;
        _blocksPerCondition = blocksPerCondition;
        _answerPerBlock = answersPerBlock;
        _numOfTargets = numOfTargets;

        for (int i = 0; i < conditions; i++)
        {
            Conditions.Add(new Condition(blocksPerCondition, answersPerBlock, numOfTargets));
        }
    }

    public int GetAnswer(int condition, int block, int index)
    {
        return Conditions[condition].Blocks[block].Answers[index].Value;
    }

    public void SetAnswer(int condition, int block, int index, int value)
    {
        Conditions[condition].Blocks[block].Answers[index].Value = value;
    }

    public int GetUserAnswer(int condition, int block, int index)
    {
        return Conditions[condition].Blocks[block].UserAnswers[index].Value;
    }

    public void SetUserAnswer(int condition, int block, int index, int value)
    {
        Conditions[condition].Blocks[block].UserAnswers[index].Value = value;
    }

    public int GetAnswerLocation(int condition, int block, int iconIndex)
    {
        return Conditions[condition].Blocks[block].AnswerLocations[iconIndex].Value;
    }

    public void SetAnswerLocation(int condition, int block, int iconIndex, int rendererLocation)
    {
        Conditions[condition].Blocks[block].AnswerLocations[iconIndex].Value = rendererLocation;
    }


    public int CountAnswersPerBlock() { return _answerPerBlock; }
    public int CountBlocksPerCondition() { return _blocksPerCondition; }
    public int CountConditions() { return _conditions; }

    public void PrintAllAnswers()
    {
        for (int conditionIndex = 0; conditionIndex < _conditions; conditionIndex++)
        {
            var condition = Conditions[conditionIndex];

            for (int blockIndex = 0; blockIndex < _blocksPerCondition; blockIndex++)
            {
                var block = condition.Blocks[blockIndex];

                for (int answerIndex = 0; answerIndex < _answerPerBlock; answerIndex++)
                {
                    var answer = block.Answers[answerIndex];
                    Console.WriteLine($"Condition {conditionIndex}, Block {blockIndex}, Answer {answerIndex}: {answer.Value}");
                }
            }
        }
    }

}


public class Answer
{
    public int Value { get; set; }

    public Answer(int value)
    {
        Value = value;
    }
}

public class UserAnswer
{
    public int Value { get; set; }

    public UserAnswer(int value)
    {
        Value = value;
    }
}


public class AnswerLocation
{
    public int Value { get; set; }

    public AnswerLocation(int value)
    {
        Value = value;
    }
}

public class Block
{
    public List<Answer> Answers { get; private set; } = new List<Answer>();
    public List<UserAnswer> UserAnswers { get; private set; } = new List<UserAnswer>();

    public List<AnswerLocation> AnswerLocations { get; private set; } = new List<AnswerLocation>();


    public Block(int answersPerBlock, int numOfTargets)
    {
        for (int i = 0; i < answersPerBlock; i++)
        {
            Answers.Add(new Answer(-1));
            UserAnswers.Add(new UserAnswer(-1));
        }

        for (int i = 0; i < numOfTargets; i++)
        {
            AnswerLocations.Add(new AnswerLocation(-1));
        }
    }


}

public class Condition
{
    public List<Block> Blocks { get; private set; } = new List<Block>();

    public Condition(int blocksPerCondition, int answersPerBlock, int numOfTargets)
    {

        for (int i = 0; i < blocksPerCondition; i++)
        {
            Blocks.Add(new Block(answersPerBlock, numOfTargets));
        }
    }
}

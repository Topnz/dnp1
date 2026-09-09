namespace Ex17GameQuestLogic;

public class Logic
{
    private bool knightIsAwake;
    private bool archerIsAwake;
    private bool prisonerIsAwake;
    private bool dogIsPresent;

    public bool CanFastAttack(bool knightIsAwake)
    {
        return !knightIsAwake;
    }

    public bool CanSpy(bool knightIsAwake, bool archerIsAwake)
    {
        return knightIsAwake || archerIsAwake;
    }

    public bool CanSignal(bool prisonerIsAwake, bool archerIsAwake)
    {
        return prisonerIsAwake && !archerIsAwake;
    }

    public bool CanFree(bool prisonerIsAwake, bool knightIsAwake,
        bool archerIsAwake, bool dogIsPresent)
    {
        return (prisonerIsAwake && !knightIsAwake && !archerIsAwake) ||
               (!archerIsAwake && dogIsPresent);
    }
}
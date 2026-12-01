namespace UrbanClash.Managers
{
    public enum TurnState
    {
        MainMenu,
        CharacterSelectP1,
        CharacterSelectP2,
        MatchupPreview,
        InitiativeRoll,
        Player1Attack,    // P1 rolls and drafts Attack dice
        Player2Defense,   // P2 rolls and drafts Defense dice
        CombatResolveP1,  // Resolution of P1 attack onto P2
        Player2Attack,    // P2 rolls and drafts Attack dice
        Player1Defense,   // P1 rolls and drafts Defense dice
        CombatResolveP2,  // Resolution of P2 attack onto P1
        GameOver          // Win state
    }
}

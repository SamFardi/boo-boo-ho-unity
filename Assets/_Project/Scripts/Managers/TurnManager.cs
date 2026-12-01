using System;
using UnityEngine;

namespace UrbanClash.Managers
{
    public class TurnManager : MonoBehaviour
    {
        [SerializeField] private TurnState currentState = TurnState.MainMenu;
        [SerializeField] private int roundNumber = 1;
        [SerializeField] private int initiativeWinner = 1; // 1 for P1, 2 for P2

        public TurnState CurrentState => currentState;
        public int RoundNumber => roundNumber;
        public int InitiativeWinner => initiativeWinner;

        public event Action<TurnState, int> OnStateChanged;

        public void GoToMainMenu()
        {
            SetState(TurnState.MainMenu);
        }

        public void StartCharacterSelect()
        {
            SetState(TurnState.CharacterSelectP1);
        }

        public void AdvanceAfterP1Selected()
        {
            SetState(TurnState.CharacterSelectP2);
        }

        public void AdvanceAfterP2Selected()
        {
            SetState(TurnState.MatchupPreview);
        }

        public void StartInitiativeRoll()
        {
            SetState(TurnState.InitiativeRoll);
        }

        /// <summary>
        /// Evaluates 1 D6 roll for each player.
        /// Returns true if someone won (no tie), false if tie (need reroll).
        /// </summary>
        public bool ResolveInitiative(int p1Roll, int p2Roll)
        {
            if (p1Roll == p2Roll)
            {
                return false; // Tie, reroll required
            }

            initiativeWinner = (p1Roll > p2Roll) ? 1 : 2;
            return true;
        }

        public void StartCombatAfterInitiative()
        {
            roundNumber = 1;
            if (initiativeWinner == 1)
            {
                SetState(TurnState.Player1Attack);
            }
            else
            {
                SetState(TurnState.Player2Attack);
            }
        }

        public void SetState(TurnState newState)
        {
            currentState = newState;
            Debug.Log($"[TurnManager] State changed to: {currentState} (Round {roundNumber})");
            OnStateChanged?.Invoke(currentState, roundNumber);
        }

        public void AdvanceAfterPlayer1Attack()
        {
            SetState(TurnState.Player2Defense);
        }

        public void AdvanceAfterPlayer2Defense()
        {
            SetState(TurnState.CombatResolveP1);
        }

        public void AdvanceAfterCombatResolveP1(bool p2IsAlive)
        {
            if (!p2IsAlive)
            {
                SetState(TurnState.GameOver);
            }
            else if (initiativeWinner == 1)
            {
                // P1 attacked first in this round. Now P2 attacks!
                SetState(TurnState.Player2Attack);
            }
            else
            {
                // P2 was first attacker in this round; P1 was second. Round completed!
                roundNumber++;
                SetState(TurnState.Player2Attack);
            }
        }

        public void AdvanceAfterPlayer2Attack()
        {
            SetState(TurnState.Player1Defense);
        }

        public void AdvanceAfterPlayer1Defense()
        {
            SetState(TurnState.CombatResolveP2);
        }

        public void AdvanceAfterCombatResolveP2(bool p1IsAlive)
        {
            if (!p1IsAlive)
            {
                SetState(TurnState.GameOver);
            }
            else if (initiativeWinner == 2)
            {
                // P2 attacked first in this round. Now P1 attacks!
                SetState(TurnState.Player1Attack);
            }
            else
            {
                // P1 was first attacker in this round; P2 was second. Round completed!
                roundNumber++;
                SetState(TurnState.Player1Attack);
            }
        }

        public bool IsPlayer1Active()
        {
            return currentState == TurnState.CharacterSelectP1
                || currentState == TurnState.Player1Attack
                || currentState == TurnState.Player1Defense;
        }

        public bool IsPlayer2Active()
        {
            return currentState == TurnState.CharacterSelectP2
                || currentState == TurnState.Player2Attack
                || currentState == TurnState.Player2Defense;
        }

        public bool IsAttackingPhase()
        {
            return currentState == TurnState.Player1Attack || currentState == TurnState.Player2Attack;
        }

        public bool IsDefendingPhase()
        {
            return currentState == TurnState.Player1Defense || currentState == TurnState.Player2Defense;
        }

        public bool IsCombatPhase()
        {
            return IsAttackingPhase() || IsDefendingPhase();
        }
    }
}

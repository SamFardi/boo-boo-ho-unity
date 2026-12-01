using NUnit.Framework;
using UnityEngine;
using UrbanClash.Managers;
using UrbanClash.Models;

namespace UrbanClash.Tests
{
    [TestFixture]
    public class UrbanClashCoreTests
    {
        [Test]
        public void T01_KarbooStats_RollCountAndQuota_MatchSpecification()
        {
            var karboo = ScriptableObject.CreateInstance<CharacterData>();
            karboo.characterName = "Karboo";
            karboo.maxHp = 13;
            karboo.attackStat = 3;
            karboo.defenseStat = 3;

            // Attack: Roll 3+3=6, Draft 3
            Assert.AreEqual(6, karboo.GetRollCount(isAttacking: true));
            Assert.AreEqual(3, karboo.GetDraftQuota(isAttacking: true));

            // Defense: Roll 3+3=6, Draft 3
            Assert.AreEqual(6, karboo.GetRollCount(isAttacking: false));
            Assert.AreEqual(3, karboo.GetDraftQuota(isAttacking: false));
        }

        [Test]
        public void T02_ThorbooStats_RollCountAndQuota_MatchSpecification()
        {
            var thorboo = ScriptableObject.CreateInstance<CharacterData>();
            thorboo.characterName = "Thorboo";
            thorboo.maxHp = 12;
            thorboo.attackStat = 4;
            thorboo.defenseStat = 1;

            // Attack: Roll 6, Draft 3
            Assert.AreEqual(6, thorboo.GetRollCount(isAttacking: true));
            Assert.AreEqual(3, thorboo.GetDraftQuota(isAttacking: true));

            // Defense: Roll 6, Draft 3
            Assert.AreEqual(6, thorboo.GetRollCount(isAttacking: false));
            Assert.AreEqual(3, thorboo.GetDraftQuota(isAttacking: false));
        }

        [Test]
        public void T03_DamageFormula_CalculationAccuracy()
        {
            // Damage = max(0, Attack - Defense)
            int atk1 = 14;
            int def1 = 5;
            int damage1 = Mathf.Max(0, atk1 - def1);
            Assert.AreEqual(9, damage1);

            int atk2 = 4;
            int def2 = 9;
            int damage2 = Mathf.Max(0, atk2 - def2);
            Assert.AreEqual(0, damage2);

            int atk3 = 6;
            int def3 = 6;
            int damage3 = Mathf.Max(0, atk3 - def3);
            Assert.AreEqual(0, damage3);
        }

        [Test]
        public void T04_PlayerHp_DeductionAndFloor()
        {
            var data = ScriptableObject.CreateInstance<CharacterData>();
            data.maxHp = 10;

            var player = new PlayerState();
            player.Initialize("Player 1", data);

            Assert.AreEqual(10, player.currentHp);
            Assert.IsTrue(player.IsAlive);

            player.TakeDamage(4);
            Assert.AreEqual(6, player.currentHp);
            Assert.IsTrue(player.IsAlive);

            // Overkill damage should clamp to 0
            player.TakeDamage(10);
            Assert.AreEqual(0, player.currentHp);
            Assert.IsFalse(player.IsAlive);
        }

        [Test]
        public void T05_TurnManager_AlternatingStateTransitions()
        {
            var go = new GameObject("TestTurnManager");
            var turnMgr = go.AddComponent<TurnManager>();

            Assert.IsFalse(turnMgr.ResolveInitiative(3, 3));
            Assert.IsTrue(turnMgr.ResolveInitiative(6, 1));
            turnMgr.StartCombatAfterInitiative();
            Assert.AreEqual(TurnState.Player1Attack, turnMgr.CurrentState);
            Assert.AreEqual(1, turnMgr.RoundNumber);

            turnMgr.AdvanceAfterPlayer1Attack();
            Assert.AreEqual(TurnState.Player2Defense, turnMgr.CurrentState);

            turnMgr.AdvanceAfterPlayer2Defense();
            Assert.AreEqual(TurnState.CombatResolveP1, turnMgr.CurrentState);

            // Both survive -> P2 gets to attack
            turnMgr.AdvanceAfterCombatResolveP1(p2IsAlive: true);
            Assert.AreEqual(TurnState.Player2Attack, turnMgr.CurrentState);

            turnMgr.AdvanceAfterPlayer2Attack();
            Assert.AreEqual(TurnState.Player1Defense, turnMgr.CurrentState);

            turnMgr.AdvanceAfterPlayer1Defense();
            Assert.AreEqual(TurnState.CombatResolveP2, turnMgr.CurrentState);

            // Both survive -> Next Round, P1 attacks again
            turnMgr.AdvanceAfterCombatResolveP2(p1IsAlive: true);
            Assert.AreEqual(TurnState.Player1Attack, turnMgr.CurrentState);
            Assert.AreEqual(2, turnMgr.RoundNumber);

            // If a player dies -> Game Over
            turnMgr.AdvanceAfterPlayer1Attack();
            turnMgr.AdvanceAfterPlayer2Defense();
            turnMgr.AdvanceAfterCombatResolveP1(p2IsAlive: false);
            Assert.AreEqual(TurnState.GameOver, turnMgr.CurrentState);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void T06_PassivesAndRerollCharges()
        {
            var data = ScriptableObject.CreateInstance<CharacterData>();
            try
            {
                int[] pair = { 4, 4, 4 };
                Assert.AreEqual(1, data.CalculatePassiveBonus(pair, false, false));
                data.characterType = CharacterType.Thorboo;
                Assert.AreEqual(2, data.CalculatePassiveBonus(pair, true, false));
                Assert.AreEqual(0, data.CalculatePassiveBonus(pair, false, false));
                data.characterType = CharacterType.Anuboo;
                var player = new PlayerState();
                player.Initialize("Anuboo", data);
                Assert.IsFalse(player.CanUseTimbangNasib(false));
                Assert.IsTrue(player.CanUseTimbangNasib(true));
                player.UseTimbangNasib();
                Assert.AreEqual(2, data.CalculatePassiveBonus(pair, false, player.timbangNasibUsedInCurrentPhase));
                Assert.IsFalse(player.CanUseTimbangNasib(true));
                player.ResetPhaseSkillFlag();
                Assert.IsTrue(player.CanUseTimbangNasib(true));
                player.UseTimbangNasib();
                player.ResetPhaseSkillFlag();
                Assert.IsFalse(player.CanUseTimbangNasib(true));
                player.ResetState();
                Assert.AreEqual(2, player.timbangNasibCharges);
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }

        [UnityEditor.MenuItem("UrbanClash/Run Core Tests")]
        public static void RunAllTestsManual()
        {
            var suite = new UrbanClashCoreTests();
            try
            {
                suite.T01_KarbooStats_RollCountAndQuota_MatchSpecification();
                Debug.Log("PASS: T01 - Karboo Stats, Roll Count & Quota");

                suite.T02_ThorbooStats_RollCountAndQuota_MatchSpecification();
                Debug.Log("PASS: T02 - Thorboo Stats, Roll Count & Quota");

                suite.T03_DamageFormula_CalculationAccuracy();
                Debug.Log("PASS: T03 - Damage Formula Accuracy");

                suite.T04_PlayerHp_DeductionAndFloor();
                Debug.Log("PASS: T04 - Player HP Deduction & Floor");

                suite.T05_TurnManager_AlternatingStateTransitions();
                Debug.Log("PASS: T05 - Turn Manager Alternating State Machine");

                suite.T06_PassivesAndRerollCharges();
                Debug.Log("=== ALL BOO BOO HO CORE TESTS PASSED (6/6) ===");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"TEST FAILED: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }
    }
}

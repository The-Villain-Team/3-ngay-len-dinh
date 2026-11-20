using System.Text.RegularExpressions;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>P1-26 condition evaluator: AND/OR/NOT, precedence, parentheses, errors and the GDD §9.2 Ending 2 condition.</summary>
    public sealed class ConditionEvaluatorTests
    {
        private StoryState _state;
        private ConditionEvaluator _evaluator;

        [SetUp]
        public void SetUp()
        {
            _state = new StoryState();
            _evaluator = new ConditionEvaluator(_state);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void EmptyCondition_IsTrue(string condition)
        {
            Assert.That(_evaluator.Evaluate(condition), Is.True);
        }

        [Test]
        public void SingleFlag_FollowsItsValue()
        {
            Assert.That(_evaluator.Evaluate("D1_BAO_WATCH_FOUND"), Is.False);
            _state.Set(StoryFlags.BaoWatchFound, true);
            Assert.That(_evaluator.Evaluate("D1_BAO_WATCH_FOUND"), Is.True);
        }

        [TestCase(false, false, false)]
        [TestCase(true, false, false)]
        [TestCase(false, true, false)]
        [TestCase(true, true, true)]
        public void And_TruthTable(bool a, bool b, bool expected)
        {
            _state.Set(StoryFlags.BaoWatchFound, a);
            _state.Set(StoryFlags.BaoSeatRefused, b);

            Assert.That(_evaluator.Evaluate("D1_BAO_WATCH_FOUND && D1_BAO_SEAT_REFUSED"), Is.EqualTo(expected));
        }

        [TestCase(false, false, false)]
        [TestCase(true, false, true)]
        [TestCase(false, true, true)]
        [TestCase(true, true, true)]
        public void Or_TruthTable(bool a, bool b, bool expected)
        {
            _state.Set(StoryFlags.BaoWatchFound, a);
            _state.Set(StoryFlags.BaoSeatRefused, b);

            Assert.That(_evaluator.Evaluate("D1_BAO_WATCH_FOUND || D1_BAO_SEAT_REFUSED"), Is.EqualTo(expected));
        }

        [Test]
        public void Not_InvertsAndCanBeNested()
        {
            Assert.That(_evaluator.Evaluate("!D1_BAO_EXPOSED"), Is.True);
            Assert.That(_evaluator.Evaluate("!!D1_BAO_EXPOSED"), Is.False);
            _state.Set(StoryFlags.BaoExposed, true);
            Assert.That(_evaluator.Evaluate("! D1_BAO_EXPOSED"), Is.False);
        }

        [Test]
        public void Precedence_IsNotThenAndThenOr()
        {
            _state.Set(StoryFlags.BaoSeatGiven, true);

            // true || (false && false) = true; (true || false) && false would be false.
            Assert.That(_evaluator.Evaluate("D1_BAO_SEAT_GIVEN || D1_BAO_EXPOSED && D1_BAO_WATCH_FOUND"), Is.True);
            Assert.That(_evaluator.Evaluate("(D1_BAO_SEAT_GIVEN || D1_BAO_EXPOSED) && D1_BAO_WATCH_FOUND"), Is.False);

            // !a && b means (!a) && b.
            Assert.That(_evaluator.Evaluate("!D1_BAO_SEAT_GIVEN && D1_BAO_SEAT_GIVEN"), Is.False);
            Assert.That(_evaluator.Evaluate("!(D1_BAO_EXPOSED && D1_BAO_SEAT_GIVEN)"), Is.True);
        }

        [Test]
        public void Expose_Condition_FromTheSource()
        {
            // Expose is available only after the watch was found (DL-117).
            const string condition = "D1_BAO_WATCH_FOUND && !D1_BAO_EXPOSED";
            Assert.That(_evaluator.Evaluate(condition), Is.False);

            _state.Set(StoryFlags.BaoWatchFound, true);
            Assert.That(_evaluator.Evaluate(condition), Is.True);

            _state.Set(StoryFlags.BaoExposed, true);
            Assert.That(_evaluator.Evaluate(condition), Is.False);
        }

        [Test]
        public void Ending2_Condition_FromGdd92()
        {
            const string condition = "!D1_KHANH_PROPOSAL_ENDING && (D1_KHANH_STORY_DISCOVERED || D1_GF_STORY_DISCOVERED)";

            // Neither side discovered: no Ending 2.
            Assert.That(_evaluator.Evaluate(condition), Is.False);

            // One side discovered (through a composite flag).
            _state.Set(StoryFlags.GfBreakupIntent, true);
            Assert.That(_evaluator.Evaluate(condition), Is.True);

            // Ending 1 already triggered: never both.
            _state.Set(StoryFlags.KhanhProposalEnding, true);
            Assert.That(_evaluator.Evaluate(condition), Is.False);
        }

        [TestCase("D1_BAO_EXPOSED &&", TestName = "Syntax_MissingOperand")]
        [TestCase("(D1_BAO_EXPOSED", TestName = "Syntax_MissingParenthesis")]
        [TestCase("D1_BAO_EXPOSED D1_BAO_SEAT_GIVEN", TestName = "Syntax_MissingOperator")]
        [TestCase("D1_BAO_EXPOSED & D1_BAO_SEAT_GIVEN", TestName = "Syntax_SingleAmpersand")]
        [TestCase("D1_BAO_EXPOSED AND D1_BAO_SEAT_GIVEN", TestName = "Syntax_WordOperator")]
        public void InvalidSyntax_IsFalse_AndLogged(string condition)
        {
            LogAssert.Expect(LogType.Error, new Regex(@"\[ConditionEvaluator\] Invalid condition"));

            Assert.That(_evaluator.Evaluate(condition), Is.False);
            Assert.That(_evaluator.TryValidate(condition, out string error), Is.False);
            Assert.That(error, Does.StartWith("Invalid condition"));
        }

        [Test]
        public void UnknownFlag_IsFalse_AndLogged_EvenWhenNegated()
        {
            LogAssert.Expect(LogType.Error, new Regex(@"Unknown Story Flag 'D1_GF_IN_OTHER_CAR'"));

            Assert.That(_evaluator.Evaluate("!D1_GF_IN_OTHER_CAR"), Is.False);
        }

        [Test]
        public void TryValidate_AcceptsValidConditions_WithoutLogging()
        {
            Assert.That(_evaluator.TryValidate("D1_KHANH_CONNECTED || !D1_KHANH_OPEN_ENDING", out string error), Is.True);
            Assert.That(error, Is.Null);
            Assert.That(_evaluator.TryValidate(string.Empty, out _), Is.True);
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void RepeatedEvaluation_UsesCurrentFlagValues()
        {
            const string condition = "D1_KHANH_CONNECTED";
            Assert.That(_evaluator.Evaluate(condition), Is.False);

            _state.Set(StoryFlags.KhanhConnected, true);
            Assert.That(_evaluator.Evaluate(condition), Is.True);
        }
    }
}

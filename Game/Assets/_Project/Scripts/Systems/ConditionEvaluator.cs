using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// AND/OR/NOT condition evaluator over Story Flags (P1-26). Plain C# class; see <see cref="IConditionEvaluator"/>.
    /// <para>Syntax (PROPOSED, SHARED_INTERFACES §6):</para>
    /// <list type="bullet">
    /// <item>Operands: approved Story Flag IDs, e.g. <c>D1_BAO_WATCH_FOUND</c> (letters, digits, underscore).</item>
    /// <item>Operators: <c>!</c> (NOT), <c>&amp;&amp;</c> (AND), <c>||</c> (OR); precedence NOT &gt; AND &gt; OR; parentheses group.</item>
    /// <item>An empty or whitespace condition is true.</item>
    /// <item>A syntax error or an unknown flag ID makes the whole condition false and logs an error.</item>
    /// </list>
    /// Example (GDD §9.2, Ending 2): <c>!D1_KHANH_PROPOSAL_ENDING &amp;&amp; (D1_KHANH_STORY_DISCOVERED || D1_GF_STORY_DISCOVERED)</c>.
    /// Parsed conditions are cached per string.
    /// </summary>
    public sealed class ConditionEvaluator : IConditionEvaluator
    {
        private readonly IStoryState _storyState;
        private readonly Dictionary<string, ParseResult> _cache = new Dictionary<string, ParseResult>(StringComparer.Ordinal);

        public ConditionEvaluator(IStoryState storyState)
        {
            _storyState = storyState ?? throw new ArgumentNullException(nameof(storyState));
        }

        public bool Evaluate(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition))
            {
                return true;
            }

            if (!TryValidate(condition, out string error))
            {
                Debug.LogError($"[ConditionEvaluator] {error} Condition: \"{condition}\". Treated as false.");
                return false;
            }

            return GetParsed(condition).Root.Evaluate(_storyState);
        }

        /// <summary>
        /// Checks syntax and flag IDs without evaluating or logging. Intended for data loaders/validators (P1-24),
        /// so that typos are found when the data is loaded.
        /// </summary>
        public bool TryValidate(string condition, out string error)
        {
            if (string.IsNullOrWhiteSpace(condition))
            {
                error = null;
                return true;
            }

            ParseResult parsed = GetParsed(condition);
            if (parsed.Error != null)
            {
                error = parsed.Error;
                return false;
            }

            foreach (StoryFlagId flag in parsed.Flags)
            {
                if (!_storyState.IsKnown(flag))
                {
                    error = $"Unknown Story Flag '{flag}'.";
                    return false;
                }
            }

            error = null;
            return true;
        }

        private ParseResult GetParsed(string condition)
        {
            if (!_cache.TryGetValue(condition, out ParseResult parsed))
            {
                parsed = Parser.Parse(condition);
                _cache.Add(condition, parsed);
            }

            return parsed;
        }

        private sealed class ParseResult
        {
            public Node Root;
            public List<StoryFlagId> Flags;
            public string Error;
        }

        private abstract class Node
        {
            public abstract bool Evaluate(IStoryState state);
        }

        private sealed class FlagNode : Node
        {
            private readonly StoryFlagId _flag;

            public FlagNode(StoryFlagId flag) => _flag = flag;

            public override bool Evaluate(IStoryState state) => state.Get(_flag);
        }

        private sealed class NotNode : Node
        {
            private readonly Node _operand;

            public NotNode(Node operand) => _operand = operand;

            public override bool Evaluate(IStoryState state) => !_operand.Evaluate(state);
        }

        private sealed class BinaryNode : Node
        {
            private readonly Node _left;
            private readonly Node _right;
            private readonly bool _isAnd;

            public BinaryNode(Node left, Node right, bool isAnd)
            {
                _left = left;
                _right = right;
                _isAnd = isAnd;
            }

            public override bool Evaluate(IStoryState state) =>
                _isAnd ? _left.Evaluate(state) && _right.Evaluate(state) : _left.Evaluate(state) || _right.Evaluate(state);
        }

        // Recursive descent: or := and ('||' and)* ; and := unary ('&&' unary)* ; unary := '!' unary | primary ;
        // primary := FLAG | '(' or ')'
        private sealed class Parser
        {
            private readonly string _text;
            private readonly List<StoryFlagId> _flags = new List<StoryFlagId>();
            private int _position;

            private Parser(string text) => _text = text;

            public static ParseResult Parse(string text)
            {
                var parser = new Parser(text);
                try
                {
                    Node root = parser.ParseOr();
                    parser.SkipWhitespace();
                    if (parser._position < text.Length)
                    {
                        throw new FormatException($"Unexpected '{text[parser._position]}' at position {parser._position}.");
                    }

                    return new ParseResult { Root = root, Flags = parser._flags };
                }
                catch (FormatException exception)
                {
                    return new ParseResult { Error = "Invalid condition: " + exception.Message };
                }
            }

            private Node ParseOr()
            {
                Node left = ParseAnd();
                while (TryConsume("||"))
                {
                    left = new BinaryNode(left, ParseAnd(), isAnd: false);
                }

                return left;
            }

            private Node ParseAnd()
            {
                Node left = ParseUnary();
                while (TryConsume("&&"))
                {
                    left = new BinaryNode(left, ParseUnary(), isAnd: true);
                }

                return left;
            }

            private Node ParseUnary()
            {
                if (TryConsume("!"))
                {
                    return new NotNode(ParseUnary());
                }

                return ParsePrimary();
            }

            private Node ParsePrimary()
            {
                SkipWhitespace();
                if (TryConsume("("))
                {
                    Node inner = ParseOr();
                    if (!TryConsume(")"))
                    {
                        throw new FormatException($"Missing ')' at position {_position}.");
                    }

                    return inner;
                }

                int start = _position;
                while (_position < _text.Length && IsIdentifierChar(_text[_position]))
                {
                    _position++;
                }

                if (_position == start)
                {
                    string found = _position < _text.Length ? $"'{_text[_position]}'" : "end of text";
                    throw new FormatException($"Expected a flag ID or '(' at position {_position}, found {found}.");
                }

                var flag = new StoryFlagId(_text.Substring(start, _position - start));
                _flags.Add(flag);
                return new FlagNode(flag);
            }

            private bool TryConsume(string token)
            {
                SkipWhitespace();
                if (string.CompareOrdinal(_text, _position, token, 0, token.Length) == 0)
                {
                    _position += token.Length;
                    return true;
                }

                return false;
            }

            private void SkipWhitespace()
            {
                while (_position < _text.Length && char.IsWhiteSpace(_text[_position]))
                {
                    _position++;
                }
            }

            private static bool IsIdentifierChar(char c) =>
                (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_';
        }
    }
}

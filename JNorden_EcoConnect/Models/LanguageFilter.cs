using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace JNorden_EcoConnect.Models

{
    public static class LanguageFilter
    {
        private static readonly List<string> BlockedWords = new List<string>
        {
            // General insults / abusive language
            "idiot",
            "stupid",
            "moron",
            "dumb",
            "loser",
            "trash",
            "pathetic",
            "worthless",
            "useless",
            "clown",
            "fool",
            "jerk",
            "creep",
            "weirdo",

            // Offensive / aggressive language
            "hate",
            "hated",
            "hateful",
            "offensive",
            "disgusting",
            "vile",
            "nasty",
            "gross",
            "annoying",
            "shut up",

            // Mild profanity
            "damn",
            "hell",
            "crap",
            "bloody",
            "piss",
            "pissed",

            // Stronger profanity
            "bastard",
            "asshole",
            "arsehole",
            "bullshit",
            "shit",
            "shitty",
            "fuck",
            "fucking",
            "fucked",
            "fucker",
            "bitch",
            "slut",
            "whore",

            // Threatening or harmful language
            "threat",
            "threaten",
            "attack",
            "hurt",
            "harm",
            "destroy",
            "violence",
            "violent",
            "die",
            "kill",
            "murder",

           
        };

        private static readonly List<string> BlockedPhrases = new List<string>
        {
            "kill yourself",
            "go die",
            "i hate you",
            "you are worthless",
            "you are useless",
            "nobody likes you",
            "shut up",
            "get lost",
            "go away",
            "you are stupid",
            "you are an idiot",
            "this is a scam",
            "click this link",
            "free money now",
            "make money fast"
        };

        public static bool ContainsBlockedWords(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            string normalisedInput = NormaliseInput(input);

            foreach (string phrase in BlockedPhrases)
            {
                if (normalisedInput.Contains(phrase))
                {
                    return true;
                }
            }

            foreach (string word in BlockedWords)
            {
                string pattern = @"\b" + Regex.Escape(word) + @"\b";

                if (Regex.IsMatch(normalisedInput, pattern, RegexOptions.IgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public static string GetFirstBlockedTerm(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return null;
            }

            string normalisedInput = NormaliseInput(input);

            foreach (string phrase in BlockedPhrases)
            {
                if (normalisedInput.Contains(phrase))
                {
                    return phrase;
                }
            }

            foreach (string word in BlockedWords)
            {
                string pattern = @"\b" + Regex.Escape(word) + @"\b";

                if (Regex.IsMatch(normalisedInput, pattern, RegexOptions.IgnoreCase))
                {
                    return word;
                }
            }

            return null;
        }

        private static string NormaliseInput(string input)
        {
            string text = input.ToLower();

            text = text.Replace("@", "a");
            text = text.Replace("!", "i");
            text = text.Replace("1", "i");
            text = text.Replace("3", "e");
            text = text.Replace("4", "a");
            text = text.Replace("5", "s");
            text = text.Replace("0", "o");
            text = text.Replace("$", "s");

            text = Regex.Replace(text, @"[^\w\s]", " ");
            text = Regex.Replace(text, @"\s+", " ");

            return text.Trim();
        }
    }
}
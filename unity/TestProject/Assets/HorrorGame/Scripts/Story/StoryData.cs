using UnityEngine;

namespace HorrorGame.Story
{
    [CreateAssetMenu(fileName = "StoryData", menuName = "Horror Game/Story Data")]
    public class StoryData : ScriptableObject
    {
        [Header("Game Info")]
        public string gameName = "Whispers in the Dark";
        public string gameDescription = "A psychological horror experience";

        [Header("Chapters")]
        public ChapterData[] chapters;

        [Header("Notes")]
        public NoteData[] allNotes;

        [Header("Endings")]
        public EndingData[] endings;
    }

    [System.Serializable]
    public class ChapterData
    {
        public string chapterId;
        public string chapterName;
        public string chapterSubtitle;
        [TextArea(3, 5)]
        public string chapterIntro;
        public string[] requiredNotes;
        public string[] chapterEvents;
    }

    [System.Serializable]
    public class NoteData
    {
        public string noteId;
        public string noteTitle;
        [TextArea(5, 15)]
        public string noteContent;
        public Sprite noteImage;
        public AudioClip readingAudio;
    }

    [System.Serializable]
    public class EndingData
    {
        public string endingId;
        public string endingName;
        [TextArea(3, 10)]
        public string endingDescription;
        public string[] requiredConditions;
    }
}

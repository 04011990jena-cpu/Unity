using UnityEngine;

namespace HorrorGame.Story
{
    /// <summary>
    /// Contains the default story content for "Whispers in the Dark"
    /// This class provides story text that can be used to populate StoryData at runtime
    /// or copied into the ScriptableObject in the editor.
    /// </summary>
    public static class DefaultStory
    {
        public const string GAME_TITLE = "WHISPERS IN THE DARK";
        public const string GAME_SUBTITLE = "Some doors should never be opened...";

        #region Story Synopsis

        public const string STORY_SYNOPSIS = @"
You are Dr. Emily Carter, a paranormal investigator who receives a mysterious letter
urging you to investigate Blackwood Manor - an abandoned Victorian mansion where
numerous people have disappeared over the past century.

The letter hints at dark secrets buried within the manor's walls and promises answers
about your sister Sarah, who vanished while investigating the same location five years ago.

As you explore the decaying halls of Blackwood Manor, you'll uncover the tragic history
of the Blackwood family and the ancient evil they inadvertently awakened. Through
scattered notes, journal entries, and supernatural encounters, piece together the
truth before you become the manor's next victim.

Can you escape the darkness, or will you join the lost souls forever trapped within
these cursed walls?";

        #endregion

        #region Chapter Content

        public static readonly ChapterContent[] Chapters = new ChapterContent[]
        {
            new ChapterContent
            {
                Id = "chapter_1",
                Name = "Chapter I",
                Subtitle = "The Arrival",
                Intro = @"The iron gates of Blackwood Manor creak as you push them open.
The manor looms before you, its Victorian silhouette black against the twilight sky.
Your flashlight flickers - you should have brought fresh batteries.
Something watches from the upper windows..."
            },
            new ChapterContent
            {
                Id = "chapter_2",
                Name = "Chapter II",
                Subtitle = "The Blackwood Legacy",
                Intro = @"The pieces are coming together. The Blackwood family wasn't just wealthy -
they were obsessed with contacting the dead. Lord Edmund Blackwood's experiments
went too far, and something answered his calls from the other side.
The whispers are growing louder..."
            },
            new ChapterContent
            {
                Id = "chapter_3",
                Name = "Chapter III",
                Subtitle = "The Entity",
                Intro = @"It knows you're here. The thing that Lord Blackwood summoned has been
feeding on the souls of the curious for over a century. Your sister came looking
for the truth... and found something far worse.
You can feel its presence, cold and hungry, closing in..."
            },
            new ChapterContent
            {
                Id = "chapter_4",
                Name = "Chapter IV",
                Subtitle = "Escape or Embrace",
                Intro = @"The ritual chamber lies before you. Here, Lord Blackwood performed
his final experiment. Here, your sister made her last stand.
Two paths remain: banish the entity forever, or join it in eternal darkness.
Choose wisely - there are no second chances..."
            }
        };

        #endregion

        #region Notes Content

        public static readonly NoteContent[] Notes = new NoteContent[]
        {
            // Chapter 1 Notes
            new NoteContent
            {
                Id = "note_welcome",
                Title = "Anonymous Letter",
                Content = @"Dr. Carter,

If you're reading this, you've decided to seek the truth about Blackwood Manor.
I cannot reveal my identity, but know this - I was there when the investigation
went wrong. Your sister Sarah was close to uncovering something extraordinary.

The manor holds secrets that defy rational explanation. Look for the journals
hidden throughout the house. Lord Blackwood documented everything.

Be warned: once you enter, the manor does not easily let go.

A friend who wishes they could forget"
            },
            new NoteContent
            {
                Id = "note_newspaper",
                Title = "Faded Newspaper Clipping",
                Content = @"BLACKWOOD MANOR TRAGEDY
November 3rd, 1923

Lord Edmund Blackwood (67) found deceased in his study yesterday morning.
Circumstances surrounding his death remain unclear. Family physician
Dr. Harold Webb stated the cause as 'heart failure,' though servants
report hearing screaming throughout the night.

Lady Margaret Blackwood and children Thomas (12) and Elizabeth (8)
were not present at the time of death, having fled the manor weeks prior
under mysterious circumstances.

This marks the third unexplained death at Blackwood Manor this year..."
            },
            new NoteContent
            {
                Id = "note_edmund_journal_1",
                Title = "Edmund's Journal - Entry 1",
                Content = @"March 15th, 1923

The séances have yielded remarkable results! After months of failed
attempts, we finally made contact last night. The medium, Mrs. Whitmore,
channeled a voice unlike anything I've ever heard.

It spoke of a realm beyond death, where consciousness persists in forms
we cannot comprehend. It promised knowledge - true knowledge of what
lies beyond the veil.

Margaret thinks I've gone mad, but she doesn't understand. This is
the breakthrough mankind has waited millennia for!

I must learn more. I WILL learn more."
            },
            new NoteContent
            {
                Id = "note_servant_diary",
                Title = "Servant's Diary",
                Content = @"October 28th, 1923

I can't stay here no more. The master's gone proper mad now. He don't
sleep, don't eat. Just sits in that basement doing God knows what.

Strange sounds come from below at all hours. Whispers that ain't quite
words. Cold spots that move through the halls like something's walking
through you.

Cook saw something in the mirror last night - something standing
behind her that wasn't there when she turned around. She's already
packed her bags.

Lord forgive me, but I'm leaving come morning. Whatever Lord Blackwood's
found, it ain't of this world."
            },

            // Chapter 2 Notes
            new NoteContent
            {
                Id = "note_edmund_journal_2",
                Title = "Edmund's Journal - Entry 17",
                Content = @"August 3rd, 1923

IT HAS A NAME! The entity revealed itself to me during last night's
ritual. It calls itself Malachar - a being of pure consciousness that
exists between worlds.

Malachar has taught me things that would drive lesser men insane.
The boundary between life and death is thinner than we know. With
the right rituals, one can peer through... or invite something across.

Margaret has taken the children to her mother's. She doesn't understand
that I'm doing this for them - for everyone! Imagine: no more death,
no more loss. Just eternal existence alongside those we love.

The next ritual will require... a sacrifice. A small price for
unlimited knowledge."
            },
            new NoteContent
            {
                Id = "note_margaret_letter",
                Title = "Unsent Letter from Lady Margaret",
                Content = @"Dearest Edmund,

I write this knowing you will never read it, for the man I married
has been consumed by something I cannot name.

I saw what you did in the basement. The symbols drawn in blood,
the words that hurt to hear. And that THING standing beside you,
wearing shadows like a cloak.

I'm taking the children somewhere you cannot find us. Thomas still
asks about you. I tell him you're away on business. How do I explain
that his father has become a monster?

If any part of my Edmund remains, I beg you - destroy the ritual
chamber. Burn your journals. Let Malachar return to whatever hell
spawned it.

But I fear you are already lost.

Your wife, who loved you once,
Margaret"
            },
            new NoteContent
            {
                Id = "note_ritual_page",
                Title = "Torn Ritual Page",
                Content = @"...THE BINDING COMPLETE, THE VESSEL SHALL ACCEPT...

[Much of the text is illegible, stained with something dark]

To banish that which has been summoned:
- The circle must be broken from within
- Speak the words of unbinding thrice
- The sacrifice must be willing

WARNING: The entity feeds on fear and despair. It will use
memories against you. Trust nothing you see.

[Scrawled in different handwriting at the bottom:]
'It's lying to you, Edmund. They always lie.'
- R.W."
            },

            // Chapter 3 Notes
            new NoteContent
            {
                Id = "note_sarah_recording_1",
                Title = "Sarah's Audio Log (Transcription)",
                Content = @"[Recording dated: Five years ago]

This is Sarah Carter, day three of the Blackwood investigation.
I've found Edmund Blackwood's ritual chamber in the basement.
The symbols on the walls... they're not from any known occult
tradition. This might be something entirely new.

[Static]

There's something wrong with this place. I keep seeing things
in my peripheral vision. Shadows that move when nothing's there.
And the whispers... God, the whispers never stop.

[Long pause]

I found another body today. Buried beneath the floorboards.
That makes seven total. How many people did Blackwood sacrifice
to this thing?

[Distorted voice in background]

What was that? Hello? Is someone—

[Recording ends abruptly]"
            },
            new NoteContent
            {
                Id = "note_sarah_recording_2",
                Title = "Sarah's Final Recording (Transcription)",
                Content = @"[Recording dated: Five years ago]

Emily, if you find this... I'm sorry. I'm so sorry.

It showed me things. Horrible things. The people who died here -
they're not gone. They're trapped, feeding that THING forever.

I know how to stop it. There's a banishment ritual, but it
requires someone to stay inside the binding circle when it closes.
A willing sacrifice.

I can't let anyone else suffer because I was too afraid.

Don't come looking for me, Em. Please. If you hear about
Blackwood Manor, stay away. Forget this place exists.

[Sound of footsteps approaching]

It's here. It knows what I'm planning.

I love you, little sister. Tell mom and dad I—

[Screaming, then silence]

[Recording ends]"
            },
            new NoteContent
            {
                Id = "note_photo",
                Title = "Faded Photograph",
                Content = @"[A photograph showing the Blackwood family in happier times.
Lord Edmund stands proudly beside Lady Margaret, with Thomas and
Elizabeth in front of them. The manor rises behind them, windows
gleaming in sunlight.]

[Written on the back:]
'Summer 1920 - Before the whispers began.
God help us for what comes after.'

[Strangely, if you look closely at the upper windows in the photo,
there appears to be a dark figure standing in one of them, though
no one in the family is looking in that direction...]"
            },

            // Chapter 4 Notes
            new NoteContent
            {
                Id = "note_final_truth",
                Title = "The Unbinding Incantation",
                Content = @"[This page appears to be torn from a very old book, written
in multiple languages]

THE RITE OF UNBINDING

When the Hollow Ones breach the veil,
When shadows walk and prayers fail,
Speak these words to seal the gate
And bind the darkness to its fate:

'By blood and bone and breath of will,
I command thee now: BE STILL.
Return beyond the sundered door,
Walk among the living no more.'

[Note written in fresh ink:]
The ritual requires three things:
1. The binding circle, drawn in salt and silver
2. The incantation, spoken with true conviction
3. A willing soul to anchor the banishment

Sarah tried to do this alone. She almost succeeded.
Perhaps together... we can finish what she started.

- E.C."
            },
            new NoteContent
            {
                Id = "note_sarahs_message",
                Title = "Message Scratched into Wall",
                Content = @"[Scratched into the stone wall of the ritual chamber,
the letters uneven as if made in great haste:]

EMILY

IF YOU'RE READING THIS
I'M STILL HERE
TRAPPED BUT NOT GONE

THE MONSTER FEARS THE LIGHT
FEARS THOSE WHO DON'T DESPAIR

I BELIEVE IN YOU
FINISH THE RITUAL
SET US FREE

LOVE ALWAYS
SARAH

[Below the message, a small heart is scratched into the stone]"
            }
        };

        #endregion

        #region Ending Content

        public static readonly EndingContent[] Endings = new EndingContent[]
        {
            new EndingContent
            {
                Id = "ending_good",
                Name = "Into the Light",
                Description = @"The binding circle flares with brilliant white light.
You speak the final words of the incantation, feeling the entity's
rage wash over you like a freezing tide.

And then... silence.

When you open your eyes, the darkness has lifted. The oppressive
weight that hung over the manor is gone. In the center of the ritual
circle, a familiar figure materializes.

'Emily...' Sarah's voice, weak but real. 'You did it.'

Together, you walk out of Blackwood Manor as dawn breaks over
the horizon. The nightmare is over.

But sometimes, late at night, you still hear whispers..."
            },
            new EndingContent
            {
                Id = "ending_bad",
                Name = "Eternal Darkness",
                Description = @"You couldn't finish the ritual. The fear was too great,
the entity too powerful. As darkness closes in around you, you feel
yourself being pulled into the shadows.

The last thing you see is Sarah's face, tears streaming down
spectral cheeks. 'I'm sorry,' she mouths. 'I'm so sorry.'

You join the countless souls trapped within Blackwood Manor,
your consciousness fractured but eternal. Sometimes you catch
glimpses of the living world - investigators who dare to enter
the manor, seeking truth.

You try to warn them. But all they hear are whispers..."
            }
        };

        #endregion
    }

    public class ChapterContent
    {
        public string Id;
        public string Name;
        public string Subtitle;
        public string Intro;
    }

    public class NoteContent
    {
        public string Id;
        public string Title;
        public string Content;
    }

    public class EndingContent
    {
        public string Id;
        public string Name;
        public string Description;
    }
}

using UnityEngine;
using UnityEditor;

namespace HorrorGame.Editor
{
    [InitializeOnLoad]
    public class QuickSetup
    {
        static QuickSetup()
        {
            // Show setup dialog on first load
            EditorApplication.delayCall += ShowWelcome;
        }

        private static void ShowWelcome()
        {
            EditorApplication.delayCall -= ShowWelcome;

            // Check if setup has been done
            if (!EditorPrefs.GetBool("HorrorGame_SetupShown", false))
            {
                EditorPrefs.SetBool("HorrorGame_SetupShown", true);

                bool setup = EditorUtility.DisplayDialog(
                    "Welcome to Whispers in the Dark!",
                    "This horror game template needs to be set up before you can play.\n\n" +
                    "Would you like to automatically create the game scenes now?\n\n" +
                    "(You can also do this later from the 'Horror Game' menu)",
                    "Yes, Set Up Now",
                    "Later"
                );

                if (setup)
                {
                    HorrorGameBuilder.SetupCompleteGame();
                }
            }
        }

        [MenuItem("Horror Game/Reset Welcome Dialog")]
        public static void ResetWelcome()
        {
            EditorPrefs.DeleteKey("HorrorGame_SetupShown");
            Debug.Log("Welcome dialog reset. It will show on next editor reload.");
        }
    }
}

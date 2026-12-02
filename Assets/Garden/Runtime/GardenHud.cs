using System;
using UnityEngine;
using UnityEngine.UI;

namespace Garden.Runtime
{
    /// <summary>
    /// The on-screen texts and the "new garden" button. All Hebrew strings are fields,
    /// so they can be changed in the Inspector without touching code.
    /// </summary>
    public class GardenHud : MonoBehaviour
    {
        [SerializeField] private Text seedText;
        [SerializeField] private Text hintText;
        [SerializeField] private Text messageText;
        [SerializeField] private GameObject messagePanel;
        [SerializeField] private Button newGardenButton;
        [SerializeField] private Text newGardenLabel;

        [SerializeField] private string seedFormat = "גינה מספר {0}";
        [SerializeField, TextArea] private string hint = "הולכים בשביל עד הערוגה\nחיצים או WASD להליכה, Q או E לסיבוב המצלמה";
        [SerializeField, TextArea] private string goalMessage = "הגעתם לערוגה.\nהגינה פורחת";
        [SerializeField] private string newGardenCaption = "גינה חדשה (R)";
        [Tooltip("Hebrew lines are wrapped by hand, because uGUI cannot wrap right-to-left text.")]
        [SerializeField, Min(10)] private int maxCharsPerLine = 60;

        /// <summary>Raised when the player presses the on-screen button.</summary>
        public event Action NewGardenRequested;

        private void OnEnable()
        {
            if (newGardenButton != null)
                newGardenButton.onClick.AddListener(RaiseNewGarden);
            if (hintText != null)
                hintText.text = HebrewText.Display(hint, maxCharsPerLine);
            if (newGardenLabel != null)
                newGardenLabel.text = HebrewText.Display(newGardenCaption);
            HideMessage();
        }

        private void OnDisable()
        {
            if (newGardenButton != null)
                newGardenButton.onClick.RemoveListener(RaiseNewGarden);
        }

        public void ShowSeed(int seed)
        {
            if (seedText != null)
                seedText.text = HebrewText.Display(string.Format(seedFormat, seed));
        }

        public void ShowGoalMessage()
        {
            if (messageText != null)
                messageText.text = HebrewText.Display(goalMessage, maxCharsPerLine);
            if (messagePanel != null)
                messagePanel.SetActive(true);
        }

        public void HideMessage()
        {
            if (messagePanel != null)
                messagePanel.SetActive(false);
        }

        private void RaiseNewGarden() => NewGardenRequested?.Invoke();
    }
}

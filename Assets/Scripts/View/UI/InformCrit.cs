using GameCommands;
using GameModes;
using SquadBuilderNS;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public static class InformCrit
{
    private static Transform InformCritPanel;
    private static MonoBehaviour Behavior;

    private static bool NetworkAnyPlayerConfirmedCrit;

    // State of the interrupted subphase, restored after the crit is confirmed
    private static SubPhases.GenericSubPhase InterruptedSubPhase;
    private static bool InterruptedSubPhaseWasReadyForCommands;

    public static void Initialize()
    {
        InformCritPanel = GameObject.Find("UI").transform.Find("InformCritPanel").transform;
        Behavior = GameObject.Find("GameManager").GetComponent<GameManagerScript>();
    }

    public static void LoadAndShow(object sender, System.EventArgs e)
    {
        if (InformCritPanel == null) Initialize();
        NetworkAnyPlayerConfirmedCrit = false;

        LoadTooltipImage(Combat.CurrentCriticalHitCard.ImageUrl);
    }

    private static void LoadTooltipImage(string url)
    {
        InformCritPanel.Find("CritCardImage").gameObject.SetActive(false);

        if (!TextureCache.Cache.ContainsKey(url))
        {
            Behavior.StartCoroutine(ImageManager.GetTexture((texture) =>
            {
                if (texture != null)
                {
                    if (!TextureCache.Cache.ContainsKey(url)) TextureCache.Cache.Add(url, texture);
                    SetObjectSprite(InformCritPanel.Find("CritCardImage").gameObject, texture);
                }
                else
                {
                    SetTextInfo();
                }
            }, url));
        }
        else
        {
            SetObjectSprite(InformCritPanel.Find("CritCardImage").gameObject, TextureCache.Cache[url]);
        }
    }

    private static void SetObjectSprite(GameObject targetObject, Texture2D newTexture)
    {
        Sprite newSprite = Sprite.Create(newTexture, new Rect(0, 0, newTexture.width, newTexture.height), Vector2.zero);
        targetObject.transform.GetComponent<Image>().sprite = newSprite;
        targetObject.transform.Find("TextInfo").GetComponent<Text>().text = "";
        InformCritPanel.Find("CritCardImage").gameObject.SetActive(true);

        ShowPanel();
    }

    private static void SetTextInfo()
    {
        InformCritPanel.Find("CritCardImage").GetComponent<Image>().sprite = null;
        InformCritPanel.Find("CritCardImage").gameObject.SetActive(true);
        InformCritPanel.Find("CritCardImage").Find("TextInfo").GetComponent<Text>().text = Combat.CurrentCriticalHitCard.Name;

        ShowPanel();
    }

    private static void ShowPanel()
    {
        InterruptedSubPhase = Phases.CurrentSubPhase;
        InterruptedSubPhaseWasReadyForCommands = InterruptedSubPhase.IsReadyForCommands;

        Phases.CurrentSubPhase.IsReadyForCommands = true;
        GetPlayerToConfirmCrit().InformAboutCrit();
    }

    private static Players.GenericPlayer GetPlayerToConfirmCrit()
    {
        Players.GenericPlayer requiredPlayer = Roster.GetPlayer(Phases.CurrentSubPhase.RequiredPlayer);

        // AI confirms crits by itself only if there are no human players,
        // so if a crit is dealt while the AI is the required player, let a human confirm it
        if (requiredPlayer is Players.GenericAiPlayer)
        {
            Players.GenericPlayer humanPlayer = Roster.Players.FirstOrDefault(p => p is Players.HumanPlayer);
            if (humanPlayer != null) return humanPlayer;
        }

        return requiredPlayer;
    }

    public static void ShowPanelVisible()
    {
        Phases.CurrentSubPhase.Pause();

        InformCritPanel.gameObject.SetActive(true);
    }

    public static void ShowConfirmButton()
    {
        InformCritPanel.Find("Confirm").gameObject.SetActive(true);
    }

    public static void ButtonConfirm()
    {
        DisableConfirmButton();

        GameCommand command = GameController.GenerateGameCommand(
            GameCommandTypes.ConfirmCrit,
            Phases.CurrentSubPhase.GetType(),
            Phases.CurrentSubPhase.ID
        );
        GameMode.CurrentGameMode.ExecuteCommand(command);
    }

    public static void ConfirmCrit()
    {
        if (Network.IsNetworkGame && !NetworkAnyPlayerConfirmedCrit)
        {
            NetworkAnyPlayerConfirmedCrit = true;

            Phases.CurrentSubPhase.IsReadyForCommands = true;
        }
        else
        {
            HidePanel();
            RestoreInterruptedSubPhaseState();
            Triggers.FinishTrigger();
        }
    }

    private static void RestoreInterruptedSubPhaseState()
    {
        if (InterruptedSubPhase != null && InterruptedSubPhase == Phases.CurrentSubPhase)
        {
            // Crit was dealt during a subphase that was waiting for input (e.g. console command): keep it usable
            Phases.CurrentSubPhase.IsReadyForCommands = InterruptedSubPhaseWasReadyForCommands;
        }
        else
        {
            Phases.CurrentSubPhase.IsReadyForCommands = false;
        }

        InterruptedSubPhase = null;
    }

    public static void HidePanel()
    {
        InformCritPanel.gameObject.SetActive(false);
        Phases.CurrentSubPhase.Resume();
    }

    public static void DisableConfirmButton()
    {
        InformCritPanel.Find("Confirm").gameObject.SetActive(false);
    }

}

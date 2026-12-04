using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using DG.Tweening;

public class MenuLevelLoading : MonoBehaviour
{
    [Header("__ Input type __")]
    [SerializeField] private InputType type;
    [Header("__ Menu panel __")]
    [SerializeField] private GameObject steamPanel;
    [SerializeField] private GameObject mobilePanel;
    [Header("__ Loading panels __")]
    [SerializeField] private GameObject loader;
    [SerializeField] private int[] sceneIndex;
    [Header("__ UI __")]
    [SerializeField] private RectTransform panelStartNew;
    [SerializeField] private RectTransform panelContinue;
    [SerializeField] private RectTransform panelExit;
    [Header("__ Show panels __")]
    [SerializeField] private Button[] exit;
    [SerializeField] private Button startNew;
    [SerializeField] private Button continueGame;
    [SerializeField] private Button tutorial;
    [SerializeField] private Button zeroCampaign;
    [Header("__ Accept action __")]
    [SerializeField] private Button exitYes;
    [SerializeField] private Button startNewYes;
    [SerializeField] private Button continueGameYes;
    [SerializeField] private Toggle isEasyMode;
    [Header("__ Hide panels __")]
    [SerializeField] private Button[] hideAll;
    [Header("__ Audio Settings __")]
    [SerializeField] private AudioSource src;
    [SerializeField] private AudioClip buttonSFX;
    [SerializeField] private AudioSource music;
    [Header("__ Locations __")]
    [SerializeField] private MenuLocationIndex[] locations;

    private int _tutorialIndexScene = 14;
    private int _zeroCampaignIndexScene = 17;
    private int _saveIndex = 0;
    private bool _locked = false;
    private Vector2 _hidden = new Vector2(0, -2000);
    private Vector2 _shown = new Vector2(0, 0);

    private bool _startWithEasyMode = false;

    private void Start()
    {
        Application.targetFrameRate = 60;

        steamPanel.SetActive(false);
        mobilePanel.SetActive(false);

        bool isMobile = type.IsMobileInput();
        if (isMobile) { mobilePanel.SetActive(true); }
        else { steamPanel.SetActive(true); }

        _saveIndex = KeyManager.Get_Bool_Key("gameEpisode");
        if (_saveIndex == 0) { continueGame.interactable = false; }
        else { continueGame.interactable = true; }

        SetLocation(_saveIndex);

        isEasyMode.onValueChanged.AddListener(delegate { OnToggleChanged(isEasyMode); });

        foreach (Button btn in hideAll) { btn.onClick.AddListener(HideAllPanels); }

        startNew.onClick.AddListener(ShowStart);
        continueGame.onClick.AddListener(ShowContinue);
        foreach (Button btn in exit) { btn.onClick.AddListener(ShowExit); }

        tutorial.onClick.AddListener(ShowTutorial);
        zeroCampaign.onClick.AddListener(ZeroCampaignStart);
        exitYes.onClick.AddListener(Exit);
        startNewYes.onClick.AddListener(StartNewGame);
        continueGameYes.onClick.AddListener(ContinueGame);
    }

    private void OnDestroy()
    {
        foreach (Button btn in hideAll) { btn.onClick.RemoveListener(HideAllPanels); }

        startNew.onClick.RemoveListener(ShowStart);
        continueGame.onClick.RemoveListener(ShowContinue);
        foreach (Button btn in exit) { btn.onClick.RemoveListener(ShowExit); }

        tutorial.onClick.RemoveListener(ShowTutorial);
        zeroCampaign.onClick.RemoveListener(ZeroCampaignStart);
        exitYes.onClick.RemoveListener(Exit);
        startNewYes.onClick.RemoveListener(StartNewGame);
        continueGameYes.onClick.RemoveListener(ContinueGame);

        isEasyMode.onValueChanged.RemoveAllListeners();
    }

    private void ShowStart() { panelStartNew.DOAnchorPos(_shown, 0.5f); _locked = true; UnlockByTimer(0.5f); PlayButtonSFX(); }
    private void ShowContinue() { panelContinue.DOAnchorPos(_shown, 0.5f); _locked = true; UnlockByTimer(0.5f); PlayButtonSFX(); }
    private void ShowExit() { panelExit.DOAnchorPos(_shown, 0.5f); _locked = true; UnlockByTimer(0.5f); PlayButtonSFX(); }

    private void HideAllPanels()
    {
        panelStartNew.DOAnchorPos(_hidden, 0.5f);
        panelContinue.DOAnchorPos(_hidden, 0.5f);
        panelExit.DOAnchorPos(_hidden, 0.5f);
        PlayButtonSFX();
    }

    private void UnlockByTimer(float time) { Invoke(nameof(UnlockInteractable), time); }
    private void UnlockInteractable() { _locked = false; }

    private void Exit() { if (_locked) return; PlayButtonSFX(); Application.Quit(); }

    private void StartNewGame()
    {
        if (_locked) return;
        KeyManager.Delete_All();
        KeyManager.Set_Bool_Key("gameEpisode", 0);
        _saveIndex = 0;
        if (_startWithEasyMode == true) { KeyManager.Set_Bool_Key("easyMode", 1); }
        else { KeyManager.Set_Bool_Key("easyMode", 0); }
        Invoke(nameof(LoadGame), 1f);
        loader.SetActive(true);
        PlayButtonSFX();
        music.DOFade(0f, 0.5f);
    }

    private void ContinueGame()
    {
        if (_locked) return;
        Invoke(nameof(LoadGame), 1f);
        loader.SetActive(true);
        PlayButtonSFX();
        music.DOFade(0f, 0.5f);
    }

    private void ShowTutorial()
    {
        if (_locked) return;
        loader.SetActive(true);
        PlayButtonSFX();
        music.DOFade(0f, 0.5f);
        StartCoroutine(LoadCustomCampaign(_tutorialIndexScene, 1f));
    }

    private void ZeroCampaignStart()
    {
        if (_locked) return;
        loader.SetActive(true);
        PlayButtonSFX();
        music.DOFade(0f, 0.5f);
        StartCoroutine(LoadCustomCampaign(_zeroCampaignIndexScene, 1f));
    }

    private void LoadGame() { LoadLevel.LoadLevelById(sceneIndex[_saveIndex]); PlayButtonSFX(); }
    private void LoadYourCampaign(int id) { LoadLevel.LoadLevelById(id); PlayButtonSFX(); }

    IEnumerator LoadCustomCampaign(int id, float timer)
    {
        yield return new WaitForSeconds(timer);
        LoadYourCampaign(id);
    }

    private void OnToggleChanged(Toggle change) { _startWithEasyMode = change.isOn; PlayButtonSFX(); }
    
    private void PlayButtonSFX() { src.PlayOneShot(buttonSFX); }

    private void SetLocation(int chapterIndex)
    {
        for (int i = 0; i < locations.Length; i++)
        {
            bool isAvailable = chapterIndex >= locations[i].firstAvailableChapterIndex &&
                            chapterIndex <= locations[i].lastAvailableChapterIndex;

            locations[i].locationObject.SetActive(isAvailable);

            if (isAvailable)
            {
                Debug.Log($"[LevelLoading.cs]: Location {i} activated for chapter {chapterIndex}.");
                return;
            }
        }

        // Fallback
        locations[0].locationObject.SetActive(true);
        Debug.LogWarning("[LevelLoading.cs]: Chapter's location not found, activated default location.");
    }
}


[System.Serializable]
internal class MenuLocationIndex
{
    [Tooltip("Parent object for whole location.")]
    public GameObject locationObject;
    [Tooltip("First available chapter index for this location. For example: 1rd chapter for plot is the first index for forest location.")]
    public int firstAvailableChapterIndex;
    [Tooltip("Last available chapter index for this location. For example: 2rd chapter for plot is the last index for forest location.")]
    public int lastAvailableChapterIndex;
}
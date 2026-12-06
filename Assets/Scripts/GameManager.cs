using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Analytics.IAnalytic;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public GameObject[] enemyList;
    public GameObject winUI;
    public bool IsGamePaused;
    private bool win = false;

    public Transform playerCamera;

    [SerializeField] private PlayerHealth playerHealth;

    public static GameManager Instance {
        get {
            return _instance;
        }
    }

    private void Awake()
    {
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //UIManager.Instance.OpenPanel(UIConst.Background);
        LockMouse();
        this.enemyList = GameObject.FindGameObjectsWithTag("Enemy");
        UIManager.Instance.OpenPanel(UIConst.HUDPanel, playerHealth);
    }

    void Update()
    {
        MouseControl();
        if (Keyboard.current != null &&
            Keyboard.current.tabKey.wasPressedThisFrame)
        {
            UIManager.Instance.OpenPanel("MainPanel");
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
            IsGamePaused = true;
        }

        //WinUIControl();
        enemyList = GameObject.FindGameObjectsWithTag("Enemy");
    }

    public void MouseControl()
    {
        if (Input.GetKey(KeyCode.LeftAlt))
        {
            UnlockMouse();
        }

        if (Input.GetKeyUp(KeyCode.LeftAlt))
        {
            LockMouse();
        }
    }

    public void LockMouse()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockMouse()
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }

    public void GameOver()
    {
        UnlockMouse();
        UIManager.Instance.OpenPanel("DeadMenu");

        Time.timeScale = 0f;
    }

    private void WinUIControl()
    {
        //Debug.Log(enemyList.Length.ToString());
        if (!win && enemyList.Length == 0)
        {
            win = true;
            Invoke(nameof(EnableWinUI), 2.0f);
        }
    }

    
    private void EnableWinUI()
    {
        UnlockMouse();
        UIManager.Instance.OpenPanel("VictoryMenu");
        Time.timeScale = 0f;
    }

    public void StopCamera()
    {
        playerCamera.GetComponent<CinemachineCamera>().enabled = false;
    }

    public void StartCamera()
    {
        playerCamera.GetComponent<CinemachineCamera>().enabled = true;
    }
}
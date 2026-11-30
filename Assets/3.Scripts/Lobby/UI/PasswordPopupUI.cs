using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Steamworks.Data;
using Bird.Networking;

namespace Bird.UI
{
    public class PasswordPopupUI : MonoBehaviour
    {
        [Header("UI 구성요소")]
        [SerializeField] private TMP_InputField passwordInput;
        [SerializeField] private TMP_Text errorText;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button cancelButton;

        [Header("네트워크 연결")]
        [SerializeField] private SteamNetworkManager steamNetworkManager;

        private Lobby targetLobby;

        private void Awake()
        {
            confirmButton.onClick.AddListener(OnConfirmClicked);
            cancelButton.onClick.AddListener(Close);
        }

        /// <summary>
        /// 잠긴 방을 클릭했을 때 호출되어 팝업을 엽니다.
        /// </summary>
        public void Open(Lobby lobby)
        {
            targetLobby = lobby;
            passwordInput.text = string.Empty;
            errorText.text = string.Empty;
            gameObject.SetActive(true);
            passwordInput.ActivateInputField(); // 팝업이 열리면 바로 타이핑할 수 있게 포커스
        }

        public void Close() => gameObject.SetActive(false);

        private void OnConfirmClicked()
        {
            string correctPassword = targetLobby.GetData("Password");

            if (passwordInput.text == correctPassword)
            {
                Debug.Log("비밀번호 일치! 방에 접속합니다.");
                steamNetworkManager.JoinLobbyAsync(targetLobby);
                Close();
            }
            else
            {
                errorText.text = "비밀번호가 일치하지 않습니다.";
                passwordInput.text = string.Empty;  
                passwordInput.ActivateInputField();
            }
        }

        private void OnDestroy()
        {
            confirmButton.onClick.RemoveListener(OnConfirmClicked);
            cancelButton.onClick.RemoveListener(Close);
        }
    }
 }

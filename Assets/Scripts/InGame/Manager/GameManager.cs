using System;
using System.Collections;
using InGame.Interface;
using InGame.Object;
using TMPro;
using UnityEngine;

namespace InGame.Manager
{
    // 게임 전체 로직을 관리하는 Class
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text highScoreText;
        [SerializeField] private GameObject[] lifeUIList;   // Maximum 6개
        
        [SerializeField] private GameObject startUI;
        [SerializeField] private GameObject gameEndUI;
        [SerializeField] private GameObject gameClearUI;

        [SerializeField] private StageManager stageManager;
        [SerializeField] private GameObject inGameObjectRoot;
        
        [SerializeField] private PlayerController playerController;
        
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private float ballSpeed = 5f;
        
        private InGameContext inGameContext;
        
        private void Awake()
        {
            inGameContext = new InGameContext();
            
            inGameContext.OnUpdateScore += HandleScoreUpdate;
            inGameContext.OnUpdateLife += HandleLifeUpdate;
            inGameContext.OnChangeGameState += HandleGameStateChange;
            
            stageManager.Bind(inGameContext);
            playerController.Bind(stageManager.GetBaus());

            IInGameContextUser[] contextUserObjets = inGameObjectRoot.GetComponentsInChildren<IInGameContextUser>(includeInactive: true);
            
            foreach (var contextUserObjet in contextUserObjets)
            {
                contextUserObjet.Bind(inGameContext);
            }
            
            inGameContext.Initialize(ballSpeed);
        }

        private void Start()
        {
            highScoreText.text = "0";
            inGameContext.ChangeState(InGameState.WaitToPlay);
        }

        private void HandleGameStateChange(InGameState prevState, InGameState curState)
        {
            switch (curState)
            {
                case InGameState.None:
                    break;
                case InGameState.WaitToPlay:
                    StartCoroutine(WaitToPlay());
                    break;
                case InGameState.Play:
                    StartPlay();
                    break;
                case InGameState.Death:
                    StartCoroutine(BausDeath());
                    break;
                case InGameState.GameEnd:
                    GameEnd();
                    break;
                case InGameState.GameClear:
                    GameClear();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(curState), curState, null);
            }
        }

        private IEnumerator WaitToPlay()
        {
            // Baus 투명에서 생성되고 Ready 뜨고 Ball은 Baus에 붙는다.
            startUI.SetActive(true);
            
            stageManager.SpawnAndAttachEnergyBall();
            playerController.SetInputEnable(true);
            playerController.SetFireEnable(false);
            playerController.SetPosition(spawnPoint.position);
            Baus baus = stageManager.GetBaus();
            baus.Revive();
            baus.SetActiveBaus(true);
            
            // 시작 n초 대기
            yield return new WaitForSeconds(2);

            inGameContext.ChangeState(InGameState.Play);
        }

        private void StartPlay()
        {
            startUI.SetActive(false);
            playerController.SetFireEnable(true);
            
            playerController.Fire();
        }

        // Death Event의 구현부
        private IEnumerator BausDeath()
        {
            playerController.SetInputEnable(false);
            playerController.SetFireEnable(false);
            
            Baus baus = stageManager.GetBaus();
            baus.Death();
            baus.SetActiveBaus(false);
            
            inGameContext.SetBallSpeed(inGameContext.DefaultBallSpeed);
            inGameContext.AddLife(-1);
            
            yield return new WaitForSeconds(2);
            
            if (inGameContext.Life > 0)
            {
                inGameContext.ChangeState(InGameState.WaitToPlay);
            }
            else
            {
                inGameContext.ChangeState(InGameState.GameEnd);
            }
        }

        private void GameEnd()
        {
            playerController.SetInputEnable(false);
            playerController.SetFireEnable(false);

            stageManager.GetBaus().SetActiveBaus(false);

            stageManager.InActiveEnergyBalls();

            gameEndUI.SetActive(true);
        }
        
        private void GameClear()
        {
            playerController.SetInputEnable(false);
            playerController.SetFireEnable(false);

            stageManager.GetBaus().SetActiveBaus(false);

            stageManager.InActiveEnergyBalls();
            
            gameClearUI.SetActive(true);
        }
        
        private void HandleScoreUpdate(int newScore)
        {
            scoreText.text = newScore.ToString();
        }

        private void HandleLifeUpdate(int lifeCount)
        {
            int i;
            for (i = 0; i < lifeCount - 1 && i < lifeUIList.Length; i++)
            {
                lifeUIList[i].gameObject.SetActive(true);
            }
            
            for (; i < lifeUIList.Length; i++)
            {
                lifeUIList[i].gameObject.SetActive(false);
            }
        }
    }
}
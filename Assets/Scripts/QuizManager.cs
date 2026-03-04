using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class QuizManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI progressText;
    public Button[] answerButtons;

    private List<Question> questions;
    private int currentQuestionIndex = 0;
    private int score = 0;

    void Start()
    {
        GenerateQuestions();
        questions = questions.OrderBy(q => Random.value).ToList();
        ShowQuestion();
    }


    void GenerateQuestions()
    {
        questions = new List<Question>()
        {
            new Question("Какой герой может съедать крипа или героя, чтобы получить его способности?",
                new string[]{"Rubick","Doom","Lifestealer","Shadow Demon"},1),

            new Question("Какой герой способен воровать заклинания противников?",
                new string[]{"Silencer","Outworld Destroyer","Rubick","Invoker"},2),

            new Question("Как называется механика, позволяющая избежать урона от атаки?",
                new string[]{"Вампиризм","Иллюзия","уклонение","Контроль"},2),

            new Question("Какой герой может создавать множество копий самого себя?",
                new string[]{"Phantom Lancer","Chaos Knight","Terrorblade","Все перечисленные"},3),

            new Question("Что происходит при срабатывании True Strike?",
                new string[]{"Атака наносит магический урон","Атака игнорирует броню","Атака не может промахнуться","Атака оглушает"},2),

            new Question("Какой герой может перемещаться внутри союзника благодаря способности Infest?",
                new string[]{"Lifestealer","Slark","Night Stalker","Spirit Breaker"},0),

            new Question("Как называется эффект постепенного урона с течением времени?",
                new string[]{"Burst","Stun","Silence","Damage over Time"},3),

            new Question("Какой герой может использовать три сферы (Quas, Wex, Exort) для создания заклинаний?",
                new string[]{"Tinker","Invoker","Zeus","Storm Spirit"},1),

            new Question("Что делает эффект Silence?",
                new string[]{"Запрещает атаковать","Замедляет передвижение","Запрещает использовать способности","Уменьшает урон"},2),

            new Question("Какой герой может перерождаться после смерти благодаря своей ультимативной способности Reincarnation?",
                new string[]{"Skeleton King","Abaddon","Wraith King","Undying"},2)
        };
    }

    void ShowQuestion()
    {
        Question q = questions[currentQuestionIndex];
        questionText.text = q.questionText;
        progressText.text = (currentQuestionIndex + 1) + " / " + questions.Count;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = q.answers[i];
        }
    }

    public void OnAnswerClicked(int index)
    {
        if (index == questions[currentQuestionIndex].correctAnswerIndex)
        {
            score++;
        }

        currentQuestionIndex++;

        if (currentQuestionIndex < questions.Count)
        {
            ShowQuestion();
        }
        else
        {
            PlayerPrefs.SetInt("LastScore", score);

            int best = PlayerPrefs.GetInt("BestScore", 0);
            if (score > best)
            {
                PlayerPrefs.SetInt("BestScore", score);
            }

            SceneManager.LoadScene("ResultScene");
        }
    }
}
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TrainingScenarioManager : MonoBehaviour
{
    [Header("Pumps")]
    [SerializeField] private PumpController pump01;
    [SerializeField] private PumpController pump02;
    [SerializeField] private PumpController pump03;

    [Header("Required Tool")]
    [SerializeField] private XRGrabInteractable grabbableTool;

    [Header("Training Canvas - Text")]
    [SerializeField] private TMP_Text stepCounterText;
    [SerializeField] private TMP_Text taskTitleText;
    [SerializeField] private TMP_Text taskDescriptionText;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private TMP_Text errorsCounterText;

    [Header("Training Canvas - Progress")]
    [SerializeField] private Slider progressSlider;

    [Header("Training Canvas - Buttons")]
    [SerializeField] private Button startTrainingButton;
    [SerializeField] private Button finishTrainingButton;
    [SerializeField] private Button endTrainingButton;
    [SerializeField] private Button showResultButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Information Canvas")]
    [SerializeField] private GameObject resultCanvas;
    [SerializeField] private TMP_Text resultHeaderText;
    [SerializeField] private TMP_Text resultStatusText;
    [SerializeField] private TMP_Text resultScoreText;
    [SerializeField] private TMP_Text resultErrorsText;
    [SerializeField] private TMP_Text resultProgressText;
    [SerializeField] private TMP_Text resultGradeText;

    [Header("Feedback Colors")]
    [SerializeField] private Color normalColor = Color.white;

    [SerializeField]
    private Color successColor =
        new Color(0.40f, 0.86f, 0.65f);

    [SerializeField]
    private Color errorColor =
        new Color(1f, 0.33f, 0.33f);

    [Header("Button Colors")]
    [SerializeField]
    private Color startButtonColor =
        new Color(0.13f, 0.47f, 0.31f);

    [SerializeField]
    private Color resetButtonColor =
        new Color(0.78f, 0.16f, 0.16f);

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    // ======================================
    // НАСТРОЙКИ СЦЕНАРИЯ
    // ======================================

    private readonly string[] titles =
    {
        "Запустить насос №1",
        "Запустить насос №2",
        "Остановить насос №1",
        "Сбросить насос №1",
        "Взять инструмент",
        "Проверить насос №1",
        "Перезапустить насос №1",
        "Завершить тренировку"
    };

    private readonly string[] descriptions =
    {
        "Нажмите ПУСК первого насоса.",

        "Нажмите ПУСК второго насоса.",

        "Нажмите СТОП первого насоса.",

        "Нажмите СБРОС первого насоса.",

        "Захватите инструмент кнопкой Grip.",

        "Коснитесь инструментом диагностической " +
        "зоны насоса №1.",

        "Повторно запустите насос №1.",

        "Нажмите ЗАВЕРШИТЬ на панели инструкций."
    };

    private const int TotalSteps = 8;

    // -1 = тренировка не начата
    // 0-7 = этапы сценария
    // 8 = все этапы выполнены
    private int currentStep = -1;

    // ======================================
    // СОСТОЯНИЕ ТРЕНИРОВКИ
    // ======================================

    private bool trainingActive = false;
    private bool hasFailed = false;
    private bool trainingCompleted = false;
    private bool trainingAborted = false;

    private string failureReason = "";

    // ======================================
    // СТАТИСТИКА
    // ======================================

    private int errorCount = 0;
    private int attemptCount = 0;

    // ======================================
    // UNITY LIFECYCLE
    // ======================================

    private void Awake()
    {
        // Экран результатов скрыт при запуске.
        // Сам менеджер должен находиться
        // вне этого Canvas.
        if (resultCanvas != null)
        {
            resultCanvas.SetActive(false);
        }
    }

    private void OnEnable()
    {
        // Подписка на изменения насосов.
        if (pump01 != null)
            pump01.OnStateChanged += OnPumpStateChanged;

        if (pump02 != null)
            pump02.OnStateChanged += OnPumpStateChanged;

        if (pump03 != null)
            pump03.OnStateChanged += OnPumpStateChanged;

        // Подписка на захват инструмента.
        if (grabbableTool != null)
        {
            grabbableTool.selectEntered.AddListener(
                OnToolGrabbed
            );
        }
    }

    private void OnDisable()
    {
        // Отписка от событий насосов.
        if (pump01 != null)
            pump01.OnStateChanged -= OnPumpStateChanged;

        if (pump02 != null)
            pump02.OnStateChanged -= OnPumpStateChanged;

        if (pump03 != null)
            pump03.OnStateChanged -= OnPumpStateChanged;

        // Отписка от событий инструмента.
        if (grabbableTool != null)
        {
            grabbableTool.selectEntered.RemoveListener(
                OnToolGrabbed
            );
        }
    }

    private void Start()
    {
        UpdateUI();
        UpdateResultUI();
    }

    // ======================================
    // НАЧАЛО / ПОВТОР ТРЕНИРОВКИ
    // ======================================

    public void BeginTraining()
    {
        // Не перезапускаем активную тренировку
        // случайным повторным нажатием.
        if (trainingActive)
            return;

        // Перед запуском инструмент нужно отпустить.
        if (grabbableTool != null &&
            grabbableTool.isSelected)
        {
            SetFeedback(
                "Сначала отпустите инструмент.",
                errorColor
            );
            return;
        }

        // Отключаем проверку действий,
        // пока сбрасываем насосы.
        trainingActive = false;

        hasFailed = false;
        trainingCompleted = false;
        trainingAborted = false;

        failureReason = "";
        currentStep = -1;

        ResetPumps();

        // Ошибки прошлых попыток сохраняются.
        attemptCount++;

        currentStep = 0;
        trainingActive = true;

        HideResults();

        SetFeedback(
            "Попытка №" + attemptCount + " началась.",
            normalColor
        );

        Debug.Log(
            "Начата тренировка. Попытка №" +
            attemptCount
        );

        UpdateUI();
        UpdateResultUI();
    }

    // ======================================
    // ОБРАБОТКА СОСТОЯНИЙ НАСОСОВ
    // ======================================

    private void OnPumpStateChanged(PumpController pump)
    {
        // После ошибки, завершения или до старта
        // действия больше не оцениваются.
        if (!trainingActive || hasFailed)
            return;

        bool correctAction = false;

        switch (currentStep)
        {
            // Шаг 1: запуск насоса №1.
            case 0:
                correctAction =
                    pump == pump01 &&
                    pump.CurrentState ==
                    PumpController.PumpState.Running;
                break;

            // Шаг 2: запуск насоса №2.
            case 1:
                correctAction =
                    pump == pump02 &&
                    pump.CurrentState ==
                    PumpController.PumpState.Running;
                break;

            // Шаг 3: остановка насоса №1.
            case 2:
                correctAction =
                    pump == pump01 &&
                    pump.CurrentState ==
                    PumpController.PumpState.Stopped;
                break;

            // Шаг 4: сброс насоса №1.
            case 3:
                correctAction =
                    pump == pump01 &&
                    pump.CurrentState ==
                    PumpController.PumpState.Reset;
                break;

            // Шаг 7: повторный запуск насоса №1.
            case 6:
                correctAction =
                    pump == pump01 &&
                    pump.CurrentState ==
                    PumpController.PumpState.Running;
                break;
        }

        if (correctAction)
        {
            NextStep();
        }
        else
        {
            string expectedAction =
                currentStep >= 0 &&
                currentStep < titles.Length
                    ? titles[currentStep]
                    : "Следуйте инструкции.";

            FailTraining(
                "Неверная операция с насосом. " +
                "Требовалось: " + expectedAction
            );
        }
    }

    // ======================================
    // ЗАХВАТ ИНСТРУМЕНТА
    // ======================================

    private void OnToolGrabbed(SelectEnterEventArgs args)
    {
        if (!trainingActive || hasFailed)
            return;

        // Шаг 5: нужно взять инструмент.
        if (currentStep == 4)
        {
            NextStep();
        }
        else if (currentStep < 4)
        {
            // Инструмент взят слишком рано.
            FailTraining(
                "Инструмент взят раньше " +
                "положенного этапа."
            );
        }

        // После пятого этапа разрешено
        // отпускать и повторно брать инструмент.
    }

    // ======================================
    // ДИАГНОСТИКА НАСОСА №1
    // ======================================

    // Вызывается из PumpDiagnosticZone.cs.
    public void ReportDiagnosticContact(
        XRGrabInteractable tool)
    {
        if (!trainingActive || hasFailed)
            return;

        if (tool == null || tool != grabbableTool)
            return;

        // Инструмент должен быть в руке.
        if (!tool.isSelected)
            return;

        // Важная защита:
        // после успешной диагностики
        // повторные Trigger-события игнорируются.
        if (currentStep > 5)
            return;

        // Диагностика до нужного этапа — ошибка.
        if (currentStep < 5)
        {
            FailTraining(
                "Диагностическая проверка " +
                "выполнена раньше времени."
            );
            return;
        }

        // Проверяем состояние насоса №1.
        if (pump01 == null ||
            pump01.CurrentState !=
            PumpController.PumpState.Reset)
        {
            FailTraining(
                "Насос №1 не находится " +
                "в состоянии СБРОС."
            );
            return;
        }

        Debug.Log(
            "Диагностика насоса №1 выполнена."
        );

        NextStep();
    }

    // ======================================
    // ПЕРЕХОД К СЛЕДУЮЩЕМУ ЭТАПУ
    // ======================================

    private void NextStep()
    {
        if (!trainingActive)
            return;

        currentStep++;

        SetFeedback(
            "Этап успешно выполнен!",
            successColor
        );

        Debug.Log(
            "Выполнено этапов: " +
            currentStep + " / " + TotalSteps
        );

        UpdateUI();
        UpdateResultUI();
    }

    // ======================================
    // ОШИБКА В СЦЕНАРИИ
    // ======================================

    private void FailTraining(string reason)
    {
        if (!trainingActive || hasFailed)
            return;

        trainingActive = false;
        hasFailed = true;

        trainingCompleted = false;
        trainingAborted = false;

        failureReason = reason;

        // Одна ошибка за одну проваленную попытку.
        errorCount++;

        Debug.LogWarning(
            "Ошибка в попытке №" +
            attemptCount + ": " + reason
        );

        SetFeedback(
            "ОШИБКА! " + reason,
            errorColor
        );

        UpdateUI();
        UpdateResultUI();

        // Экран результатов автоматически
        // не открываем: ошибка видна на стене.
    }

    // ======================================
    // УСПЕШНОЕ ЗАВЕРШЕНИЕ
    // ======================================

    public void FinishTraining()
    {
        // Успешно завершить тренировку
        // можно только на последнем этапе.
        if (!trainingActive ||
            hasFailed ||
            currentStep != 7)
        {
            return;
        }

        trainingActive = false;
        hasFailed = false;

        trainingCompleted = true;
        trainingAborted = false;

        currentStep = TotalSteps;

        SetFeedback(
            "Тренировка успешно завершена!",
            successColor
        );

        Debug.Log(
            "Тренировка завершена. " +
            "Оценка: " + CalculateGrade()
        );

        UpdateUI();
        UpdateResultUI();

        // Итоговый экран откроется автоматически.
        ShowResults();
    }

    // ======================================
    // ДОСРОЧНОЕ ЗАВЕРШЕНИЕ
    // ======================================

    public void EndTrainingEarly()
    {
        if (!trainingActive)
            return;

        trainingActive = false;
        hasFailed = false;

        trainingCompleted = false;
        trainingAborted = true;

        failureReason =
            "Тренировка завершена пользователем.";

        // Досрочное завершение считаем
        // одной неудачной попыткой.
        errorCount++;

        SetFeedback(
            "Тренировка завершена досрочно.",
            errorColor
        );

        Debug.LogWarning(
            "Попытка №" + attemptCount +
            " завершена досрочно."
        );

        UpdateUI();
        UpdateResultUI();

        ShowResults();
    }

    // ======================================
    // РАСЧЁТ ОЦЕНКИ
    // ======================================

    private int CalculateScore()
    {
        // -10 баллов за каждую ошибку.
        // Балл не может быть ниже нуля.
        return Mathf.Max(
            0,
            100 - errorCount * 10
        );
    }

    private string CalculateGrade()
    {
        // Итоговую оценку выставляем
        // только после успешного прохождения.
        if (!trainingCompleted)
            return "ПОКА НЕ ОЦЕНЕНО";

        if (errorCount == 0)
            return "ОТЛИЧНО";

        if (errorCount == 1)
            return "ХОРОШО";

        if (errorCount == 2)
            return "УДОВЛЕТВОРИТЕЛЬНО";

        return "ТРЕБУЕТСЯ ПОВТОРЕНИЕ";
    }

    // ======================================
    // INFORMATION CANVAS
    // ======================================

    public void ShowResults()
    {
        UpdateResultUI();

        if (resultCanvas != null)
        {
            resultCanvas.SetActive(true);
        }
    }

    public void HideResults()
    {
        if (resultCanvas != null)
        {
            resultCanvas.SetActive(false);
        }
    }

    // ======================================
    // ПОЛНЫЙ СБРОС СТАТИСТИКИ
    // ======================================

    public void ResetStatistics()
    {
        trainingActive = false;

        hasFailed = false;
        trainingCompleted = false;
        trainingAborted = false;

        currentStep = -1;
        errorCount = 0;
        attemptCount = 0;

        failureReason = "";

        ResetPumps();
        HideResults();

        SetFeedback(
            "Статистика очищена.",
            normalColor
        );

        UpdateUI();
        UpdateResultUI();
    }

    // ======================================
    // ВОЗВРАТ В ГЛАВНОЕ МЕНЮ
    // ======================================

    public void ReturnToMainMenu()
    {
        Debug.Log("Переход в главное меню.");

        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuSceneName);
    }

    // ======================================
    // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
    // ======================================

    private void ResetPumps()
    {
        // Вызывается только тогда, когда
        // проверка сценария выключена.
        if (pump01 != null)
            pump01.StopPump();

        if (pump02 != null)
            pump02.StopPump();

        if (pump03 != null)
            pump03.StopPump();
    }

    private void SetFeedback(
        string message,
        Color color)
    {
        if (feedbackText == null)
            return;

        feedbackText.text = message;
        feedbackText.color = color;
    }

    private void SetTexts(
        string counter,
        string title,
        string description)
    {
        if (stepCounterText != null)
            stepCounterText.text = counter;

        if (taskTitleText != null)
            taskTitleText.text = title;

        if (taskDescriptionText != null)
            taskDescriptionText.text = description;
    }

    // ======================================
    // ОБНОВЛЕНИЕ НАСТЕННОЙ ПАНЕЛИ
    // ======================================

    private void UpdateUI()
    {
        // Счётчик ошибок.
        if (errorsCounterText != null)
        {
            errorsCounterText.text =
                "ОШИБКИ: " + errorCount;
        }

        // Прогресс тренировки.
        if (progressSlider != null)
        {
            progressSlider.minValue = 0f;
            progressSlider.maxValue = 1f;

            progressSlider.value =
                Mathf.Clamp01(
                    Mathf.Max(0, currentStep) /
                    (float)TotalSteps
                );
        }

        // Кнопка начала или повтора.
        if (startTrainingButton != null)
        {
            startTrainingButton.gameObject.SetActive(
                !trainingActive
            );

            TMP_Text buttonText =
                startTrainingButton
                    .GetComponentInChildren<TMP_Text>(true);

            if (buttonText != null)
            {
                if (hasFailed)
                {
                    buttonText.text =
                        "СБРОСИТЬ И НАЧАТЬ ЗАНОВО";
                }
                else if (trainingCompleted)
                {
                    buttonText.text =
                        "ПОВТОРИТЬ ТРЕНИРОВКУ";
                }
                else if (trainingAborted)
                {
                    buttonText.text =
                        "НАЧАТЬ ЗАНОВО";
                }
                else
                {
                    buttonText.text =
                        "НАЧАТЬ ТРЕНИРОВКУ";
                }
            }

            // Красный после ошибки,
            // зелёный в остальных состояниях.
            Color baseColor = hasFailed
                ? resetButtonColor
                : startButtonColor;

            ColorBlock colors = startTrainingButton.colors;

            colors.normalColor = baseColor;
            colors.highlightedColor = Color.Lerp(
                baseColor,
                Color.white,
                0.15f
            );

            colors.pressedColor = Color.Lerp(
                baseColor,
                Color.black,
                0.25f
            );

            colors.selectedColor = baseColor;

            startTrainingButton.colors = colors;
        }

        // Кнопка успешного завершения.
        if (finishTrainingButton != null)
        {
            finishTrainingButton.gameObject.SetActive(
                trainingActive && currentStep == 7
            );
        }

        // Кнопка досрочного завершения.
        if (endTrainingButton != null)
        {
            endTrainingButton.gameObject.SetActive(
                trainingActive
            );
        }

        // Просмотр результатов:
        // появляется после начала первой попытки.
        if (showResultButton != null)
        {
            showResultButton.gameObject.SetActive(
                attemptCount > 0
            );
        }

        // Главное меню доступно всегда.
        if (mainMenuButton != null)
        {
            mainMenuButton.gameObject.SetActive(true);
        }

        // ==================================
        // ТЕКСТ В ЗАВИСИМОСТИ ОТ СОСТОЯНИЯ
        // ==================================

        if (hasFailed)
        {
            SetTexts(
                "ОШИБКА НА ШАГЕ " +
                (currentStep + 1) + " / 8",

                "СЦЕНАРИЙ ПРЕРВАН",

                failureReason +
                "\nНажмите СБРОСИТЬ И НАЧАТЬ ЗАНОВО."
            );

            return;
        }

        if (trainingAborted)
        {
            SetTexts(
                "ОСТАНОВЛЕНО НА ШАГЕ " +
                (currentStep + 1) + " / 8",

                "ТРЕНИРОВКА ПРЕРВАНА",

                "Попытка завершена досрочно. " +
                "Можно начать заново или " +
                "посмотреть результаты."
            );

            return;
        }

        if (trainingCompleted)
        {
            SetTexts(
                "8 / 8",

                "ТРЕНИРОВКА ЗАВЕРШЕНА",

                "Результат: " +
                CalculateScore() + " баллов. " +
                "Оценка: " + CalculateGrade()
            );

            return;
        }

        if (currentStep == -1)
        {
            SetTexts(
                "ТРЕНИРОВКА НЕ НАЧАТА",

                "Диагностика насосной станции",

                "Нажмите НАЧАТЬ ТРЕНИРОВКУ."
            );

            return;
        }

        SetTexts(
            "ШАГ " + (currentStep + 1) +
            " / " + TotalSteps,

            titles[currentStep],

            descriptions[currentStep]
        );
    }

    // ======================================
    // ОБНОВЛЕНИЕ ЭКРАНА РЕЗУЛЬТАТОВ
    // ======================================

    private void UpdateResultUI()
    {
        if (resultHeaderText != null)
        {
            resultHeaderText.text =
                "РЕЗУЛЬТАТ ТРЕНИРОВКИ";
        }

        // Статус прохождения.
        if (resultStatusText != null)
        {
            if (trainingCompleted)
            {
                resultStatusText.text =
                    "СТАТУС: УСПЕШНО ЗАВЕРШЕНА";

                resultStatusText.color = successColor;
            }
            else if (trainingAborted)
            {
                resultStatusText.text =
                    "СТАТУС: ЗАВЕРШЕНА ДОСРОЧНО";

                resultStatusText.color = errorColor;
            }
            else if (hasFailed)
            {
                resultStatusText.text =
                    "СТАТУС: ОШИБКА";

                resultStatusText.color = errorColor;
            }
            else if (trainingActive)
            {
                resultStatusText.text =
                    "СТАТУС: В ПРОЦЕССЕ";

                resultStatusText.color = normalColor;
            }
            else
            {
                resultStatusText.text =
                    "СТАТУС: НЕ НАЧАТА";

                resultStatusText.color = normalColor;
            }
        }

        // Баллы.
        if (resultScoreText != null)
        {
            resultScoreText.text =
                "БАЛЛЫ: " +
                CalculateScore() + " / 100";
        }

        // Ошибки и попытки.
        if (resultErrorsText != null)
        {
            resultErrorsText.text =
                "ОШИБКИ: " + errorCount +
                "    ПОПЫТКИ: " + attemptCount;
        }

        // Количество пройденных этапов.
        if (resultProgressText != null)
        {
            int completedSteps =
                Mathf.Clamp(
                    currentStep,
                    0,
                    TotalSteps
                );

            resultProgressText.text =
                "ПРОЙДЕНО ЭТАПОВ: " +
                completedSteps + " / " + TotalSteps;
        }

        // Итоговая оценка.
        if (resultGradeText != null)
        {
            resultGradeText.text = CalculateGrade();

            if (!trainingCompleted)
            {
                resultGradeText.color = normalColor;
            }
            else if (errorCount <= 2)
            {
                resultGradeText.color = successColor;
            }
            else
            {
                resultGradeText.color = errorColor;
            }
        }
    }
}

using System.Runtime.CompilerServices;
using Microsoft.Maui.Graphics.Text;
using Microsoft.Maui.Layouts;
using Plugin.Maui.Audio;

namespace MauiAppSnowMan;

public partial class SnowmanPage : ContentPage
{
    //tekstid — список действий для Picker (выпадающий список)
    List<string> tekstid = new() { "Hide the snowman", "Show the snowman", "Change the color", "Melting snowman", "Dancing snowman" };

    //music_tekstid — тексты кнопки управления музыкой
    List<string> music_tekstid = new() { "Play Music", "Stop Music" };

    //объявляются все графические компоненты снеговика и элементы управления (кнопки, слайдер, степпер и т.д.
    BoxView eyeLeft, eyeRight, eyeLeftPupil, eyeRightPupil, head, bodyBottom, nose, button1, button2, button3, hatBrim, hatTop, hatStrip, scarfTop;
    List<BoxView> smileDots = new();
    Picker picker;
    Slider slider;
    Stepper stepper;
    Button actionButton, switchMusicButton;

    int actionSpeed = 500; //actionSpeed — скорость анимации (используется в миллисекундах)

    //объекты для управления музыкой
    //IAudioManager — это интерфейс из плагина Plugin.Maui.Audio, который отвечает за управление аудиопроигрывателями
    //AudioManager.Current — это singleton (глобальный доступ к одному экземпляру), предоставляющий текущий аудио-менеджер
    private readonly IAudioManager audioManager = AudioManager.Current; ////создаёт объект audioManager, который можно использовать для создания плееров (IAudioPlayer) и управления аудио

    //IAudioPlayer — интерфейс, который предоставляет методы управления проигрыванием звука (например, Play(), Stop(), IsPlaying и т.д.
    //? — означает, что переменная может быть null (nullable).
    //То есть, audioPlayer может ещё не быть создан или быть недоступен, пока не инициализируется(в фоне, в Task.Run(...)
    private IAudioPlayer? audioPlayer; //содержит плеер, созданный через audioManager, с помощью которого можно воспроизводить музыку

    //audioManager — это как управляющий плеерами, он может "создать" новый плеер
    //audioPlayer — это конкретный плеер, в котором уже загружена музыка

    public SnowmanPage()
    {
        //задаётся изображение фона
        var bgImage = new Image
        {
            Aspect = Aspect.AspectFill,
            Source = "snow.png"
        };


        //отображает список действий для выбора
        picker = new Picker
        {
            Title = "Select action!",
            TextColor = Colors.Black,
            ItemsSource = tekstid
        };

        var pickerFrame = new Frame
        {
            Content = picker,
            CornerRadius = 45,
            Padding = new Thickness(10, 5),
            BackgroundColor = Colors.White,
            BorderColor = Colors.Black,
            HasShadow = false
        };


        //кнопка запуска действия, выбранного в Picker
        actionButton = new Button
        {
            Text = "Start the action",
            CornerRadius = 25
        };
        actionButton.Clicked += OnActionButtonClicked;


        //старт/стоп музыки
        switchMusicButton = new Button
        {
            Text = music_tekstid[0],
            CornerRadius = 25,
            BackgroundColor = Colors.LightGreen,
            TextColor = Colors.White
        };
        switchMusicButton.Clicked += OnSwitchMusicButtonClicked;


        var layout = new AbsoluteLayout(); //используется для точного позиционирования всех элементов

        AbsoluteLayout.SetLayoutBounds(bgImage, new Rect(0, 0, 1, 1));
        AbsoluteLayout.SetLayoutFlags(bgImage, AbsoluteLayoutFlags.All);
        layout.Children.Add(bgImage);


        AbsoluteLayout.SetLayoutBounds(pickerFrame, new Rect(0.45, 0.05, 250, 50));
        AbsoluteLayout.SetLayoutFlags(pickerFrame, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(pickerFrame);

        AbsoluteLayout.SetLayoutBounds(actionButton, new Rect(0.5, 0.15, 200, 50));
        AbsoluteLayout.SetLayoutFlags(actionButton, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(actionButton);

        AbsoluteLayout.SetLayoutBounds(switchMusicButton, new Rect(0.5, 0.23, 200, 50));
        AbsoluteLayout.SetLayoutFlags(switchMusicButton, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(switchMusicButton);



        // --- Снеговик ---
        // (Шары тела)
        bodyBottom = new BoxView { BackgroundColor = Colors.White, CornerRadius = 115 };
        AbsoluteLayout.SetLayoutBounds(bodyBottom, new Rect(0.7, 0.8, 230, 200));
        AbsoluteLayout.SetLayoutFlags(bodyBottom, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(bodyBottom);


        head = new BoxView { BackgroundColor = Colors.White, CornerRadius = 60 };
        AbsoluteLayout.SetLayoutBounds(head, new Rect(0.65, 0.55, 130, 130));
        AbsoluteLayout.SetLayoutFlags(head, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(head);


        // --- Пуговицы (поверх среднего шара) ---

        button1 = new BoxView { BackgroundColor = Colors.Black, CornerRadius = 75 };
        AbsoluteLayout.SetLayoutBounds(button1, new Rect(0.6, 0.68, 10, 10));
        AbsoluteLayout.SetLayoutFlags(button1, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(button1);

        button2 = new BoxView { BackgroundColor = Colors.Black, CornerRadius = 75 };
        AbsoluteLayout.SetLayoutBounds(button2, new Rect(0.6, 0.73, 10, 10));
        AbsoluteLayout.SetLayoutFlags(button2, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(button2);

        button3 = new BoxView { BackgroundColor = Colors.Black, CornerRadius = 75 };
        AbsoluteLayout.SetLayoutBounds(button3, new Rect(0.6, 0.78, 10, 10));
        AbsoluteLayout.SetLayoutFlags(button3, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(button3);


        // --- Лицо (поверх головы) ---
        // Глаза (Black dots, BoxView)
        eyeLeft = new BoxView { BackgroundColor = Colors.Black, CornerRadius = 30 };
        AbsoluteLayout.SetLayoutBounds(eyeLeft, new Rect(0.52, 0.52, 12, 12));
        AbsoluteLayout.SetLayoutFlags(eyeLeft, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(eyeLeft);

        eyeRight = new BoxView { BackgroundColor = Colors.Black, CornerRadius = 30 };
        AbsoluteLayout.SetLayoutBounds(eyeRight, new Rect(0.63, 0.52, 12, 12));
        AbsoluteLayout.SetLayoutFlags(eyeRight, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(eyeRight);

        // Блики (pupil) для левого глаза
        eyeLeftPupil = new BoxView { BackgroundColor = Colors.White, CornerRadius = 30 };
        AbsoluteLayout.SetLayoutBounds(eyeLeftPupil, new Rect(0.513, 0.519, 4, 4));
        AbsoluteLayout.SetLayoutFlags(eyeLeftPupil, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(eyeLeftPupil);

        // Блики (pupil) для правого глаза
        eyeRightPupil = new BoxView { BackgroundColor = Colors.White, CornerRadius = 30 };
        AbsoluteLayout.SetLayoutBounds(eyeRightPupil, new Rect(0.621, 0.519, 4, 4));
        AbsoluteLayout.SetLayoutFlags(eyeRightPupil, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(eyeRightPupil);


        // Нос (Морковка)
        nose = new BoxView { BackgroundColor = Colors.Orange, Rotation = - 7, CornerRadius = 30 };
        AbsoluteLayout.SetLayoutBounds(nose, new Rect(0.56, 0.54, 45, 10));
        AbsoluteLayout.SetLayoutFlags(nose, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(nose);


        var points = new (double x, double y)[]
        {
            (0.57,  0.56),   // левая точка
            (0.577, 0.563),  // чуть ниже
            (0.584, 0.5625),  // центр (самая нижняя часть)
            (0.593, 0.563),  // вверх
            (0.601, 0.56)    // правая точка
        };

        // Рот (точки)
        foreach (var (x, y) in points)
        {
            var dot = new BoxView { BackgroundColor = Colors.Black, CornerRadius = 2 };
            AbsoluteLayout.SetLayoutBounds(dot, new Rect(x, y, 4, 4));
            AbsoluteLayout.SetLayoutFlags(dot, AbsoluteLayoutFlags.PositionProportional);
            layout.Children.Add(dot);
            smileDots.Add(dot); // <--- сохраняем в список
        }


        var scarfColor1 = Color.FromRgb(200, 50, 50); // Красный

        // --- Шарф (поверх шеи) ---
        scarfTop = new BoxView { BackgroundColor = scarfColor1, CornerRadius = 15 };
        AbsoluteLayout.SetLayoutBounds(scarfTop, new Rect(0.65, 0.61, 140, 30));
        AbsoluteLayout.SetLayoutFlags(scarfTop, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(scarfTop);


        // --- Шляпа (поверх головы) ---
        hatTop = new BoxView { BackgroundColor = Colors.Black, CornerRadius = 30 };
        AbsoluteLayout.SetLayoutBounds(hatTop, new Rect(0.63, 0.42, 80, 70));
        AbsoluteLayout.SetLayoutFlags(hatTop, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(hatTop);

        hatStrip = new BoxView { BackgroundColor = Colors.Maroon, CornerRadius = 7 };
        AbsoluteLayout.SetLayoutBounds(hatStrip, new Rect(0.63, 0.452, 80, 12));
        AbsoluteLayout.SetLayoutFlags(hatStrip, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(hatStrip);

        hatBrim = new BoxView { BackgroundColor = Colors.Black, CornerRadius = 15 };
        AbsoluteLayout.SetLayoutBounds(hatBrim, new Rect(0.65, 0.47, 130, 20));
        AbsoluteLayout.SetLayoutFlags(hatBrim, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(hatBrim);

        // --- Слайдер ---/управляет прозрачностью снеговика
        slider = new Slider { Minimum = 0, Maximum = 1, Value = 1 };
        slider.ValueChanged += OnOpacityChanged;
        AbsoluteLayout.SetLayoutBounds(slider, new Rect(0.5, 0.9, 300, 40));
        AbsoluteLayout.SetLayoutFlags(slider, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(slider);

        // --- Степпер ---/задаёт скорость анимации
        stepper = new Stepper { Minimum = 100, Maximum = 2000, Increment = 100, Value = 500 };
        stepper.ValueChanged += (s, e) => { actionSpeed = (int)e.NewValue; };
        AbsoluteLayout.SetLayoutBounds(stepper, new Rect(0.5, 0.95, 200, 40));
        AbsoluteLayout.SetLayoutFlags(stepper, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(stepper);
        
        Content = layout;

        // Инициализация аудио/Загружается mp3-файл из пакета приложения/Создаётся объект audioPlayer для управления воспроизведением
        Task.Run(async () =>
        {
            var file = await FileSystem.OpenAppPackageFileAsync("merry-christmas.mp3");
            audioPlayer = audioManager.CreatePlayer(file); //audioManager создаёт audioPlayer, используя загруженный MP3-файл
        });
    }


    private void OnSwitchMusicButtonClicked(object sender, EventArgs e)
    {
        if (audioPlayer == null) //если audioPlayer равен null (ещё не готов или не загружен), метод прекращает выполнение (return)
            return;

        if (!audioPlayer.IsPlaying) //если музыка не играет
        {
            audioPlayer.Play(); //если музыка не играет — запускаем её
            switchMusicButton.Text = music_tekstid[1];
            switchMusicButton.BackgroundColor = Colors.Red;
        }
        else
        {
            audioPlayer.Stop();
            switchMusicButton.Text = music_tekstid[0];
            switchMusicButton.BackgroundColor = Colors.LightGreen;
        }
    }


    private void OnOpacityChanged(object sender, ValueChangedEventArgs e)
    {
        head.Opacity = bodyBottom.Opacity =
        eyeLeft.Opacity = eyeRight.Opacity = eyeLeftPupil.Opacity = eyeRightPupil.Opacity =
        nose.Opacity = button1.Opacity = button2.Opacity = button3.Opacity =
        hatBrim.Opacity = hatTop.Opacity =hatStrip.Opacity = scarfTop.Opacity = e.NewValue;

        foreach (var d in smileDots)
            d.Opacity = e.NewValue;
    }

    private async void OnActionButtonClicked(object sender, EventArgs e)
    {
        if (picker.SelectedItem == null) return;

        string action = picker.SelectedItem.ToString();
        switch (action)
        {
            case "Hide the snowman":
                head.IsVisible = bodyBottom.IsVisible =
                eyeLeft.IsVisible = eyeRight.IsVisible = eyeLeftPupil.IsVisible = eyeRightPupil.IsVisible =
                nose.IsVisible = button1.IsVisible = button2.IsVisible = button3.IsVisible =
                hatBrim.IsVisible = hatTop.IsVisible = hatStrip.IsVisible = scarfTop.IsVisible = false;

                foreach (var d in smileDots)
                    d.IsVisible = false;

                break;

            case "Show the snowman":
                head.IsVisible = bodyBottom.IsVisible =
                eyeLeft.IsVisible = eyeRight.IsVisible = eyeLeftPupil.IsVisible = eyeRightPupil.IsVisible =
                nose.IsVisible = button1.IsVisible = button2.IsVisible = button3.IsVisible =
                hatBrim.IsVisible = hatTop.IsVisible = hatStrip.IsVisible = scarfTop.IsVisible = true;

                foreach (var d in smileDots)
                    d.IsVisible = true;

                break;

            case "Change the color":
                head.BackgroundColor = bodyBottom.BackgroundColor = Colors.LightBlue;

                // Через 2 секунды вернуть обратно в белый
                _ = Task.Run(async () =>
                {
                    await Task.Delay(5000);
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        head.BackgroundColor = bodyBottom.BackgroundColor = Colors.White;
                    });
                });

                goto case "Show the snowman";

            case "Melting snowman":
                var fadeTasks = new List<Task>
                {
                    head.FadeTo(0, (uint)actionSpeed),
                    bodyBottom.FadeTo(0, (uint)actionSpeed),
                    eyeLeft.FadeTo(0, (uint)actionSpeed),
                    eyeRight.FadeTo(0, (uint)actionSpeed),
                    eyeLeftPupil.FadeTo(0, (uint)actionSpeed),
                    eyeRightPupil.FadeTo(0, (uint)actionSpeed),
                    nose.FadeTo(0, (uint)actionSpeed),
                    button1.FadeTo(0, (uint)actionSpeed),
                    button2.FadeTo(0, (uint)actionSpeed),
                    button3.FadeTo(0, (uint)actionSpeed),
                    hatBrim.FadeTo(0, (uint)actionSpeed),
                    hatTop.FadeTo(0, (uint)actionSpeed),
                    hatStrip.FadeTo(0, (uint)actionSpeed),
                    scarfTop.FadeTo(0, (uint)actionSpeed)
                };

                foreach (var d in smileDots)
                    fadeTasks.Add(d.FadeTo(0, (uint)actionSpeed));

                // Через 5 секунд вернуть обратно в белый
                _ = Task.Run(async () =>
                {
                    await Task.Delay(5000);
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        head.Opacity = bodyBottom.Opacity =
                        eyeLeft.Opacity = eyeRight.Opacity = eyeLeftPupil.Opacity = eyeRightPupil.Opacity =
                        nose.Opacity = button1.Opacity = button2.Opacity = button3.Opacity =
                        hatBrim.Opacity = hatTop.Opacity = hatStrip.Opacity = scarfTop.Opacity = 1;

                        foreach (var d in smileDots)
                            d.Opacity = 1;


                        head.IsVisible = bodyBottom.IsVisible =
                        eyeLeft.IsVisible = eyeRight.IsVisible = eyeLeftPupil.IsVisible = eyeRightPupil.IsVisible =
                        nose.IsVisible = button1.IsVisible = button2.IsVisible = button3.IsVisible =
                        hatBrim.IsVisible = hatTop.IsVisible = hatStrip.IsVisible = scarfTop.IsVisible = true;

                        foreach (var d in smileDots)
                            d.IsVisible = true;
                    });
                });

                break;


            case "Dancing snowman":
                var moveLeftTasks = new List<Task>
                {
                    bodyBottom.TranslateTo(-50, 0, (uint)actionSpeed),
                    head.TranslateTo(-50, 0, (uint)actionSpeed),
                    eyeLeft.TranslateTo(-50, 0, (uint)actionSpeed),
                    eyeRight.TranslateTo(-50, 0, (uint)actionSpeed),
                    eyeLeftPupil.TranslateTo(-50, 0, (uint)actionSpeed),
                    eyeRightPupil.TranslateTo(-50, 0, (uint)actionSpeed),
                    nose.TranslateTo(-50, 0, (uint)actionSpeed),
                    button1.TranslateTo(-50, 0, (uint)actionSpeed),
                    button2.TranslateTo(-50, 0, (uint)actionSpeed),
                    button3.TranslateTo(-50, 0, (uint)actionSpeed),
                    hatBrim.TranslateTo(-50, 0, (uint)actionSpeed),
                    hatTop.TranslateTo(-50, 0, (uint)actionSpeed),
                    hatStrip.TranslateTo(-50, 0, (uint)actionSpeed),
                    scarfTop.TranslateTo(-50, 0, (uint)actionSpeed)
                };

                foreach (var d in smileDots)
                    moveLeftTasks.Add(d.TranslateTo(-50, 0, (uint)actionSpeed));

                await Task.WhenAll(moveLeftTasks);

                // вправо
                var moveRightTasks = new List<Task>
                {
                    bodyBottom.TranslateTo(50, 0, (uint)actionSpeed),
                    head.TranslateTo(50, 0, (uint)actionSpeed),
                    eyeLeft.TranslateTo(50, 0, (uint)actionSpeed),
                    eyeRight.TranslateTo(50, 0, (uint)actionSpeed),
                    eyeLeftPupil.TranslateTo(50, 0, (uint)actionSpeed),
                    eyeRightPupil.TranslateTo(50, 0, (uint)actionSpeed),
                    nose.TranslateTo(50, 0, (uint)actionSpeed),
                    button1.TranslateTo(50, 0, (uint)actionSpeed),
                    button2.TranslateTo(50, 0, (uint)actionSpeed),
                    button3.TranslateTo(50, 0, (uint)actionSpeed),
                    hatBrim.TranslateTo(50, 0, (uint)actionSpeed),
                    hatTop.TranslateTo(50, 0, (uint)actionSpeed),
                    hatStrip.TranslateTo(50, 0, (uint)actionSpeed),
                    scarfTop.TranslateTo(50, 0, (uint)actionSpeed)
                };

                foreach (var d in smileDots)
                    moveRightTasks.Add(d.TranslateTo(50, 0, (uint)actionSpeed));

                await Task.WhenAll(moveRightTasks);

                // обратно в центр
                var moveBackTasks = new List<Task>
                {
                    bodyBottom.TranslateTo(0, 0, (uint)actionSpeed),
                    head.TranslateTo(0, 0, (uint)actionSpeed),
                    eyeLeft.TranslateTo(0, 0, (uint)actionSpeed),
                    eyeRight.TranslateTo(0, 0, (uint)actionSpeed),
                    eyeLeftPupil.TranslateTo(0, 0, (uint)actionSpeed),
                    eyeRightPupil.TranslateTo(0, 0, (uint)actionSpeed),
                    nose.TranslateTo(0, 0, (uint)actionSpeed),
                    button1.TranslateTo(0, 0, (uint)actionSpeed),
                    button2.TranslateTo(0, 0, (uint)actionSpeed),
                    button3.TranslateTo(0, 0, (uint)actionSpeed),
                    hatBrim.TranslateTo(0, 0, (uint)actionSpeed),
                    hatTop.TranslateTo(0, 0, (uint)actionSpeed),
                    hatStrip.TranslateTo(0, 0, (uint)actionSpeed),
                    scarfTop.TranslateTo(0, 0, (uint)actionSpeed)
                };

                foreach (var d in smileDots)
                    moveBackTasks.Add(d.TranslateTo(0, 0, (uint)actionSpeed));

                await Task.WhenAll(moveBackTasks);

                break;
        }
    }
}
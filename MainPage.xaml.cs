



using System;

namespace DigitalClock;
public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        UpdateTime();

        //Запуск обновления времени
        Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            UpdateTime();
            return true;
        });
    }

    private void UpdateTime()
    {
        var now = DateTime.Now;
        int hours = now.Hour;
        int minutes = now.Minute;
        int seconds = now.Second;

        //Обновление каждой цифры отдельно
        UpdateSingleDigit(HoursTens, hours / 10);
        UpdateSingleDigit(HoursOnes, hours % 10);
        UpdateSingleDigit(MinutesTens, minutes / 10);
        UpdateSingleDigit(MinutesOnes, minutes % 10);
        UpdateSingleDigit(SecondsTens, seconds / 10);
        UpdateSingleDigit(SecondsOnes, seconds % 10);
    }

    private void UpdateSingleDigit(StackLayout container, int digit)
    {
        if (digit < 0 || digit > 9) return;

        bool[][] digitMap = {
            new bool[] {true, true, true, true, true, true, false },        //0
            new bool[] {false, true, true, false, false, false, false},    //1
            new bool[] {true, true, false, true, true, false, true},       //2
            new bool[] {true, true, true, true, false, false, true},       //3
            new bool[] {false, true, true, false, false, true, true},      //4
            new bool[] {true, false, true, true, false, true, true},      //5
            new bool[] {true, false, true, true, true, true, true},        //6
            new bool[] {true, true, true, false, false, false, false},     //7
            new bool[] {true, true, true, true, true, true, true},         //8
            new bool[] {true, true, true, true, false, true, true}         //9
        };
        





        var map = digitMap[digit];

        //Получение всех BoxView из контейнера
        var leftVertical = (StackLayout)container.Children[0];
        var horizontal = (StackLayout)container.Children[1];
        var rightVertical = (StackLayout)container.Children[2];

        var boxViews = new BoxView[]    //Расположение сегментов по часовой стрелке
        {
            (BoxView)horizontal.Children[0],    //A
            (BoxView)rightVertical.Children[0], //B
            (BoxView)rightVertical.Children[1], //C
            (BoxView)horizontal.Children[2],    //D
            (BoxView)leftVertical.Children[1],  //E
            (BoxView)leftVertical.Children[0],  //F
            (BoxView)horizontal.Children[1]     //G
        };

        for (int i = 0; i < 7; i++)
        {
            if (boxViews[i] != null)
            {
                boxViews[i].Color = map[i] ? Colors.Red : Colors.DarkGray;
                boxViews[i].Opacity = map[i] ? 1.0 : 0.2;
            }
        }
    }
}
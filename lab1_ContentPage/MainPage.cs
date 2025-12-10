using System;
using Microsoft.Maui.Controls;

namespace ContentPageDemoPage
{
    public class MainPage : ContentPage  // Наследуем от ContentPage
    {
        public MainPage()  // Конструктор должен быть public
        {
            // Создаем элементы управления
            Label header = new Label
            {
                Text = "ContentPage",
                FontSize = 40,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Center
            };

            // Первый Label
            Label label1 = new Label
            {
                Text = "ContentPage — простейший тип страницы",
                FontSize = 20 // Упрощенная замена для Device.GetNamedSize
            };

            // Второй Label
            Label label2 = new Label
            {
                Text = "ContentPage содержит макет, содержащий несколько элементов управления",
                FontSize = 20
            };

            // Третий Label
            Label label3 = new Label
            {
                Text = "Эта страница типа ContentPage содержит StackLayout, который содержит четыре Label, включая заголовок.",
                FontSize = 20
            };

            Label label4 = new Label
            {
                Text = "15.27Д-ИСТ08/24м\n" +
                "Леонова О.О.\n" +
                "Зайцев Д.А.\n" +
                "Королев А.Д.\n" +
                "Пупков Д.С.\n",
                FontSize = 14,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.CenterAndExpand
            };

            // Сборка страницы
            Title = "ContentPage Demo";
            Padding = new Thickness(10, 10);

            Content = new StackLayout
            {
                Children =
                {
                    header,
                    label1,
                    label2,
                    label3,
                    label4
                }
            };
        }
    }
}
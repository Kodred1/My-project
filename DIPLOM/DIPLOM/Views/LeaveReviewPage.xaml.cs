using DIPLOM.ViewModels;
using System;
using Microsoft.Maui.Controls;

namespace DIPLOM.Views;

public partial class LeaveReviewPage : ContentPage
{
    public LeaveReviewPage(LeaveReviewViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    // Эта функция округляет оценку до половинок, когда юзер отпускает палец
    private void Slider_DragCompleted(object sender, EventArgs e)
    {
        var slider = (Slider)sender;
        slider.Value = Math.Round(slider.Value * 2, MidpointRounding.AwayFromZero) / 2;
    }
}
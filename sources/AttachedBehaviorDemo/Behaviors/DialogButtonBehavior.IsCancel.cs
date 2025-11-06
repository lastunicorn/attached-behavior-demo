// VeloCity
// Copyright (C) 2022-2023 Dust in the Wind
// 
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <http://www.gnu.org/licenses/>.
// using System;

using System.Windows;
using System.Windows.Controls;

namespace DustInTheWind.AttachedBehaviorDemo.Behaviors;

/// <summary>
/// This class contains attached behaviors for dialog buttons.
/// When applied on a button, these behaviors set the dialog result of the parent window
/// </summary>
public static partial class DialogButtonBehavior
{
    public static readonly DependencyProperty IsCancelButtonProperty = DependencyProperty.RegisterAttached(
        "IsCancelButton",
        typeof(bool),
        typeof(DialogButtonBehavior),
        new UIPropertyMetadata(false, HandleIsCancelButtonChanged));

    public static bool GetIsCancelButton(DependencyObject obj)
    {
        return (bool)obj.GetValue(IsCancelButtonProperty);
    }

    public static void SetIsCancelButton(DependencyObject obj, bool value)
    {
        obj.SetValue(IsCancelButtonProperty, value);
    }

    private static void HandleIsCancelButtonChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
    {
        if (obj is Button button)
        {
            bool newValue = (bool)e.NewValue;

            if (newValue)
                button.Click += HandleCancelButtonClick;
            else
                button.Click -= HandleCancelButtonClick;

            button.IsCancel = newValue;
        }
    }

    private static void HandleCancelButtonClick(object sender, RoutedEventArgs e)
    {
        if (sender is not UIElement uiElement)
            return;

        Window parentWindow = Window.GetWindow(uiElement);

        if (parentWindow != null)
            parentWindow.DialogResult = false;
    }
}
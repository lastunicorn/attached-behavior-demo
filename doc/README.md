# Attached Behavior Demo

To create an attached behavior for a control (actually, any dependency object) we need to create:

- **Dependency property** - Create a dependency property which will subscribe to an event of the parent dependency object.
- **Event Handler** - Write the wanted behavior in the event handler.

**Example**

In the following example we'll create a dependency behavior that will transform a regular button into an "Ok" button for a dialog window. What makes an "Ok" button special is that, when presses, it closes the dialog window and also sets the `DialogResult` property to `true`.

## Step 1 - Create a WPF project

Nothing special here, just create a WPF project.

## Step 2 - Create dependency property

```csharp
public static class DialogButtonBehavior
{
    public static readonly DependencyProperty IsOkButtonProperty = DependencyProperty.RegisterAttached(
        "IsOkButton",
        typeof(bool),
        typeof(DialogButtonBehavior),
        new UIPropertyMetadata(false, HandleIsOkButtonChanged));

    public static bool GetIsOkButton(DependencyObject obj)
    {
        return (bool)obj.GetValue(IsOkButtonProperty);
    }

    public static void SetIsOkButton(DependencyObject obj, bool value)
    {
        obj.SetValue(IsOkButtonProperty, value);
    }

    private static void HandleIsOkButtonChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
    {
        // This method is called whenever the property is set.
        // In the next step, this method will subscribe to the button's "Click" event.
    }
}
```

## Step 3 - Subscribe to the parent's event

When the dependency property is set, we should subscribe/unsubscribe to the "Click" event of the parent (only if the parent is, indeed a `Button`).

In this particular example we also need to set the `IsDefault` property to enable/disable to allow the button to close the window when clicked.

```csharp
public static class DialogButtonBehavior
{
    ...

    private static void HandleIsOkButtonChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
    {
        if (obj is Button button)
        {
            bool newValue = (bool)e.NewValue;

            if (newValue)
                button.Click += HandleOkButtonClick;
            else
                button.Click -= HandleOkButtonClick;

            button.IsDefault = newValue;
        }
    }

    private static void HandleOkButtonClick(object sender, RoutedEventArgs e)
    {
        // This method is called when the button is clicked.
        // In the next step, we will implement the wanted behavior here.
    }
}
```

## Step 4 - Implement the behavior

When the button is clicked, the following attached behavior is executed.

In this case, the we need the button to set the `DialogResult` property.

```csharp
public static class DialogButtonBehavior
{
    ...

    private static void HandleIsOkButtonChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
    {
        ...
    }

    private static void HandleOkButtonClick(object sender, RoutedEventArgs e)
    {
        if (sender is not UIElement uiElement)
            return;

        Window parentWindow = Window.GetWindow(uiElement);

        if (parentWindow != null)
            parentWindow.DialogResult = true;
    }
}
```

## Step 5 - Use the attached behavior

Include the namespace and then set the `IsOkButton` dependency property to `true` for that particular button.

```xml
<Window
    xmlns:behaviors="clr-namespace:DustInTheWind.AttachedBehaviorDemo.Behaviors">
    
    ...

    <Button
        Content="OK"
        behaviors:DialogButtonBehavior.IsOkButton="True" />
    
    ...

</Window>
```

## Note

- This technique can be used to avoid writing code in the code-behind class.

- Also, once created, the behavior can be easily used on other controls, without duplicating the logic.
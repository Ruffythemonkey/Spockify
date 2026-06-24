using Microsoft.UI.Xaml;

namespace Spockify.Controls.MediaButton;

public sealed class MediaButtonStateTrigger : StateTriggerBase
{
	public MediaButtonStateTrigger()
	{
		UpdateTrigger();
	}

	public MediaButtonState State
	{
		get => (MediaButtonState)GetValue(StateProperty);
		set => SetValue(StateProperty, value);
	}

	public static readonly DependencyProperty StateProperty =
		DependencyProperty.Register(
			nameof(State),
			typeof(MediaButtonState),
			typeof(MediaButtonStateTrigger),
			new PropertyMetadata(MediaButtonState.Idle, OnChanged));

	public MediaButtonState CurrentState
	{
		get => (MediaButtonState)GetValue(CurrentStateProperty);
		set => SetValue(CurrentStateProperty, value);
	}

	public static readonly DependencyProperty CurrentStateProperty =
		DependencyProperty.Register(
			nameof(CurrentState),
			typeof(MediaButtonState),
			typeof(MediaButtonStateTrigger),
			new PropertyMetadata(MediaButtonState.Idle, OnChanged));

	private static void OnChanged(
		DependencyObject d,
		DependencyPropertyChangedEventArgs e)
	{
		((MediaButtonStateTrigger)d).UpdateTrigger();
	}

	private void UpdateTrigger()
	{
		SetActive(State == CurrentState);
	}
}
# Toast Notification Package

Simple toast notification system for Unity. Shows messages that slide in from the right and fade out after a duration.

## Installation

### Via Git URL
1. Open Unity Package Manager
2. Click + → Add package from git URL
3. Paste: `https://github.com/Doughboy123/Unity-Toast.git`

### Manual
Copy the `com.clevertap.toastnotification` folder into your project's `Packages` directory.

## Usage
```csharp
using CleverTap.ToastNotification;

// Basic usage
ToastManager.Show("Hello!");

// Custom duration (seconds)
ToastManager.Show("This message stays longer", 4f);

// Clear current toast
ToastManager.Clear();
```

## How it works

- Only one toast shows at a time
- New toasts replace existing ones immediately
- Toasts slide in from the right side
- After the duration, they fade out
- No setup required - just call the static methods

## Architecture

The package uses a singleton pattern with `ToastManager` handling the lifecycle of toast notifications. The toast UI is created from a prefab stored in the Resources folder, allowing the package to work without any manual setup.

Components:
- `ToastManager` - Singleton manager that handles showing/hiding toasts
- `ToastNotification` - Individual toast component with animation logic

## Requirements

- Unity 2020.3 or later
- Uses Unity's legacy UI system (Canvas, Image, Text)
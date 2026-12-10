using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;
using TaskFlow.Models;

namespace TaskFlow.Data;

/// Manages the currently selected user and keeps the user state
/// synchronized with browser storage.
public class UserState
{
    // Stores the currently selected user in the application.

    private User? selectedUser;

    /// Event triggered whenever the selected user changes.

    public event Action? OnChange;

    /// Gets or sets the currently selected user.
    /// Notifies subscribed components when the user changes.
    public User? SelectedUser
    {
        get => selectedUser;
        set
        {
            selectedUser = value;
            OnChange?.Invoke();
        }
    }
    public void SetUser(User? user)
    {
        SelectedUser = user;
    }
    public void ClearUser()
    {
        SelectedUser = null;
    }

    /// Restores the previously selected user using the ID
    /// stored in the browser's local storage.
    public async Task RestoreUser(TaskFlowContext db, IJSRuntime js)
    {
        var userId = await js.InvokeAsync<string>("userStorage.getUser");

        if (int.TryParse(userId, out int id))
        {
            var user = await db.Users
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user != null)
            {
                SetUser(user);
            }
            else
            {
                await js.InvokeVoidAsync("userStorage.clearUser");
            }
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;
using TaskFlow.Models;

namespace TaskFlow.Data;

public class UserState
{
    private User? selectedUser;

    public event Action? OnChange;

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

namespace OOP_SOLID.SOLID;

public class UserProfileManager
{
    public UserProfile GetUserProfile()
    {
        // TODO: Получение профиля пользователя с сервера с помощью HttpClient
        return new UserProfile();
    }

    public void SaveUserProfile(UserProfile profile)
    {
        //TODO: Сохранение профиля в локальном хранилище SharedPreference
    }

    public void DisplayUserProfile(UserProfile profile)
    {
        //...
    }
}
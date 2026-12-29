namespace AuraDock.UseCases.Shell;

public interface ITaskbar
{
    // Windows can also show a taskbar on each of the other screens.
    void Hide(bool onAllScreens);
    void Show();
    // The hidden taskbar would still keep its strip at the bottom of the screen.
    void FreeSpace();
    void RestoreSpace();
}

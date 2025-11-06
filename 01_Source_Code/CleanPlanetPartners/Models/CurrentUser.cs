using CleanPlanetPartners.Models;
using System.Collections.Generic;
using System.Windows.Forms;

public static class CurrentUser
{
    public static User User { get; set; }

    public static bool IsAdmin => User?.RoleName == "Администратор";
    public static bool IsManager => User?.RoleName == "Менеджер";
    public static bool IsPartner => User?.RoleName == "Партнер";

    public static bool CanEditPartners => IsAdmin;
    public static bool CanEditMaterials => IsAdmin || IsManager;
    public static bool CanEditServices => IsAdmin || IsManager;
    public static bool CanEditOrders => IsAdmin || IsManager;
    public static bool CanEditSupplies => IsAdmin;
    public static bool CanViewOnly => IsPartner;

    public static void ApplyRoleBasedAccess(Form form)
    {
        if (User == null) return;

        // Общий заголовок для всех форм
        form.Text = $"{form.Text} - {User.RoleName}";

        // Скрываем элементы в зависимости от роли
        foreach (Control control in GetAllControls(form))
        {
            ApplyControlAccess(control);
        }
    }

    private static IEnumerable<Control> GetAllControls(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            yield return control;
            foreach (Control child in GetAllControls(control))
                yield return child;
        }
    }

    private static void ApplyControlAccess(Control control)
    {
        string controlName = control.Name?.ToLower() ?? "";
        string controlText = control.Text?.ToLower() ?? "";

        // Кнопки добавления
        if (controlName.Contains("add") || controlName.Contains("new") ||
            controlText.Contains("добавить") || controlText.Contains("новый"))
        {
            control.Visible = !IsPartner;
            control.Enabled = !IsPartner;
        }

        // Кнопки редактирования/удаления
        if (controlName.Contains("edit") || controlName.Contains("delete") ||
            controlName.Contains("update") || controlText.Contains("редактировать") ||
            controlText.Contains("удалить") || controlText.Contains("изменить"))
        {
            control.Visible = !IsPartner;
            control.Enabled = !IsPartner;
        }

        // Специфичные элементы для партнеров
        if (IsPartner)
        {
            // Партнеры не видят расчет материалов
            if (controlName.Contains("material") && controlName.Contains("calc"))
                control.Visible = false;

            // Партнеры не видят управление поставками
            if (controlName.Contains("suppl") || controlText.Contains("поставк"))
                control.Visible = false;
        }

        // Менеджеры не могут редактировать партнеров
        if (IsManager && (controlName.Contains("partner") &&
            (controlName.Contains("add") || controlName.Contains("edit") || controlName.Contains("delete"))))
        {
            control.Visible = false;
            control.Enabled = false;
        }
    }
}
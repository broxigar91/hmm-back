namespace HmmApp.Application.Common;

public static class ErrorCodes
{
    public const string ValidationError = "VALIDATION_ERROR";
    public const string InvalidCurrentPassword = "INVALID_CURRENT_PASSWORD";
    public const string InvalidAvatarFile = "INVALID_AVATAR_FILE";
    public const string AssigneeNotHomeMember = "ASSIGNEE_NOT_HOME_MEMBER";
    public const string DuplicateIngredient = "DUPLICATE_INGREDIENT";
    public const string InvalidIngredientAmount = "INVALID_INGREDIENT_AMOUNT";
    public const string InvalidCredentials = "INVALID_CREDENTIALS";
    public const string Unauthorized = "UNAUTHORIZED";
    public const string NotHomeMember = "NOT_HOME_MEMBER";
    public const string EconomyAccessDenied = "ECONOMY_ACCESS_DENIED";
    public const string NotFound = "NOT_FOUND";
    public const string UserNotFound = "USER_NOT_FOUND";
    public const string ProductNotFound = "PRODUCT_NOT_FOUND";
    public const string EmailAlreadyExists = "EMAIL_ALREADY_EXISTS";
    public const string UserAlreadyMember = "USER_ALREADY_MEMBER";
    public const string MemberHasAssignedTasks = "MEMBER_HAS_ASSIGNED_TASKS";
    public const string CannotRemoveLastMember = "CANNOT_REMOVE_LAST_MEMBER";
    public const string EconomyAlreadyExists = "ECONOMY_ALREADY_EXISTS";
    public const string ProductInUse = "PRODUCT_IN_USE";
    public const string PushNotConfigured = "PUSH_NOT_CONFIGURED";
    public const string InternalError = "INTERNAL_ERROR";
}

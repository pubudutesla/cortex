# Jackpots.Authentication — Cortex Architecture Map
> Generated 2026-04-14 08:42 UTC by Cortex

## At a Glance
| | |
|---|---|
| Project classes | 138 |
| Interfaces | 0 |
| Methods (project) | 650 |
| API endpoints | 32 |
| Relationships | 2446 |
| Layers | API, Application, Infrastructure, Other |

## Detected Architectural Patterns
### Clean Architecture
_Layered separation of concerns — each layer depends only inward._

- API layer present
- Application layer present
- Infrastructure layer present

### CQRS / MediatR
_Commands and queries are handled by dedicated handler classes._

- 3 handler(s)
- 0 command(s)
- 0 quer(ies)

### FluentValidation
_Input validation via AbstractValidator<T> subclasses._

- 30 validator(s): ChangePasswordRequestValidator, ForgotPasswordRequestValidator, LoginRequestValidator, LogoutRequestValidator

### Repository Pattern + Entity Framework
_Data access is abstracted behind repository interfaces._

- 5 repositor(ies)
- DbContext: AuthDbContext
- DbContext: IdentityDbContext
- DbContext: DbContext
- DbContext: ICurrentUserContext
- DbContext: CurrentUserContext
- DbContext: JwtBearerChallengeContext
- DbContext: AuthorizationHandlerContext
- DbContext: ResilienceHandlerContext

### Modular DI
_Dependency injection is organised into self-contained modules._

- 3 module(s): DatabaseModule, QuartzModule, FreeTextJackpotModule

### God Class Warning
_Classes with 5+ injected dependencies are harder to test and maintain._

- AuthService (10 deps)
- UserService (9 deps)
- RoleService (8 deps)
- IdentityService (7 deps)
- TwoFactorAuthenticationService (7 deps)

## Layer Breakdown
### API
- **AuthenticationsController** `controller` — `Jackpots.Authentication.API.Controllers`
  - File: `src/Jackpots.Authentication.API/Controllers/AuthenticationsController.cs`
- **DependencyInjectionSetup** `other` — `Jackpots.Authentication.API.Setup`
  - File: `src/Jackpots.Authentication.API/Setup/DependencyInjectionSetup.cs`
- **DevController** `controller` — `Jackpots.Authentication.API.Controllers`
  - File: `src/Jackpots.Authentication.API/Controllers/DevController.cs`
- **Exceptions** `other` — `JackPots.TT.Authentication.API.Resources`
  - File: `src/Jackpots.Authentication.API/Resources/Exceptions.Designer.cs`
- **PermissionsController** `controller` — `Jackpots.Authentication.API.Controllers`
  - File: `src/Jackpots.Authentication.API/Controllers/PermissionsController.cs`
- **RolesController** `controller` — `Jackpots.Authentication.API.Controllers`
  - File: `src/Jackpots.Authentication.API/Controllers/RolesController.cs`
- **TwoFactorAuthenticationController** `controller` — `Jackpots.Authentication.API.Controllers`
  - File: `src/Jackpots.Authentication.API/Controllers/TwoFactorAuthenticationController.cs`
- **UsersController** `controller` — `Jackpots.Authentication.API.Controllers`
  - File: `src/Jackpots.Authentication.API/Controllers/UsersController.cs`
- **WebAppBuilder** `other` — `Jackpots.Authentication.API.Setup`
  - File: `src/Jackpots.Authentication.API/Setup/WebAppBuilder.cs`

### Application
- **AddRoleToUserRequest** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/AddRoleToUserRequest.cs`
- **AddRoleToUserRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.UserValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/UserValidators/AddRoleToUserRequestValidator.cs`
- **AddRoleToUserResponse** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/AddRoleToUserResponse.cs`
- **ApiErrorCode** `other` — `Jackpots.Authentication.Application.Exceptions`
  - File: `src/Jackpots.Authentication.Application/Exceptions/ApiErrorCode.cs`
- **AuthService** `service` — `Jackpots.Authentication.Application.Services`
  - File: `src/Jackpots.Authentication.Application/Services/AuthService.cs`
- **BaseMapper** `dto` — `Jackpots.Authentication.Application.Models`
  - File: `src/Jackpots.Authentication.Application/Models/BaseMapper.cs`
- **ChangePasswordRequest** `dto` — `Jackpots.Authentication.Application.Models.Auth`
  - File: `src/Jackpots.Authentication.Application/Models/Auth/ChangePasswordRequest.cs`
- **ChangePasswordRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.AuthenticationValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/AuthenticationValidators/ChangePasswordRequestValidator.cs`
- **ChangePasswordResponse** `dto` — `Jackpots.Authentication.Application.Models.Auth`
  - File: `src/Jackpots.Authentication.Application/Models/Auth/ChangePasswordResponse.cs`
- **ClaimService** `service` — `Jackpots.Authentication.Application.Services`
  - File: `src/Jackpots.Authentication.Application/Services/ClaimService.cs`
- **ClaimValues** `dto` — `Jackpots.Authentication.Application.Models.Permission`
  - File: `src/Jackpots.Authentication.Application/Models/Permission/ClaimValues.cs`
- **CreatePermissionRequest** `dto` — `Jackpots.Authentication.Application.Models.Permission`
  - File: `src/Jackpots.Authentication.Application/Models/Permission/CreatePermissionRequest.cs`
- **CreatePermissionRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.PermissionValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/PermissionValidators/CreatePermissionRequestValidator.cs`
- **CreatePermissionResponse** `dto` — `Jackpots.Authentication.Application.Models.Permission`
  - File: `src/Jackpots.Authentication.Application/Models/Permission/CreatePermissionResponse.cs`
- **CreateRoleRequest** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/CreateRoleRequest.cs`
- **CreateRoleRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.RoleValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/RoleValidators/CreateRoleRequestValidator.cs`
- **CreateRoleResponse** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/CreateRoleResponse.cs`
- **CreateRoleWithUsersRequest** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/CreateRoleWithUsersRequest.cs`
- **CreateRoleWithUsersRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.RoleValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/RoleValidators/CreateRoleWithUsersRequestValidator.cs`
- **CreateRoleWithUsersResponse** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/CreateRoleWithUsersResponse.cs`
- **CreateUserRequest** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/CreateUserRequest.cs`
- **CreateUserRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.UserValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/UserValidators/CreateUserRequestValidator.cs`
- **CreateUserResponse** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/CreateUserResponse.cs`
- **DateTimeProvider** `other` — `Jackpots.Authentication.Application.Services`
  - File: `src/Jackpots.Authentication.Application/Services/DateTimeProvider.cs`
- **DeleteRoleRequest** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/DeleteRoleRequest.cs`
- **DeleteRoleRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.RoleValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/RoleValidators/DeleteRoleRequestValidator.cs`
- **DeleteRoleResponse** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/DeleteRoleResponse.cs`
- **DeleteUserRequest** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/DeleteUserRequest.cs`
- **DeleteUserRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.UserValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/UserValidators/DeleteUserRequestValidator.cs`
- **DeleteUserResponse** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/DeleteUserResponse.cs`
- **Disable2FARequest** `dto` — `Jackpots.Authentication.Application.Models.TFA`
  - File: `src/Jackpots.Authentication.Application/Models/TFA/Disable2FARequest.cs`
- **Disable2FARequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.TFAValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/TFAValidators/Disable2FARequestValidator.cs`
- **Disable2FAResponse** `dto` — `Jackpots.Authentication.Application.Models.TFA`
  - File: `src/Jackpots.Authentication.Application/Models/TFA/Disable2FAResponse.cs`
- **ForgotPasswordRequest** `dto` — `Jackpots.Authentication.Application.Models.Auth`
  - File: `src/Jackpots.Authentication.Application/Models/Auth/ForgotPasswordRequest.cs`
- **ForgotPasswordRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.AuthenticationValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/AuthenticationValidators/ForgotPasswordRequestValidator.cs`
- **ForgotPasswordResponse** `dto` — `Jackpots.Authentication.Application.Models.Auth`
  - File: `src/Jackpots.Authentication.Application/Models/Auth/ForgotPasswordResponse.cs`
- **GetByUserExternalIdRequest** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/GetByUserExternalIdRequest.cs`
- **GetByUserExternalIdRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.UserValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/UserValidators/GetByUserExternalIdRequestValidator.cs`
- **GetRoleByIdRequest** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/GetRoleByIdRequest.cs`
- **GetRoleByIdRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.RoleValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/RoleValidators/GetRoleByIdRequestValidator.cs`
- **GetRolesRequest** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/GetRolesRequest.cs`
- **GetUserByRoleIdRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.RoleValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/RoleValidators/GetUserByRoleIdRequestValidator.cs`
- **GetUserByUsernameRequest** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/GetUserByUsernameRequest.cs`
- **GetUserByUsernameRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.UserValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/UserValidators/GetUserByUsernameRequestValidator.cs`
- **GetUserRolesRequest** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/GetUserRolesRequest.cs`
- **GetUserRolesRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.UserValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/UserValidators/GetUserRolesRequestValidator.cs`
- **GetUsersByRoleIdRequest** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/GetUsersByRoleIdRequest.cs`
- **GetUserUniqueIdRequest** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/GetUserUniqueIdRequest.cs`
- **GetUserUniqueIdResponse** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/GetUserUniqueIdResponse.cs`
- **IdentityService** `service` — `Jackpots.Authentication.Application.Services`
  - File: `src/Jackpots.Authentication.Application/Services/IdentityService.cs`
- **InvalidPasswordTokenException** `other` — `Jackpots.Authentication.Application.Exceptions`
  - File: `src/Jackpots.Authentication.Application/Exceptions/InvalidPasswordTokenException.cs`
- **InvalidTokenException** `other` — `Jackpots.Authentication.Application.Exceptions`
  - File: `src/Jackpots.Authentication.Application/Exceptions/InvalidTokenException.cs`
- **LockingModel** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/LockingModel.cs`
- **LockUserRequest** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/LockUserRequest.cs`
- **LockUserRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.UserValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/UserValidators/LockUserRequestValidator.cs`
- **LockUserResponse** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/LockUserResponse.cs`
- **Login2FARequest** `dto` — `Jackpots.Authentication.Application.Models.TFA`
  - File: `src/Jackpots.Authentication.Application/Models/TFA/Login2FARequest.cs`
- **Login2FARequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.TFAValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/TFAValidators/Login2FARequestValidator.cs`
- **LoginFailedException** `other` — `Jackpots.Authentication.Application.Exceptions`
  - File: `src/Jackpots.Authentication.Application/Exceptions/LoginFailedException.cs`
- **LoginRequest** `dto` — `Jackpots.Authentication.Application.Models.Auth`
  - File: `src/Jackpots.Authentication.Application/Models/Auth/LoginRequest.cs`
- **LoginRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.AuthenticationValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/AuthenticationValidators/LoginRequestValidator.cs`
- **LoginResponse** `dto` — `Jackpots.Authentication.Application.Models.Auth`
  - File: `src/Jackpots.Authentication.Application/Models/Auth/LoginResponse.cs`
- **LogoutRequest** `dto` — `Jackpots.Authentication.Application.Models.Auth`
  - File: `src/Jackpots.Authentication.Application/Models/Auth/LogoutRequest.cs`
- **LogoutRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.AuthenticationValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/AuthenticationValidators/LogoutRequestValidator.cs`
- **LogoutResponse** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/LogoutResponse.cs`
- **ModuleClaim** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/ModuleClaim.cs`
- **PasswordsNotMatchedException** `other` — `Jackpots.Authentication.Application.Exceptions`
  - File: `src/Jackpots.Authentication.Application/Exceptions/PasswordsNotMatchedException.cs`
- **PermissionDto** `dto` — `Jackpots.Authentication.Application.Models.Permission`
  - File: `src/Jackpots.Authentication.Application/Models/Permission/PermissionDto.cs`
- **PermissionGroup** `dto` — `Jackpots.Authentication.Application.Models.Permission`
  - File: `src/Jackpots.Authentication.Application/Models/Permission/PermissionGroup.cs`
- **PermissionService** `service` — `Jackpots.Authentication.Application.Services`
  - File: `src/Jackpots.Authentication.Application/Services/PermissionService.cs`
- **PermissionValidator** `validator` — `Jackpots.Authentication.Application.Validations.PermissionValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/PermissionValidators/CreatePermissionRequestValidator.cs`
- **RefreshTokenRequest** `dto` — `Jackpots.Authentication.Application.Models.Auth`
  - File: `src/Jackpots.Authentication.Application/Models/Auth/RefreshTokenRequest.cs`
- **RefreshTokenRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.AuthenticationValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/AuthenticationValidators/RefreshTokenRequestValidator.cs`
- **RefreshTokenResponse** `dto` — `Jackpots.Authentication.Application.Models.Auth`
  - File: `src/Jackpots.Authentication.Application/Models/Auth/RefreshTokenResponse.cs`
- **ResetPasswordRequest** `dto` — `Jackpots.Authentication.Application.Models.Auth`
  - File: `src/Jackpots.Authentication.Application/Models/Auth/ResetPasswordRequest.cs`
- **ResetPasswordRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.AuthenticationValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/AuthenticationValidators/ResetPasswordRequestValidator.cs`
- **ResetPasswordResponse** `dto` — `Jackpots.Authentication.Application.Models.Auth`
  - File: `src/Jackpots.Authentication.Application/Models/Auth/ResetPasswordResponse.cs`
- **RevokeTokenRequest** `dto` — `Jackpots.Authentication.Application.Models.Auth`
  - File: `src/Jackpots.Authentication.Application/Models/Auth/RevokeTokenRequest.cs`
- **RevokeTokenRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.AuthenticationValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/AuthenticationValidators/RevokeTokenRequestValidator.cs`
- **RevokeTokenResponse** `dto` — `Jackpots.Authentication.Application.Models.Auth`
  - File: `src/Jackpots.Authentication.Application/Models/Auth/RevokeTokenResponse.cs`
- **RoleDto** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/RoleDto.cs`
- **RoleHasUsersException** `other` — `Jackpots.Authentication.Application.Exceptions`
  - File: `src/Jackpots.Authentication.Application/Exceptions/RoleHasUsersException.cs`
- **RoleService** `service` — `Jackpots.Authentication.Application.Services`
  - File: `src/Jackpots.Authentication.Application/Services/RoleService.cs`
- **RoleWithClaims** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/RoleWithClaims.cs`
- **SessionExpiredException** `other` — `Jackpots.Authentication.Application.Exceptions`
  - File: `src/Jackpots.Authentication.Application/Exceptions/SessionExpiredException.cs`
- **Setup2FARequest** `dto` — `Jackpots.Authentication.Application.Models.TFA`
  - File: `src/Jackpots.Authentication.Application/Models/TFA/Setup2FARequest.cs`
- **Setup2FARequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.TFAValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/TFAValidators/Setup2FARequestValidator.cs`
- **Setup2FAResponse** `dto` — `Jackpots.Authentication.Application.Models.TFA`
  - File: `src/Jackpots.Authentication.Application/Models/TFA/Setup2FAResponse.cs`
- **TokenCreationException** `other` — `Jackpots.Authentication.Application.Exceptions`
  - File: `src/Jackpots.Authentication.Application/Exceptions/TokenCreationException.cs`
- **TokenRefreshLimitExceededException** `other` — `Jackpots.Authentication.Application.Exceptions`
  - File: `src/Jackpots.Authentication.Application/Exceptions/TokenRefreshLimitExceededException.cs`
- **TwoFactorAuthenticationService** `service` — `Jackpots.Authentication.Application.Services`
  - File: `src/Jackpots.Authentication.Application/Services/TwoFactorAuthenticationService.cs`
- **UnlockUserRequest** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/UnlockUserRequest.cs`
- **UnlockUserRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.UserValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/UserValidators/UnlockUserRequestValidator.cs`
- **UnlockUserResponse** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/UnlockUserResponse.cs`
- **UpdatePermissionRequest** `dto` — `Jackpots.Authentication.Application.Models.Permission`
  - File: `src/Jackpots.Authentication.Application/Models/Permission/UpdatePermissionRequest.cs`
- **UpdatePermissionRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.PermissionValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/PermissionValidators/UpdatePermissionRequestValidator.cs`
- **UpdatePermissionResponse** `dto` — `Jackpots.Authentication.Application.Models.Permission`
  - File: `src/Jackpots.Authentication.Application/Models/Permission/UpdatePermissionResponse.cs`
- **UpdateRoleRequest** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/UpdateRoleRequest.cs`
- **UpdateRoleRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.RoleValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/RoleValidators/UpdateRoleRequestValidator.cs`
- **UpdateRoleResponse** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/UpdateRoleResponse.cs`
- **UpdateUserRequest** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/UpdateUserRequest.cs`
- **UpdateUserRequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.UserValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/UserValidators/UpdateUserRequestValidator.cs`
- **UpdateUserResponse** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/UpdateUserResponse.cs`
- **UserAccessToken** `dto` — `Jackpots.Authentication.Application.Models.Auth`
  - File: `src/Jackpots.Authentication.Application/Models/Auth/UserAccessToken.cs`
- **UserAssignmentError** `dto` — `Jackpots.Authentication.Application.Models.Role`
  - File: `src/Jackpots.Authentication.Application/Models/Role/UserAssignmentError.cs`
- **UserDto** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/UserDto.cs`
- **UserExtension** `other` — `Jackpots.Authentication.Application.Extensions`
  - File: `src/Jackpots.Authentication.Application/Extensions/UserExtension.cs`
- **UserService** `service` — `Jackpots.Authentication.Application.Services`
  - File: `src/Jackpots.Authentication.Application/Services/UserService.cs`
- **UserWithRolesDto** `dto` — `Jackpots.Authentication.Application.Models.User`
  - File: `src/Jackpots.Authentication.Application/Models/User/UserWithRolesDto.cs`
- **Verify2FARequest** `dto` — `Jackpots.Authentication.Application.Models.TFA`
  - File: `src/Jackpots.Authentication.Application/Models/TFA/Verify2FARequest.cs`
- **Verify2FARequestValidator** `validator` — `Jackpots.Authentication.Application.Validations.TFAValidators`
  - File: `src/Jackpots.Authentication.Application/Validations/TFAValidators/Verify2FARequestValidator.cs`
- **Verify2FAResponse** `dto` — `Jackpots.Authentication.Application.Models.TFA`
  - File: `src/Jackpots.Authentication.Application/Models/TFA/Verify2FAResponse.cs`

### Infrastructure
- **AuthDbContext** `other` — `Jackpots.Authentication.Infrastructure.Persistence`
  - File: `src/Jackpots.Authentication.Infrastructure/Persistence/AuthDbContext.cs`
- **EfCoreRepository** `repository` — `Jackpots.Authentication.Infrastructure.Persistence`
  - File: `src/Jackpots.Authentication.Infrastructure/Persistence/EfCoreRepository.cs`
- **MailService** `service` — `Jackpots.Authentication.Infrastructure.MailServices`
  - File: `src/Jackpots.Authentication.Infrastructure/MailServices/MailService.cs`
- **MailTemplateProvider** `other` — `Jackpots.Authentication.Infrastructure.MailTemplates`
  - File: `src/Jackpots.Authentication.Infrastructure/MailTemplates/MailTemplateProvider.cs`
- **PermissionConfiguration** `other` — `Jackpots.Authentication.Infrastructure.Configuration`
  - File: `src/Jackpots.Authentication.Infrastructure/Configuration/PermissionConfiguration.cs`
- **RoleClaimConfiguration** `other` — `Jackpots.Authentication.Infrastructure.Configuration`
  - File: `src/Jackpots.Authentication.Infrastructure/Configuration/RoleClaimConfiguration.cs`
- **RoleConfiguration** `other` — `Jackpots.Authentication.Infrastructure.Configuration`
  - File: `src/Jackpots.Authentication.Infrastructure/Configuration/RoleConfiguration.cs`
- **UserConfiguration** `other` — `Jackpots.Authentication.Infrastructure.Configuration`
  - File: `src/Jackpots.Authentication.Infrastructure/Configuration/UserConfiguration.cs`
- **UserSessionConfiguration** `other` — `Jackpots.Authentication.Infrastructure.Configuration`
  - File: `src/Jackpots.Authentication.Infrastructure/Configuration/UserSessionConfiguration.cs`
- **UserTokenConfiguration** `other` — `Jackpots.Authentication.Infrastructure.Configuration`
  - File: `src/Jackpots.Authentication.Infrastructure/Configuration/UserTokenConfiguration.cs`

### Other
- **BaseEntity** `entity` — `Jackpots.Authentication.Entity`
  - File: `src/Jackpots.Authentication.Entity/BaseEntity.cs`
- **Permission** `other` — `Jackpots.Authentication.Entity`
  - File: `src/Jackpots.Authentication.Entity/Permission.cs`
- **Role** `other` — `Jackpots.Authentication.Entity`
  - File: `src/Jackpots.Authentication.Entity/Role.cs`
- **RoleClaim** `other` — `Jackpots.Authentication.Entity`
  - File: `src/Jackpots.Authentication.Entity/RoleClaim.cs`
- **User** `other` — `Jackpots.Authentication.Entity`
  - File: `src/Jackpots.Authentication.Entity/User.cs`
- **UserSession** `other` — `Jackpots.Authentication.Entity`
  - File: `src/Jackpots.Authentication.Entity/UserSession.cs`
- **UserToken** `other` — `Jackpots.Authentication.Entity`
  - File: `src/Jackpots.Authentication.Entity/UserToken.cs`

## API Endpoints
| Method | Name | Controller | Route |
|---|---|---|---|
| `DELETE` | Delete | RolesController |  |
| `DELETE` | DeleteUser | UsersController |  |
| `GET` | GetAllActiveInactiveUsers | UsersController | all |
| `GET` | GetAllUsers | UsersController |  |
| `GET` | GetById | RolesController | {roleId} |
| `GET` | GetPermissions | PermissionsController |  |
| `GET` | GetRoles | RolesController |  |
| `GET` | GetUserByUserExternalId | UsersController | {userExternalId:guid} |
| `GET` | GetUserRolesAsync | UsersController | {userExternalId}/roles |
| `GET` | GetUsersByRoleId | RolesController | {roleId}/users |
| `GET` | Setup2FAAsync | TwoFactorAuthenticationController | {username}/setup |
| `POST` | AddRoleToUserAsync | UsersController | {userExternalId}/roles |
| `POST` | ChangePassword | AuthenticationsController | change-password |
| `POST` | Create | PermissionsController |  |
| `POST` | Create | RolesController |  |
| `POST` | CreateUser | UsersController |  |
| `POST` | CreateWithUsers | RolesController | with-users |
| `POST` | ForgotPassword | AuthenticationsController | forgot-password |
| `POST` | GenerateResetToken | DevController | generate-reset-token/{username} |
| `POST` | Login | AuthenticationsController | login |
| `POST` | Login2FAAsync | TwoFactorAuthenticationController | login |
| `POST` | Logout | AuthenticationsController | logout |
| `POST` | RefreshToken | AuthenticationsController | refresh-token |
| `POST` | ResetPassword | AuthenticationsController | reset-password |
| `POST` | RevokeToken | AuthenticationsController | revoke-token |
| `PUT` | Disable2FAAsync | TwoFactorAuthenticationController | disable |
| `PUT` | LockUser | UsersController | lock-user |
| `PUT` | UnlockUser | UsersController | unlock-user |
| `PUT` | Update | PermissionsController |  |
| `PUT` | Update | RolesController |  |
| `PUT` | UpdateUser | UsersController |  |
| `PUT` | Verify2FAAsync | TwoFactorAuthenticationController | verify |

## Dependency Hotspots
_Classes injected most often — changing these has the widest blast radius._

| Class | Injected into |
|---|---|
| string | 13 class(es) |
| ILoggerFactory | 8 class(es) |
| IConfiguration | 8 class(es) |
| bool | 7 class(es) |
| User> | 6 class(es) |
| IDateTimeProvider | 6 class(es) |
| ICurrentUserContext | 6 class(es) |
| User> | 4 class(es) |
| Role> | 4 class(es) |
| IServiceProvider | 3 class(es) |

---
_Generated by [Cortex](https://github.com/your-org/cortex) — Codebase Intelligence Engine_

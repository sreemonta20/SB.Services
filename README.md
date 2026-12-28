# SBERP.Services
Personal ERP Project built on .NET 9


## Local passwords and keys
Passwords and the JWT key are shown as `*****` in `appsettings.json`; the real values are not in this repository. Locally each app reads `SB.Web\Docs\Secrets\<app>.json` (or the folder in `SBERP_SECRETS_DIR`), with flat keys such as `"AppSettings:JWT:Key"`. On a server use environment variables or Azure Key Vault. The JWT key must be the same for Security, HumanResources and Gateway.

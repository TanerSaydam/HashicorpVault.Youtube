using VaultSharp;
using VaultSharp.V1.AuthMethods;
using VaultSharp.V1.AuthMethods.Token;

var builder = WebApplication.CreateBuilder(args);

string token = "root";
string vaultUri = "http://127.0.0.1:8200";

IAuthMethodInfo authMethod = new TokenAuthMethodInfo(token);
var vaultClientSettings = new VaultClientSettings(vaultUri, authMethod);
IVaultClient vaultClient = new VaultClient(vaultClientSettings);

var secret = await vaultClient.V1.Secrets.KeyValue.V2.ReadSecretAsync(
    path: "app1/config",
    mountPoint: "secrets");

Console.WriteLine("ConnectionString: {0}", secret.Data.Data["ConnectionString"]);
Console.WriteLine("JWT Issue: {0}", secret.Data.Data["JWT::Issuer"]);
Console.WriteLine("JWT Audience: {0}", secret.Data.Data["JWT::Audience"]);

var app = builder.Build();



app.Run();

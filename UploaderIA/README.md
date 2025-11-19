# UploaderIA

Projeto .NET Worker que observa uma pasta local e envia arquivos para uma API. (Target: `net9.0`)

Principais características:
- Monitora a pasta configurada (`App:WatchFolder`).
- Aceita apenas extensões: `.xml`, `.txt`, `.zip`, `.rar`.
- Envia via `POST` multipart/form-data para `App:ApiUrl`.
- Move arquivos processados para `App:ProcessedFolder` ou com erro para `App:ErrorFolder`.

Como rodar (PowerShell):

1. Build e run em modo desenvolvedor:

```powershell
cd "c:\Estudo IA\UploaderIA"
dotnet run --project .\UploaderIA.csproj
```

2. Publicar para produção:

```powershell
dotnet publish -c Release -o .\publish
```

3. (Opcional) Instalar como serviço do Windows — exemplo rápido:

```powershell
# publicar e então criar serviço (ajuste paths conforme necessário)
$exe = "C:\Estudo IA\UploaderIA\publish\UploaderIA.exe"
sc.exe create UploaderIA binPath= "$exe" start= auto
sc.exe start UploaderIA
```

Configuração: edite `appsettings.json` (ou use `appsettings.Production.json`) e ajuste `App:WatchFolder` e `App:ApiUrl`.

Observações:
- Para APIs que requerem autenticação, preencha `ApiKey` em `appsettings.json`.
- O Worker faz scan periódico para pegar arquivos perdidos por eventos.
 - O projeto tem target `net9.0`. Garanta que o SDK .NET 9 esteja instalado para build/produção.

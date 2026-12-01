# FitNutri

Repositório unificado do FitNutri. Ele contém uma aplicação web, uma API em ASP.NET Core e dois projetos de testes automatizados com Selenium e NUnit.

## Estrutura do repositório

- `FitNutri_Web/`: páginas e arquivos HTML, CSS e JavaScript do site.
- `FitNutri.API/`: API ASP.NET Core em C# e migrations do Entity Framework Core.
- `FitNutri.Testes/FitNutri.TestesSexta/`: testes Selenium do cadastro e das validações do formulário.
- `TesteDeSoftwer/`: teste Selenium do fluxo de login, edição e restauração do perfil e saída da conta.

O repositório não contém um arquivo de solução `.sln`. Por isso, os comandos abaixo apontam diretamente para cada arquivo `.csproj`.

## O que instalar

Antes de começar, instale:

- Git;
- .NET SDK 10;
- PostgreSQL;
- Google Chrome;
- Visual Studio Code com a extensão Live Server.

## Clonar o repositório

Abra o PowerShell ou o terminal e execute:

```powershell
git clone https://github.com/lucasrdrs/FitNutri.git
cd FitNutri
```

## Preparar a API

A API precisa de um banco PostgreSQL e de configurações locais para a conexão e para assinar tokens JWT. Esses valores não estão incluídos no repositório. Crie um banco de dados no PostgreSQL e ajuste o exemplo abaixo para usar o nome do banco, o usuário e a senha configurados no seu computador.

Na pasta raiz do repositório, execute no PowerShell:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=fitnutri;Username=postgres;Password=SUA_SENHA" --project .\FitNutri.API\br.com.FitNutri.csproj

$key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
dotnet user-secrets set "Jwt:Key" $key --project .\FitNutri.API\br.com.FitNutri.csproj
dotnet user-secrets set "Jwt:Issuer" "FitNutri.API" --project .\FitNutri.API\br.com.FitNutri.csproj
dotnet user-secrets set "Jwt:Audience" "FitNutri.Web" --project .\FitNutri.API\br.com.FitNutri.csproj
```

Troque `SUA_SENHA` pela senha do PostgreSQL. O comando PowerShell gera uma chave JWT local com 32 bytes e a guarda nos User Secrets do .NET. Não publique nem compartilhe esses valores.

Para aplicar ao banco as migrations que já estão no projeto, instale a ferramenta do Entity Framework Core uma vez, se ainda não a tiver:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.12
```

Depois, na raiz do repositório, execute:

```powershell
dotnet ef database update --project .\FitNutri.API\br.com.FitNutri.csproj
```

Para iniciar a API usando os endereços locais definidos no repositório:

```powershell
dotnet run --project .\FitNutri.API\br.com.FitNutri.csproj --launch-profile https
```

O perfil HTTPS usa `https://localhost:7046` e também disponibiliza HTTP em `http://localhost:5293`. O front-end está configurado para chamar a API pelo endereço HTTPS.

## Iniciar o site

Abra a pasta `FitNutri_Web` no Visual Studio Code. No Explorer do VS Code, abra `telas/login.html` e clique em **Go Live** para iniciar o Live Server. Os testes procuram as páginas em endereços como `http://127.0.0.1:5500/telas/cadastro.html`; mantenha o Live Server na porta 5500 ou ajuste as URLs nos arquivos de teste.

Deixe o terminal da API em execução enquanto estiver testando funcionalidades que chamam o servidor.

## Executar os testes automatizados

Os testes usam Selenium com Chrome e NUnit. Abra outro terminal na pasta raiz do repositório. O comando `dotnet test` restaura os pacotes, compila o projeto de teste e executa os casos:

### Testes de cadastro

```powershell
dotnet test .\FitNutri.Testes\FitNutri.TestesSexta\FitNutri.TestesSexta.csproj
```

Esse projeto contém cenários para cadastro válido, senhas diferentes, e-mail obrigatório vazio e senha menor que o mínimo. O cenário de cadastro válido chama a API e cria uma conta no banco. Use um banco de desenvolvimento/teste, pois os dados criados permanecem nele.

### Teste de login e perfil

```powershell
dotnet test .\TesteDeSoftwer\FitNutri.TestesSelenium.csproj
```

Esse teste abre a tela de login, verifica o botão para mostrar e ocultar a senha, acessa um perfil, acrescenta “Silva” ao nome, salva a alteração, restaura o nome original e sai da conta. Ele precisa de uma conta de teste já cadastrada, com perfil preenchido. No arquivo `TesteDeSoftwer/UnitTest1.cs`, substitua os dados de login fixos por credenciais de teste válidas no seu banco local. Não coloque senhas pessoais ou de produção no código.

## Observações

- Inicie o PostgreSQL, a API e o Live Server antes de executar os cenários que dependem deles.
- Os testes são automatizados de interface: eles controlam uma janela do Chrome e verificam o comportamento do site. Não são testes unitários isolados da API.
- Os dois projetos de teste são independentes. Execute o comando do projeto que deseja testar; não há uma solução única na raiz para executar ambos.

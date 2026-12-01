using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

public class UnitTest1
{
    [Test]
    public void DeveFazerLoginEditarPerfilRestaurarNomeESair()
    {
        RegistroDeTeste.Etapa("Iniciando o teste completo.");

        try
        {
            using IWebDriver navegador = new ChromeDriver();

            RegistroDeTeste.Etapa("Abrindo a página de login.");
            navegador.Navigate().GoToUrl(
                "http://127.0.0.1:5500/telas/login.html"
            );

            Thread.Sleep(1000);

            ((IJavaScriptExecutor)navegador).ExecuteScript(
                "window.localStorage.removeItem('fitnutri.email');"
            );
            navegador.Navigate().Refresh();

            Thread.Sleep(1000);


            RegistroDeTeste.Etapa("Localizando os campos de login.");
            IWebElement campoEmail =
                navegador.FindElement(By.Id("email"));
            IWebElement campoSenha =
                navegador.FindElement(By.Id("password"));
            IWebElement botaoMostrarSenha =
                navegador.FindElement(By.Id("toggleLoginPassword"));
            IWebElement lembrarEmail =
                navegador.FindElement(By.Id("rememberMe"));


            RegistroDeTeste.Etapa("Preenchendo o e-mail.");
            EscreverDevagar(campoEmail, "lucas@teste.com", 250);

            RegistroDeTeste.Etapa("Preenchendo a senha.");
            EscreverDevagar(campoSenha, "Lucas123@", 250);


            RegistroDeTeste.Etapa("Testando a visualização da senha.");
            botaoMostrarSenha.Click();
            Thread.Sleep(500);

            Assert.That(
                campoSenha.GetAttribute("type"),
                Is.EqualTo("text"),
                "A senha deveria estar visível."
            );

            botaoMostrarSenha.Click();
            Thread.Sleep(500);

            Assert.That(
                campoSenha.GetAttribute("type"),
                Is.EqualTo("password"),
                "A senha deveria voltar a ficar oculta."
            );


            RegistroDeTeste.Etapa("Marcando Lembrar e-mail.");
            lembrarEmail.Click();

            Assert.That(
                lembrarEmail.Selected,
                Is.True,
                "A opção Lembrar e-mail deveria estar marcada."
            );

            RegistroDeTeste.Etapa("Clicando no botão Entrar.");
            IWebElement botaoEntrar =
                navegador.FindElement(
                    By.CssSelector("button[type='submit']")
                );

            Assert.That(
                botaoEntrar.Enabled,
                Is.True,
                "O botão Entrar deveria estar habilitado."
            );

            botaoEntrar.Click();

            RegistroDeTeste.Etapa("Aguardando a conclusão do login.");
            Thread.Sleep(5000);

            RegistroDeTeste.Sucesso("Login concluído.");


            RegistroDeTeste.Etapa("Aguardando a segunda tela após o login.");
            Thread.Sleep(3000);


            RegistroDeTeste.Etapa("Clicando no botão Meu perfil.");
            IWebElement botaoMeuPerfil = navegador.FindElement(
                By.CssSelector("a[href*='meu-perfil.html']")
            );

            botaoMeuPerfil.Click();
            Thread.Sleep(3000);


            RegistroDeTeste.Etapa("Clicando em Editar perfil.");
            IWebElement botaoEditar =
                navegador.FindElement(By.Id("botaoEditar"));

            Assert.That(
                botaoEditar.Displayed,
                Is.True,
                "A página Meu perfil não abriu."
            );

            botaoEditar.Click();
            Thread.Sleep(1000);


            IWebElement campoNomeUsuario =
                navegador.FindElement(By.Id("u-nome"));

            IWebElement campoNomeNutricionista =
                navegador.FindElement(By.Id("n-nome"));

            string idCampoNome =
                campoNomeUsuario.Displayed ? "u-nome" : "n-nome";


            IWebElement campoNome =
                navegador.FindElement(By.Id(idCampoNome));

            string nomeOriginal =
                campoNome.GetAttribute("value")?.Trim() ?? string.Empty;

            Assert.That(
                nomeOriginal,
                Is.Not.Empty,
                "O campo Nome completo está vazio."
            );

            string nomeComSilva = nomeOriginal + " Silva";

            RegistroDeTeste.Etapa(
                "Posicionando o cursor no final do nome."
            );
            campoNome.Click();

            campoNome.SendKeys(Keys.End);

            RegistroDeTeste.Etapa(
                "Digitando Silva como último nome, letra por letra."
            );
            EscreverDevagar(campoNome, " Silva", 250);

            Assert.That(
                campoNome.GetAttribute("value"),
                Is.EqualTo(nomeComSilva),
                "Silva não foi acrescentado ao final do nome."
            );

            IWebElement formulario =
                campoNome.FindElement(
                    By.XPath("./ancestor::form")
                );

            RegistroDeTeste.Etapa("Salvando o nome com Silva.");
            formulario.FindElement(
                By.CssSelector("button[type='submit']")
            ).Click();
            Thread.Sleep(3000);

            Assert.That(
                navegador.FindElement(By.Id("nomeExibido")).Text.Trim(),
                Is.EqualTo(nomeComSilva),
                "O nome com Silva não apareceu após salvar."
            );

            RegistroDeTeste.Sucesso("Nome com Silva salvo.");


            RegistroDeTeste.Etapa(
                "Clicando novamente em Editar perfil."
            );
            navegador.FindElement(By.Id("botaoEditar")).Click();
            Thread.Sleep(1000);

            campoNome =
                navegador.FindElement(By.Id(idCampoNome));

            RegistroDeTeste.Etapa(
                "Posicionando o cursor no final para remover Silva."
            );
            campoNome.Click();
            campoNome.SendKeys(Keys.End);

            RegistroDeTeste.Etapa(
                "Apagando somente Silva, letra por letra."
            );
            for (int i = 0; i < " Silva".Length; i++)
            {
                campoNome.SendKeys(Keys.Backspace);
                Thread.Sleep(250);
            }

            Assert.That(
                campoNome.GetAttribute("value"),
                Is.EqualTo(nomeOriginal),
                "O nome original não foi restaurado no campo."
            );

            formulario =
                campoNome.FindElement(
                    By.XPath("./ancestor::form")
                );

            RegistroDeTeste.Etapa("Salvando o nome original.");
            formulario.FindElement(
                By.CssSelector("button[type='submit']")
            ).Click();
            Thread.Sleep(3000);

            Assert.That(
                navegador.FindElement(By.Id("nomeExibido")).Text.Trim(),
                Is.EqualTo(nomeOriginal),
                "O nome original não foi restaurado após salvar."
            );

            RegistroDeTeste.Sucesso(
                "Nome original restaurado e salvo."
            );

            RegistroDeTeste.Etapa("Clicando em Sair.");
            navegador.FindElement(
                By.CssSelector("[data-fitnutri-logout]")
            ).Click();
            Thread.Sleep(5000);


            RegistroDeTeste.Sucesso(
                "Teste concluído após clicar em Sair."
            );
        }
        catch (Exception erro)
        {
            RegistroDeTeste.Erro(
                $"O teste foi interrompido: {erro.Message}"
            );
            throw;
        }
    }

    private static void EscreverDevagar(
        IWebElement campo,
        string texto,
        int intervaloMilissegundos)
    {
        foreach (char letra in texto)
        {
            campo.SendKeys(letra.ToString());
            Thread.Sleep(intervaloMilissegundos);
        }
    }
}
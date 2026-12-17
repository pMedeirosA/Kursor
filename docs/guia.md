# Guia do Kursor

[Voltar ao projeto](../README.md)

## Windows x64

Baixe o arquivo **Kursor-0.4.0-Windows-x64.zip** em [Releases](https://github.com/pMedeirosA/Kursor/releases/tag/v0.4.0). Extraia todo o conteúdo. Mantenha o executável e as três DLLs juntos na pasta App.

Abra **App/Kursor.exe**. Essa versão usa .NET Framework 4.8 e Microsoft Edge WebView2 Runtime. A compilação de desenvolvimento ainda não possui assinatura digital.

## Linux com GNOME

O suporte é experimental. A geração dos arquivos Xcursor foi verificada, mas a integração precisa de testes em uma sessão GNOME. Anote o tema e o tamanho atuais antes de experimentar.

Instale Python 3, PyGObject, GTK 3 e WebKit2GTK 4.1 pelos pacotes da sua distribuição. Na raiz do projeto, execute

~~~sh
python3 Fonte/kursor_linux.py
~~~

Os temas ficam em `$XDG_DATA_HOME/icons` e as preferências em `$XDG_CONFIG_HOME/kursor`. Quando essas variáveis não estão definidas, o programa usa `~/.local/share/icons` e `~/.config/kursor`.

## Criar e editar

Para criar uma cópia automática, abra a Biblioteca, escolha um tema de fábrica e edite um pixel no Studio. Para começar em uma grade vazia, use **Novo tema → Em branco** e escolha um nome único.

![Studio com o ponteiro principal e os dezessete seletores](ponteiros.png)

- **Desenho** — Use lápis, borracha, preenchimento e conta-gotas. Clique no quadrado ao lado do código de cor para escolher outra cor.
- **Ponto de clique** — Clique na mira e marque a ponta ativa na grade. Volte ao lápis para continuar o desenho. Passe o mouse sobre a prévia para testar.
- **Animação** — Em Ocupado ou Trabalhando, escolha um dos 12 quadros. Do segundo em diante, Copiar anterior permite repetir o desenho e editar os detalhes.
- **Correções** — Ctrl+Z desfaz a edição e Ctrl+Y refaz enquanto o ponteiro estiver selecionado. Limpar apaga o quadro atual. Restaurar recupera o desenho inicial do modelo ou o quadro vazio.
- **Tamanho** — A prévia 2× só amplia a visualização. Escolha o tamanho final e clique em Aplicar. A escala de tela e alguns aplicativos podem alterar o tamanho aparente.

O Studio salva os projetos automaticamente. Para continuar, escolha o tema na Biblioteca e volte ao Studio. O ponteiro principal precisa ter um desenho. Para os demais, o programa usa o modelo base quando a grade estiver vazia. Quadros vazios de animações incompletas repetem o primeiro desenho disponível na aplicação.

## Recuperação

Em Configurações, **Tema anterior** recupera a troca mais recente. **Antes do Kursor** recupera o esquema em uso no momento da primeira aplicação. O botão **Padrão · 24 px** muda a seleção da prévia e preserva os projetos.

No Windows, os temas e os backups ficam em `%LOCALAPPDATA%\Kursor\v1`. O Studio 0.4 usa `studio.json` e aproveita as preferências da versão 0.3 na primeira abertura. Antes de remover os arquivos do programa, restaure o esquema anterior e guarde uma cópia dos seus dados. Os backups dependem dos arquivos originais dos cursores.

## Compilar no Windows

Abra o PowerShell na raiz do projeto e execute

~~~powershell
.\Fonte\build.ps1
.\App\Kursor.exe
~~~

Na primeira compilação, o script baixa o SDK Microsoft WebView2 do NuGet e verifica o SHA-256 antes de extrair o pacote. A saída fica em App.

[Interface e formatos de cursor](../Fonte/index.html) · [Windows](../Fonte/Kursor.cs) · [Linux](../Fonte/kursor_linux.py)

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/capa-escuro.svg">
  <img src="docs/capa-claro.svg" width="100%" alt="Kursor — Seu kursor, suas regras.">
</picture>

<p align="center">
  <strong>Desenhe, anime e aplique seu próprio tema de cursores em pixel art.</strong><br>
  <sub>0.4.0 ALFA &nbsp; · &nbsp; WINDOWS x64 &nbsp; · &nbsp; LINUX / GNOME EXPERIMENTAL &nbsp; · &nbsp; GPLv3</sub>
</p>

<p align="center">
  <a href="https://github.com/pMedeirosA/Kursor/releases/tag/v0.4.0"><strong>Baixar para Windows</strong></a> &nbsp; · &nbsp;
  <a href="docs/guia.md">Guia de uso</a> &nbsp; · &nbsp;
  <a href="CONTRIBUTING.md">Contribuir</a> &nbsp; · &nbsp;
  <a href="docs/english.md">English</a>
</p>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/studio-escuro.png">
  <img src="docs/studio-claro.png" width="100%" alt="Kursor Studio com a roda de espera colorida em edição, paleta e linha do tempo de 12 quadros.">
</picture>

## Tudo começou com o tamanho de uma seta

32 px parecia grande. 24 px parecia pequeno. Depois de testar 28 e 30 px, nasceu a ideia do Kursor. E se cada pessoa pudesse escolher o tamanho exato e desenhar o próprio ponteiro?

Hoje você pode partir de uma grade vazia ou de um dos seis temas da Biblioteca. O Studio salva os desenhos no computador. Dá para criar e usar os temas offline, sem conta.

## Seu primeiro tema

1. Em **Studio → Novo tema**, escolha **Em branco** ou copie o tema atual.
2. Desenhe na grade de **24 × 24 pixels**. Use a mira para indicar o pixel que registra o clique.
3. Edite quantos dos **17 ponteiros** quiser. Basta desenhar a seta principal para começar. O modelo base completa os outros.
4. Clique em **Ver no cursor**, ajuste o tamanho de **12 a 64 px** e selecione **Aplicar**.

Para voltar ao esquema anterior, abra **Configurações → Tema anterior → Recuperar**.

### Dois jeitos de esperar

<p align="center">
  <img src="docs/kursor-pixel.gif" width="720" alt="A roda colorida gira sozinha no estado Ocupado e ao lado da seta no estado Trabalhando.">
</p>

No estado **Ocupado**, a roda toma o lugar da seta. Em **Trabalhando**, a seta continua visível. Cada animação tem 12 quadros e velocidade independente. Use **Copiar anterior** para mudar só alguns pixels entre um quadro e outro.

<details>
<summary><strong>Ver a Biblioteca e o ajuste de tamanho</strong></summary>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/biblioteca-escuro.png">
  <img src="docs/biblioteca-claro.png" width="100%" alt="Biblioteca com os seis temas iniciais e a seleção de favoritos.">
</picture>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/cursor-escuro.png">
  <img src="docs/cursor-claro.png" width="100%" alt="Prévia dos ponteiros do Kursor Pixel e controle de tamanho em 24 px.">
</picture>

</details>

## Instalação

| Sistema | Como começar |
| --- | --- |
| Windows x64 | [Baixe o ZIP da versão 0.4.0](https://github.com/pMedeirosA/Kursor/releases/tag/v0.4.0), extraia a pasta inteira e abra **App/Kursor.exe**. Requer .NET Framework 4.8 e Microsoft Edge WebView2 Runtime. A compilação alfa ainda não tem assinatura digital. |
| Linux com GNOME | [Execute pelo código-fonte](docs/guia.md#linux-com-gnome). A geração dos arquivos Xcursor foi testada. A aplicação em uma sessão GNOME ainda precisa de validação. |

Veja o [guia de uso e recuperação](docs/guia.md) para localizar seus temas e backups ou compilar o aplicativo.

## Participe

Quer ajudar a testar o Kursor? Conte se a ponta da seta coincide com o clique na escala de tela que você usa. Se usa GNOME, seu relato sobre a troca e a restauração do tema é especialmente útil.

[Relatar um problema](https://github.com/pMedeirosA/Kursor/issues/new?template=problema.md) · [Sugerir uma ideia](https://github.com/pMedeirosA/Kursor/issues/new?template=ideia.md) · [Guia de contribuição](CONTRIBUTING.md)

O código do Kursor é distribuído sob a [GNU GPL versão 3](LICENSE). Os componentes Microsoft WebView2 incluídos na distribuição para Windows têm [licença própria](docs/WebView2-LICENSE.txt).

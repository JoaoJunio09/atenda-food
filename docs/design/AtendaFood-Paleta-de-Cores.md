# AtendaFood — Paleta de cores

A identidade visual utiliza cores quentes que remetem à gastronomia, combinadas com tons neutros para facilitar a leitura e o uso diário do sistema.

## Cores principais

| Cor | Hexadecimal | Aplicação |
|---|---|---|
| Vermelho (primária) | `#AA1015` | Menu superior, botões principais e identidade visual |
| Vermelho escuro | `#890909` | Hover de ações primárias |
| Laranja (secundária) | `#E85B0C` | Ícones, elementos selecionados e destaques |
| Amarelo (destaque) | `#FFBE0B` | Ações como Nova mesa e Nova entrega |
| Creme | `#FAF2ED` | Fundo principal das páginas |

## Cores neutras

| Cor | Hexadecimal | Aplicação |
|---|---|---|
| Branco | `#FFFFFF` | Cards, painéis e superfícies |
| Bege acinzentado | `#E8DCD6` | Bordas e divisores |
| Marrom quase preto | `#251917` | Texto principal |
| Cinza quente | `#746561` | Texto secundário |

## Cores semânticas

| Status | Hexadecimal |
|---|---|
| Aguardando preparo | `#B77900` |
| Em preparo | `#C2410C` |
| Atendida / Finalizada | `#218838` |
| Saiu para entrega | `#711EB0` |
| Cancelado | `#AA1015` |

## Variáveis CSS

Centralizar em `wwwroot/css/site.css` no projeto ASP.NET Core.

```css
:root {
    /* Identidade visual */
    --color-primary: #AA1015;
    --color-primary-hover: #890909;
    --color-secondary: #E85B0C;
    --color-accent: #FFBE0B;

    /* Superfícies */
    --color-background: #FAF2ED;
    --color-surface: #FFFFFF;
    --color-border: #E8DCD6;

    /* Tipografia */
    --color-text: #251917;
    --color-text-muted: #746561;

    /* Cores semânticas */
    --color-success: #218838;
    --color-warning: #B77900;
    --color-danger: #AA1015;
    --color-preparing: #C2410C;
    --color-delivery: #711EB0;
}
```

## Diretrizes de aplicação

- Priorizar o creme e o branco como superfícies para evitar poluição visual.
- Reservar o vermelho para a identidade visual e as ações principais.
- Utilizar o amarelo para ações de destaque, com texto escuro.
- Empregar o laranja em ícones, seleções e detalhes de interação.
- Identificar os estados dos pedidos com texto, além da cor.
- Verificar o contraste entre textos e fundos, inclusive nos estados de foco e interação.

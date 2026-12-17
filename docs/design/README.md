# Referências de design e interfaces do AtendaFood

Este diretório guarda os layouts usados na validação e as diretrizes para desenvolver as interfaces do aplicativo. Os protótipos são a base de layout e fluxo, mas ainda não estão 100% corretos. As telas devem ser aprimoradas à medida que forem implementadas.

## Diretrizes do projeto

1. Desenvolver as interfaces com HTML, CSS e Bootstrap; usar JavaScript nas interações necessárias.
2. Usar os recursos de layout e responsividade do Bootstrap, com design e estilização próprios do AtendaFood. Evitar a aparência padrão do Bootstrap.
3. Partir da estrutura visual, organização de informações e fluxos dos layouts de validação. Ajustar o que for necessário para melhorar clareza, usabilidade e consistência durante o desenvolvimento.
4. Aplicar as cores oficiais de [AtendaFood-Paleta-de-Cores.md](AtendaFood-Paleta-de-Cores.md). Alguns protótipos usam tons aproximados; a paleta prevalece na implementação.
5. Usar o [símbolo AF sem garfo](../../AtendaFood/wwwroot/images/atendafood-simbolo-af.png) e o [logotipo AtendaFood](../../AtendaFood/wwwroot/images/atendafood-logotipo.png) ao compor a identidade das novas telas. As orientações e o histórico estão em [logo.md](logo.md).

## Layouts originais

| Referência | Uso como base |
| --- | --- |
| [Painel do garçom e atendente](<referencias/painel-garcom-atendente (1).html>) | Fluxo combinado de atendimento e operação do garçom. |
| [Painel da cozinha](<referencias/painel-cozinha (1).html>) | Visualização e acompanhamento dos pedidos na cozinha. |
| [Painel do garçom v9](referencias/painel-garcom-v9.html) | Layout do painel do garçom, incluindo a gestão das mesas. |

Os três arquivos acima são cópias intactas dos HTMLs enviados para validação. Eles incluem CSS e JavaScript no próprio arquivo, imagens embutidas e referência ao Bootstrap por CDN. Consulte-os como material visual e funcional; implemente as telas no projeto ASP.NET Core.

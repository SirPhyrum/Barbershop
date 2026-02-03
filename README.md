## Sobre o projeto  

Essa API, desenvolvida utilizando **.NET 8**, adota os princípios **Domais-Driven Design (DDD)** para oferecer uma solução estruturada e eficaz no gerenciamento de uma barbearia. O principal objetivo é permitir que os usuários registrem seu faturamento, detalhando informações como data de atendimento, valor, tipo de pagamento, status do pagamento, tipo de serviço, nome do barbeiro, nome do cliente e observações, além de guardados como data de criação e de alteração do faturamento, e ID em padrão GUID para adicionar uma camada de segurança, com os dados sendo armazenados de forma segura em um banco de dados **MySQL**. 

A arquitetura da **API** baseia-se em **REST**, utilizando métodos **HTTP** padrão para uma comunicação eficiente e simplificada. Além disso, é complementada por uma documentação **Swagger**, que proporciona uma interface gráfica interativa para que os desenvolvedores possam explorar e testar os endpoints de maneira fácil. 

Dentro os pacotes NuGet utilizados, o **AutoMapper** é o responsável pelo mapeamento entre objetos de domínio e requisição/resposta, reduzindo a necessidade de código repetitivo e manual, O **FluentAssertions** é utilizado nos testes de unidade para tornar as verificações mais legíveis, ajudando a escrever testes claros e compreensíveis. Para as validações, o **FluentValidation** é usado para implementar regras de validação de forma simples e intuitiva nas classes de requisições, mantendo o código limpo e fácil de manter. Por fim, o **EntityFramework** atua como um ORM (Object-Relational Mapper) que simplifica as interações com o banco de dados, permitindo o uso de objetos .NET para manipular dados diretamente, sem a necessidade de lidar com consultas SQL. 

### Features

- **Domain-Driver Design (DDD)**: Estrutura modular que facilita o entendimento e a manutenção do domínio da aplicação.
- **Testes de Unidade**: Testes abrangentes com FluentAssertions para garantir a funcionalidade e a qualidade.
- **Geração de relatórios**: Capacidade de exportar relatórios detalhados para **PDF e Excel**, oferecendo uma análise visual e eficaz das despesas.
- **RESTful API com Documentação Swagger**: Interface documentada que facilita a integração e o teste por parte dos desenvolvedores.

### Construído com

![badge-dot-net]
![badge-windows]
![badge-visual-studio]
![badge-mysql]
![badge-swagger]

## Getting Started

Para obter uma cópia local funcionando, siga estes passos simples.

### Requisitos

- [Visual Studio versão 2022+][vs-2022+] ou [Visual Studio Code][vs-code]
- Windows 10+ ou Linux/MacOS com [.NET SDK][dot-net-sdk] instalado 
- [MySQL Server][my-sql]

### Instalação

1. Clone o repositório:
```sh
git clone git@github.com:SirPhyrum/CashFlow.git
```
2. Preencha as informações no arquivo `appsettings.Development.json`;
3. Execute a API.

<!-- Links -->
[vs-2022+]: https://visualstudio.microsoft.com/pt-br/vs/
[vs-code]: https://code.visualstudio.com/download
[dot-net-sdk]: https://dotnet.microsoft.com/pt-br/download/dotnet/8.0
[my-sql]: https://dev.mysql.com/downloads/installer/

<!-- Badges -->
[badge-dot-net]: https://img.shields.io/badge/.NET-512BD4?logo=dotnet&logoColor=fff&style=for-the-badge
[badge-windows]: https://img.shields.io/badge/Windows-0078D4?logo=windows&logoColor=fff&style=for-the-badge
[badge-visual-studio]: https://img.shields.io/badge/Visual%20Studio-5C2D91?logo=visualstudio&logoColor=fff&style=for-the-badge
[badge-mysql]: https://img.shields.io/badge/MySQL-4479A1?logo=mysql&logoColor=fff&style=for-the-badge
[badge-swagger]: https://img.shields.io/badge/Swagger-85EA2D?logo=swagger&logoColor=000&style=for-the-badge

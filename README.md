# SisFarm

Sistema de gestão de farmácia em **C# Windows Forms (.NET Framework 4.7.2)** com base de dados **SQL Server**.

Projecto didáctico, organizado em três camadas:

| Projecto  | Camada              | O que faz                                                        |
|-----------|---------------------|------------------------------------------------------------------|
| `View`    | Apresentação (UI)   | Formulários WinForms (Guna UI2 + FontAwesome.Sharp)              |
| `Negocio` | Regras de negócio   | Validações (stock, validade, NIF…) antes de gravar               |
| `Dados`   | Acesso a dados (DAL)| Consultas SQL com `System.Data.SqlClient` e o script da BD       |

## Funcionalidades

- **Login** de utilizadores
- **Produtos**, **Categorias**, **Clientes** e **Fornecedores**: listar, procurar, criar, editar e eliminar
- **Vendas** numa única transacção (venda + itens + baixa de stock); produto com stock 0 passa a *Esgotado*
- **Dashboard**: vendas e facturação do dia/mês, gráfico dos últimos 7 dias, alertas de stock baixo e de validade
- **Relatórios**: vendas por período, produtos mais vendidos, por cliente, por categoria e inventário, com exportação CSV
- Valores em Kwanza (Kz)

## Requisitos

- Windows 10/11
- **Visual Studio 2022 ou mais recente** (Community, ou o canal Insiders) com o workload
  **"Desenvolvimento para desktop .NET"** e o componente **.NET Framework 4.7.2 targeting pack**
- **SQL Server 2022** (Express ou Developer) — opcional mas recomendado: **SQL Server Management Studio (SSMS)**

## Como abrir e executar

### 1. Clonar o repositório

No Visual Studio, no ecrã inicial: **Clonar um repositório** → colar
`https://github.com/dominghuz/SisFarm.git` → escolher a pasta → **Clonar**.

(Ou, num terminal: `git clone https://github.com/dominghuz/SisFarm.git`.)

### 2. Configurar a ligação ao SQL Server

Abrir `View/App.config` e acertar o `Server=` com o nome do servidor que aparece no ecrã de ligação do SSMS:

```xml
<add name="SisFarm"
     connectionString="Server=.\SQLEXPRESS;Database=SisFarm;Integrated Security=True;"
     providerName="System.Data.SqlClient" />
```

| Instalação do SQL Server   | Valor de `Server=`     |
|----------------------------|------------------------|
| Express (padrão)           | `.\SQLEXPRESS`         |
| Developer / Standard       | `localhost`            |
| Instância com outro nome   | `NOME-DO-PC\INSTANCIA` |

`Integrated Security=True` usa o utilizador do Windows — não é precisa password.

### 3. Compilar e correr

1. Confirmar que o projecto de arranque é **View** (botão direito em *View* → *Definir como Projeto de Inicialização*).
2. **F5**. Na primeira compilação o Visual Studio restaura os pacotes NuGet automaticamente
   (se não o fizer: botão direito na solução → *Restaurar Pacotes NuGet*).
3. No primeiro arranque a aplicação cria sozinha a base de dados **SisFarm**, as tabelas e os dados de exemplo.

**Login de teste:** `admin` / `admin123`

## Base de dados

O script está em [`Dados/BaseDados/schema.sql`](Dados/BaseDados/schema.sql). Vai embutido no `Dados.dll` e corre em
cada arranque, mas só cria o que ainda não existe (é seguro correr várias vezes). Também pode ser aberto e
executado à mão no SSMS (**F5**).

Tabelas: `Categorias`, `Fornecedores`, `Clientes`, `Produtos`, `Vendas`, `DetalhesVendas`, `tbUsers`.

> **Nota didáctica:** as passwords estão em texto simples na tabela `tbUsers`. Num sistema real guarda-se apenas o hash (ex.: BCrypt).

## Problemas comuns

| Erro no arranque                                              | Causa provável / solução                                                                 |
|---------------------------------------------------------------|------------------------------------------------------------------------------------------|
| *"A network-related or instance-specific error…"*             | `Server=` errado no `App.config`, ou o serviço SQL Server não está a correr (`services.msc`). |
| *"Login failed for user…"*                                    | O utilizador do Windows não tem acesso ao SQL Server — entrar no SSMS e dar permissões.  |
| *"CREATE DATABASE permission denied"*                         | Criar a BD à mão no SSMS correndo o `schema.sql`, ou usar um utilizador com permissões.  |
| Erro de pacotes NuGet em falta                                | Botão direito na solução → *Restaurar Pacotes NuGet*.                                     |
| *"The reference assemblies for .NETFramework 4.7.2 were not found"* | No Visual Studio Installer, adicionar o componente *.NET Framework 4.7.2 targeting pack*. |

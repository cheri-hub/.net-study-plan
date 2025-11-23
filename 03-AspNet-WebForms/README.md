# 🎨 ASP.NET Web Forms - Guia Rápido

## 🎯 Conceitos Fundamentais

### O que é Web Forms?
Framework para desenvolvimento web da Microsoft usando modelo event-driven (baseado em eventos).

### Principais Características
- **ViewState**: Mantém estado entre postbacks
- **PostBack**: Envio do formulário ao servidor
- **Controles de Servidor**: Controles que rodam no servidor
- **Event Handlers**: Tratamento de eventos no servidor

## 🏗️ Estrutura Básica

### Arquivo .aspx (Markup)
```aspx
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="MeuSite.Default" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Minha Página</title>
    <link rel="stylesheet" href="styles.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Cadastro de Produtos</h1>
            
            <asp:Label ID="lblNome" runat="server" Text="Nome:"></asp:Label>
            <asp:TextBox ID="txtNome" runat="server"></asp:TextBox>
            
            <asp:Button ID="btnSalvar" runat="server" Text="Salvar" OnClick="btnSalvar_Click" />
            
            <asp:GridView ID="gvProdutos" runat="server" AutoGenerateColumns="false">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="ID" />
                    <asp:BoundField DataField="Nome" HeaderText="Nome" />
                    <asp:BoundField DataField="Preco" HeaderText="Preço" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
```

### Arquivo .aspx.cs (Code-Behind)
```csharp
using System;
using System.Web.UI;

namespace MeuSite
{
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CarregarProdutos();
            }
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text;
            // Salvar no banco...
            CarregarProdutos();
        }

        private void CarregarProdutos()
        {
            // Buscar dados do banco...
            gvProdutos.DataSource = produtos;
            gvProdutos.DataBind();
        }
    }
}
```

## 🎨 CSS Básico

```css
/* styles.css */
body {
    font-family: Arial, sans-serif;
    margin: 20px;
}

h1 {
    color: #333;
}

.form-group {
    margin-bottom: 15px;
}

label {
    display: inline-block;
    width: 100px;
}

input[type="text"] {
    padding: 5px;
    width: 200px;
}

.btn-primary {
    background-color: #007bff;
    color: white;
    padding: 10px 20px;
    border: none;
    cursor: pointer;
}

.btn-primary:hover {
    background-color: #0056b3;
}
```

## 📱 JavaScript

```javascript
// script.js
function validarFormulario() {
    var nome = document.getElementById('<%= txtNome.ClientID %>').value;
    
    if (nome === '') {
        alert('Nome é obrigatório!');
        return false;
    }
    return true;
}

// Ajax simples
function buscarCep(cep) {
    fetch(`https://viacep.com.br/ws/${cep}/json/`)
        .then(response => response.json())
        .then(data => {
            document.getElementById('txtEndereco').value = data.logradouro;
            document.getElementById('txtBairro').value = data.bairro;
        });
}
```

## 🔧 Controles Principais

### TextBox
```aspx
<asp:TextBox ID="txtNome" runat="server" 
    MaxLength="50" 
    CssClass="form-control">
</asp:TextBox>
```

### DropDownList
```aspx
<asp:DropDownList ID="ddlCategoria" runat="server">
    <asp:ListItem Value="1">Eletrônicos</asp:ListItem>
    <asp:ListItem Value="2">Roupas</asp:ListItem>
</asp:DropDownList>
```

### GridView
```aspx
<asp:GridView ID="gvDados" runat="server" 
    AutoGenerateColumns="false"
    OnRowCommand="gvDados_RowCommand">
    <Columns>
        <asp:BoundField DataField="Id" HeaderText="ID" />
        <asp:BoundField DataField="Nome" HeaderText="Nome" />
        <asp:ButtonField ButtonType="Button" Text="Editar" CommandName="Editar" />
    </Columns>
</asp:GridView>
```

## 📝 Perguntas Comuns

**1. O que é ViewState?**
- Mantém estado dos controles entre postbacks
- Armazenado em campo hidden no HTML
- Pode aumentar tamanho da página

**2. Diferença entre PostBack e CallBack?**
- PostBack: Recarrega página inteira
- CallBack: Atualização parcial (AJAX)

**3. Ciclo de vida de uma página Web Forms?**
1. PreInit
2. Init
3. InitComplete
4. PreLoad
5. Load
6. LoadComplete
7. PreRender
8. Render

Este é um guia resumido para revisão rápida!

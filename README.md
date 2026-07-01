<<<<<<< HEAD
# 🚗 Sistema de Gestão de Pátio

Sistema desenvolvido em **ASP.NET Core MVC** para simular o gerenciamento operacional de um pátio de veículos, inspirado em processos utilizados em concessionárias.

O projeto foi criado com foco em aprendizado de arquitetura MVC, modelagem de regras de negócio e desenvolvimento de aplicações web.

---

## 📷 Demonstração

![Home](image-2.png)

### Mapa do Pátio
![Patio](image.png)

### Movimentação de Veículos
![liberação](image-1.png)

---

# ✨ Funcionalidades

- ✅ Entrada de veículos por placa
- ✅ Entrada de veículos por chassi (Cegonha)
- ✅ Validação de placa no padrão Mercosul
- ✅ Controle de vagas do pátio
- ✅ Mapa visual do pátio
- ✅ Movimentação entre vagas
- ✅ Veículos sem vaga
- ✅ Histórico de movimentações
- ✅ Modal para gerenciamento das vagas
- ✅ Testes automatizados das regras de negócio

---

# 🏗 Arquitetura

O projeto foi desenvolvido utilizando o padrão MVC.

```text
Controllers
│
├── HomeController
│
Services
│
├── OperacaoService
│
Models
│
├── OperacaoPatioRequest
├── OperacaoPatioResponse
├── VagaPatio
└── HistoricoMovimentacao
│
Views
│
├── Home
└── Shared
```

Toda a regra de negócio foi concentrada na camada de **Services**, deixando os Controllers responsáveis apenas pelo fluxo da aplicação.

---

# 🚀 Tecnologias utilizadas

- ASP.NET Core MVC
- C#
- Bootstrap 5
- HTML5
- CSS3
- JavaScript
- xUnit
- Git

---

# 📌 Regras de negócio implementadas

- Entrada autorizada apenas para placas válidas.
- Controle de vagas livres e ocupadas.
- Veículos podem ser movidos entre vagas.
- Controle de veículos sem vaga.
- Histórico completo das movimentações.
- Simulação de entrada por placa e por chassi.

---

# 🧪 Testes

O projeto possui testes automatizados para validação das principais regras de negócio.

Execute com:

```bash
dotnet test
```

---

# 📖 Objetivo do projeto

Este projeto foi desenvolvido com fins de estudo para consolidar conhecimentos em:

- ASP.NET MVC
- Arquitetura em camadas
- Organização de código
- Regras de negócio
- Modelagem de domínio
- Testes automatizados
- Git e versionamento

---

# 👨‍💻 Autor

**Talyson Rodrigues**

LinkedIn: *(https://www.linkedin.com/in/talyson-rodrigues-desenvolvedor/)*

GitHub: *(https://github.com/TalysonRodrigues-Dev/)*

---
=======
# GestaoPatio
Sistema de gestão de pátio desenvolvido em ASP.NET Core MVC para simulação de operações de concessionárias.
>>>>>>> 759148b2d84fae2b70f28500fc2310300c4577a2

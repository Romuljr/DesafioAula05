# Aula 5 - C# Web Developer

Projeto de estudo da **Aula 5** do curso de C# Web Developer, desenvolvido em **.NET 8**.  
Neste projeto, aplicamos **SOLID (DIP)**, **Interfaces**, **Polimorfismo** e **Enums**, além da exportação de dados em **JSON** e **XML**, trabalhando apenas com **dados em memória**.

---

## Objetivo

- Aprender a utilizar **Interfaces** para desacoplamento de código.  
- Aplicar o princípio **SOLID / Inversão de Dependência (DIP)**.  
- Trabalhar com **Polimorfismo**.  
- Utilizar **Enums** para representar regras de domínio.  
- Exportar dados em **JSON** e **XML**.

---

## Funcionalidades

- Criar e manipular **Clientes** em memória.  
- Utilizar **enum Sexo** (Masculino, Feminino).  
- Utilizar **enum EstadoCivil** (Solteiro, Casado).  
- Exportar clientes para **JSON**.  
- Exportar clientes para **XML**.  
- Trocar o tipo de exportação utilizando **polimorfismo**, sem alterar a regra de negócio.

---

## Tecnologias

- C# 12  
- .NET 8  
- Newtonsoft.Json  
- XML Serialization  
- SOLID (DIP)  
- Enums  

---

## Como Rodar

1. Clone o repositório.
2. Abra o projeto no Visual Studio ou VS Code.
3. Instale o pacote necessário:

```bash
dotnet add package Newtonsoft.Json

20-07-2026

1. Concept of Fatty Controller
--------------------------------
Ans. Mediate pattern

2. CQRS Pattern
3. Dynamic Migration
4. Fluent Model Validation
5. Fluent API
6. Onion Architecture
7. Auto Mapper
8. Continuous Integration and Continuous Deployement
    a. Using Github Actions
    b. Devops
    c. Sql Connection String using Azure key Vault

 22-07-2026

 Devops
 Agent (Microsoft) - It is a microsoft software after downloading it act as a window service
 Window Services

 ------------------------------------------
 Pipeline is series of steps as like store build artifacts(final repository before deployement in form of zip) publish

 --------------------------------------------
 Agent = build locally....package locally....publish/deploy to IIS or Azure  

---------------------------------------------------------------------------------------------
Date-23-07-2026

 
 Server=tcp:productsdbs-server.database.windows.net,1433;Initial Catalog=ProductsDb-server;Persist Security Info=False;User ID=ProductsDbs;Password=Riya@2000;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;

Date - 27-07-2026
--------------------------------------
 Key vault Configuration

Key Vault Endpoint
https://productservice-kv.vault.azure.net/

RiyaService                             key Vault

host to AzureAppService                 also a service as a container
                                        attach azureappservice



Sqlserver..............................
1. Manage Identity
App registration(old technique to access key vault)

-----------------------------------------------------------------------
Date -28-07-26, Tuesday

----------------------------
key vault url :-  https://cicdkeyvault-saquib.vault.azure.net/

Server=tcp:productdbsserver-saquib.database.windows.net,1433;Initial Catalog=productdbs;Persist Security Info=False;User ID=sqlserverdbsadmin;Password=dbs@123#;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;

-------------------------------------------------------------
Pre-requisite for CI/CD:-

Date 30-07-2026
Dotnet Core     Key Vault...Managed Identity .... SQL Server(old way(app registration)) 
Steps to access key vault from dotnet Core
1. Key vault url
2. What kind of configuration is reguired for key vault for program.cs?
<PackageReference Include="Azure.Identity" Version="1.21.0" />
<PackageReference Include="Azure.Extensions.AspNetCore.Configuration.Secrets" Version="1.5.1" />

4-8-26
Devops
Github
Agent
Pull on Github
Devops classic Architecture
Azure AzureAppService

deopsapiappsaquib-dab5fnfyeyf0cheb.centralindia-01.azurewebsites.net
 ------------
 AzureProductServiceApp 

git init
git add README.md
git commit -m "first commit"
git branch -M main
git remote add origin https://github.com/ganesh-kumar-pandey/AzureProductService.git
git push -u origin main
-------------------
git remote add origin https://github.com/ganesh-kumar-pandey/AzureProductService.git
git branch -M main
git push -u origin main
----------



















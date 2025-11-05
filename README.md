### MOSKIT ###
https://app.moskitcrm.com/?/login
comercial@2flex.com.br
2flex@123

### VSINTEGRA ###
https://app.vsintegra.com.br/
comercial@2flex.com.br
123

### SANKHYA ###

## BASE TESTE ##

# Interface #
https://flex.nuvemdatacom.com.br:9115/mge
Usuario: INTEGRACAO01
Senha: Mud@r123

# Dados da API #
token: 5fff67f1-9735-4d89-92d3-464d6dc6901e
appkey: b15e56e9-5b3c-4b39-b7eb-3574c3a68e07
username: integracao01@2flex.com.br
password: Mud@r123

## BASE PRODUÇÃO ##

# Interface #
https://flex.nuvemdatacom.com.br:9114/mge/
Usuario: INTEGRACAO01
Senha: Mud@r123

# Dados da API #
token: 84b2cd12-753b-4743-9f83-f0332c467933
appkey: b15e56e9-5b3c-4b39-b7eb-3574c3a68e07
username: integracao01@2flex.com.br
password: Mud@r123

## ANOTACOES/CONSIDERACOES ##

Tipo operação 29 - PRE
Tipo operação 30 - ORCA
Tipo operação 31 - PEDIDO
Tipo operação 9000 - FATURADO

SELECT EXC.NUNOTA, STATUSNOTA, 'Cancelado' AS DESCRICAO, EXC.DTALTER FROM TGFCAB_EXC EXC,TGFCAN C WHERE EXC.TIPMOV = 'P' AND C.NUNOTA = EXC.NUNOTA
AND EXC.NUNOTA=195581

EX.:

PRE - 188316

1 - SELECT * FROM TGFVAR WHERE NUNOTAORIG=188316
	- 188493

2 - SELECT * FROM TGFVAR WHERE NUNOTAORIG=188493
	- 188494

3 - SELECT * FROM TGFVAR WHERE NUNOTAORIG=188494
	- 188695

4 - SELECT 
		CODTIPOPER, 
		CAB.NUNOTA, 
		CAB.STATUSNOTA, 
		CASE WHEN CAB.STATUSNOTA = 'P' THEN 'Pedente' WHEN CAB.STATUSNOTA = 'L' THEN 'Liberado' WHEN CAB.STATUSNOTA = 'A' THEN 'Atendimento' END AS DESCRICAO,
		CAB.DTALTER 
	FROM TGFCAB CAB 
	WHERE CAB.NUNOTA=188695 
		-- AND CAB.TIPMOV = 'P'  


Apos gravar o pre-orcamento não retorno o NumNota
Gravar o campos Transportadora/CIF/FOB = CIF

C11395

Tem que informa NUNNOTA

Excluir os itens antes de gravar novamente

Empresas: 
	1 - 2 FLEX TELECOM LTDA
	3 - MX COMERCIO E PRODUTOS DE TELECOMUNICACO
	5 - 2 FLEX TELECOM EIRELI EPP
	7 - 2 FLEX MIKA LTDA

Estoque: 110, 150

Tipo = 29
NumNota
StatusNota = L


1 - criar o popup para chrome para dar o feedback dos erros do sankhya
3 - qdo ocorrer algum erro de validação voltar o negocio para a etapa PRE-ORCAMENTO
4 - Gravar o codigo do pedido gerado no Sankhya no negocio no moskit
5 - Verificar como enviar 2 itens para o Sankhya

https://api.sankhya.com.br/gateway/v1/mge/service.sbr?serviceName=CACSP.incluirNota&outputType=json
https://api.sankhya.com.br/gateway/v1/mgecom/service.sbr?serviceName=CACSP.incluirNota&outputType=json

https://api.sankhya.com.br/gateway/v1/mgecom/service.sbr?serviceName=CACSP.incluirNota&outputType=json
https://api.sankhya.com.br/gateway/v1/mgecom/service.sbr?serviceName=CACSP.incluirNota&outputType=json

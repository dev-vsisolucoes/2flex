using Newtonsoft.Json.Linq;
using System.Collections;
using VSIntegra.Framework.v700.Core;
using VSIntegra.Framework.v700.Model.Crm;
using VSIntegra.Framework.v700.Model.System;
using VSIntegra.Framework.v700.Provider;
using VSIntegra.Framework.v700.Provider.CnpjWs;
using VSIntegra.Framework.v700.Provider.CnpjWs.Model;
using VSIntegra.Framework.v700.Provider.Exceptions;
using VSIntegra.Framework.v700.Provider.Moskit;
using VSIntegra.Framework.v700.Provider.Moskit.Model;
using VSIntegra.Framework.v700.Provider.Sankhya;
using VSIntegra.Framework.v700.Provider.Sankhya.Model;

namespace TwoFlex.Tasks
{
    class Program : TaskBase
    {
        //
        // Para debug
        // 
        private static async Task Main()
        {
            const string API_KEY = "e12cde5d-9202-43a6-bba1-b01400889c2f";

            TaskBase task = new Program();
            task.ApiKey = API_KEY;
            task.IsRunning = true;
            task.DebugMode = true;

            TaskService taskService = new TaskService(task);
            await taskService.Execute();

            //Console.WriteLine($"{GetCurrentAssemblyName()} inicializado");
            //Console.WriteLine($"{GetCurrentAssemblyName()} pressione qualquer tecla para fechar");

            Console.ReadLine();
        }

        /// <summary>
        /// CANCELADO
        /// Sempre que usuario for criado ou atualizado no MOSKIT deve-se envia-lo ao VSINTEGRA 
        /// </summary>
        void TaskMonitorarUsuariosMoskitParaVSIntegra()
        {
            //Log("TaskMonitorarUsuariosMoskitParaVSIntegra iniciado...");

            //try
            //{
            //    object ret;

            //    // Obter os providers
            //    ProviderBase moskitProvider = GetProvider<MoskitProvider>("96bce9d8-0e1d-4246-9310-b04600ae5ecd");

            //    //
            //    // Roleta
            //    //

            //    // Primeiro vamos verificar se já existe a roleta criada, caso contrario vamos criar
            //    List<Roulette> roulettes = List<Roulette>().ToList();

            //    bool rouletteFound = roulettes.Count != 0;

            //    Roulette roulette;

            //    // Nao foi criada ainda
            //    if (!rouletteFound)
            //    {
            //        roulette = new Roulette();
            //        roulette.Name = "Roleta padrão";
            //        roulette.StartDate = new DateTime(DateTime.Today.Year, 1, 1);
            //        roulette.StartTime = "00:00";
            //        roulette.EndDate = new DateTime(DateTime.Today.Year, 12, 31);
            //        roulette.EndTime = "23:59";
            //        roulette.MaxHourToEntry = "23:59";
            //        roulette.MaxTimeToService = 0;
            //        roulette.MinTimeToReceiptNewDeals = 0;
            //        roulette.AllowAutoLogOff = false;
            //        roulette.Inactive = false;

            //        ret = Add(roulette);

            //        if (ret != null)
            //        {
            //            throw new GeneralException(ret);
            //        }
            //    }
            //    else
            //    {
            //        roulette = roulettes[0];
            //    }

            //    //
            //    // Usuario
            //    //

            //    // Vamos obter todos os usuarios do moskit
            //    IEnumerable moskitUsers = moskitProvider.List<MoskitUser>(null);

            //    // Vamos iteragir por todos eles e ir criando ou atualizando o vsintegra
            //    foreach (MoskitUser moskitUser in moskitUsers)
            //    {
            //        // Caso o servico de automação não esteja rodando
            //        if (!IsRunning)
            //        {
            //            break;
            //        }

            //        long userId = moskitUser.Id;

            //        // Crio ou atualizo o usuario
            //        User user = Find<User>($"Number={userId}");

            //        bool foundUser = user != null;

            //        if (!foundUser)
            //        {
            //            user = new User();
            //            user.Number = ToString(userId);
            //            user.Type = "US";
            //            user.Password = "mudar123";
            //        }

            //        user.Name = moskitUser.Name;
            //        user.Email = moskitUser.Username;
            //        user.Username = moskitUser.Username;
            //        //user.TeamId = ToString(user.Team.Id);
            //        //user.TeamId = ToString(moskitUser.Team?.Id);
            //        user.Inactive = !moskitUser.Active;

            //        ret = !foundUser ? Add(user) : Update(user);

            //        if (ret != null)
            //        {
            //            throw new Exception(ToString(ret));
            //        }

            //        //
            //        // Partipante da roleta
            //        //

            //        // Nesse ponto caso o usuario seja novo e esteja ativo, vamos adiciona-lo a roleta padrao
            //        // ou caso ele esteja inativo vamos remove-lo de todas as roletas
            //        if (!foundUser)
            //        {
            //            // O usuario nao esta inativo?, entao vou coloca-lo na roleta
            //            if (!user.Inactive)
            //            {
            //                RoulettePerUser roulettePerUser = new RoulettePerUser();
            //                roulettePerUser.RouletteId = roulette.Id;
            //                roulettePerUser.UserId = user.Id;
            //                roulettePerUser.Logged = true;
            //                roulettePerUser.Used = false;
            //                roulettePerUser.UsedDateTime = null;
            //                roulettePerUser.Position = 0;

            //                ret = Add(roulettePerUser);

            //                if (ret != null)
            //                {
            //                    throw new GeneralException(ret);
            //                }
            //            }
            //        }
            //        else
            //        {
            //            // Se o usuario esta inativo, vamos remove-lo de todas as roletas
            //            if (user.Inactive)
            //            {
            //                List<RoulettePerUser> roulettePerUsers = List<RoulettePerUser>($"UserId='{user.Id}'").ToList();

            //                foreach (RoulettePerUser roulettePerUser in roulettePerUsers)
            //                {
            //                    ret = Delete(roulettePerUser);

            //                    if (ret != null)
            //                    {
            //                        throw new GeneralException(ret);
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}
            //catch (Exception e)
            //{
            //    Log(e);
            //}

            //Log("TaskMonitorarUsuariosMoskitParaVSIntegra finalizado");

            //Delay(60);
        }

        /// <summary>
        /// CANCELADO
        /// Monitorar os Clientes do Moskit e quando for criado ou atualizado enviá-lo para o Sankhya 
        /// </summary>
        void TaskMonitorarEmpresasMoskitParaSankhya()
        {
            //Log("TaskMonitorarEmpresasMoskitParaSankhya iniciado...");

            //try
            //{
            //    //    ProviderBase moskitProvider = GetProvider<MoskitProvider>("96bce9d8-0e1d-4246-9310-b04600ae5ecd");
            //    ProviderBase moskitProvider = GetProvider<MoskitProvider>();

            //    //    SankhyaProvider sankhyaProvider = new SankhyaProvider();
            //    //    sankhyaProvider.BaseURL = "https://api.sankhya.com.br/gateway/v1/mge/";
            //    //    sankhyaProvider.Token = "eyJub21lQXBsaWNhY2FvIjoiU2ozUFpWaU9aamFQYzEvbTUxY25Wdz09IiwianNlc3Npb25JZCI6IlhidHpMdW5LQXlBdjF0ZG5sVHlENjJkTFV3UlZ5TXczWUp3b0lHaTRaTXFqSzVBVDd0Y1ZFTzk0cDlBTmIvM3YiLCJub21lSW50ZWdyYWRvciI6InRUdUVGY0tTMEJPa0hDQ0ZKcWo3ci8rb01HZklkVjdZaU5GZVhQSTJCekU9Iiwibm9tZUNsaWVudGUiOiIrbTN3dFZieldqNDNHQ3BtWTJIcjlRPT0iLCJhcHBsaWNhdGlvbklkIjoiM0EyeW5ERTJnUzFCL1ZpeWtJR1REQ2kvT2JlLytya0UzOHF5dmo1U1d2WkR3dko5bGFVSE5yczFDUFVtNkxxRiIsInVybCI6IklScUh5VkExRmM5cDFJckY0QlRoWDdNTnFzdVByTjZCejFJeEViRW5ORWxvL3ZXbm5hclNjUVhqV0JoL2lkK1IiLCJvcmlnZW1BcGxpY2FjYW8iOiJseXFDZDZ5YVJUMGVsYkxRem1sRXl3PT0iLCJhbGciOiJSUzUxMiJ9.eyJpYXQiOjE2ODk5MzczODYsImV4cCI6MTY4OTk4MDU4Nn0.F6bG57Q8ZX1wugdIPugL-Zzoj6GjmkS5MJ_33PxXUNt9vNwDsuhVUJfl6FdWtvK7E77_TEg_0qVXqo1rBuihELKC6sYOOcutRralGpOsaNmwifBUMQSNFaXg6WWqH81B39z5EWxnqahjw_O4zJm1SF6oxD_R1jEu5y0cdFxmnmM9H5LM3yNnkc69wwNj0-g5CtzWKxseUdMX-ZhUFNTXkxxwtmpI1jW3mZnrj7u5dNfxSICjswa9RX9Ip5ACyVXOjYm7IV4QRaU1VEieJY18hFsDhMnoGDdYSWnrlhDP3iKtxqGTZMQMiYayh9IWaPY6cjTEgdaiVJ4kSvQyi7k28U1xkyaOGFM7qjNTyAL7G3dRismAjDnkYQQZOdJAC8pGReQadoKNOIAfXTXAwFEzzZqB5CyBedJl3ZVo8e-10YxyVoOlbzifg7dXGZRnNSGXeIW75JeqifS0XEldL2BvVEyrXPWXRGj21RIqa0NaD423YSm_AswqEySHydmOr05fbD_EyVYXieaBmV5YCBTHTBLp4qHn2qnTtLKxdtSk7JFouP_dJruW5NA0_qdgFKigEdoYiHs1-QOiXaX8B1H1fNwmEbow1aig9oG1Hm8NTpeKr_fB9C375seB7e7l866Y1gx2qiQPyd4jRqrTTdAMRQupqeCwZQwl6tGloXmyLr8";

            //    ProviderBase sankhyaProvider = GetProvider<SankhyaProvider>();
            //    CnpjWsProvider cnpjWsProvider = new CnpjWsProvider();

            //    Dictionary<string, string> contactCustomFields = null;
            //    Dictionary<string, string> companyCustomFields = null;

            //    IEnumerable events = List<Event>(
            //        "Type=0 " +
            //        "AND Status='00'",
            //        "CreateDateTime ASC"
            //    );

            //    foreach (Event @event in events)
            //    {
            //        try
            //        {
            //            // Caso o servico de automação não esteja rodando
            //            if (!IsRunning)
            //            {
            //                throw new ValidationException("Automação foi parada");
            //            }

            //            string eventText = @event.EventText;
            //            JObject rawData = ToJObject(ToJObject(eventText)["raw"]);

            //            //JObject data = ToJObject(rawData["data"]);
            //            JObject data = ToJObject(rawData["after"]);
            //            JObject actor = ToJObject(rawData["metadata"]["actor"]);

            //            //string tipoEvento = ToString(rawData["event"]);
            //            string tipoEvento = ToString(rawData["metadata"]["event"]);

            //            string actorPlatform = ToUpper(actor["platform"]);

            //            // Uma primeira validação será se o evento gerando foi feito por um usuario ou pela propria automacao
            //            // caso seja esse o caso, vou descatar esse evento
            //            if (!actorPlatform.Equals("USER"))
            //            {
            //                throw new DiscardedException("Somente eventos de usuários são processados");
            //            }

            //            long companyId = ToLong(data["id"]);

            //            if (contactCustomFields == null)
            //            {
            //                contactCustomFields = moskitProvider.List<MoskitCustomField>()
            //                    .Where(e => e.Module.Equals("CONTACT"))
            //                    .ToDictionary(e => e.Name, e => e.Id);
            //            }

            //            if (companyCustomFields == null)
            //            {
            //                companyCustomFields = moskitProvider.List<MoskitCustomField>()
            //                    .Where(e => e.Module.Equals("COMPANY"))
            //                    .ToDictionary(e => e.Name, e => e.Id);
            //            }

            //            //
            //            //
            //            //
            //            ProviderResult providerResult = moskitProvider.Get<MoskitCompany>(companyId);

            //            if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //            {
            //                throw new GeneralException(providerResult.Message);
            //            }

            //            MoskitCompany moskitCompany = (MoskitCompany)providerResult.Detail;

            //            if (moskitCompany == null)
            //            {
            //                throw new DiscardedException("Empresa não encontrado");
            //            }

            //            string cnpjCpf = StringClear(moskitCompany.Cnpj);

            //            if (IsNullOrEmpty(cnpjCpf))
            //            {
            //                cnpjCpf = moskitCompany.GetCustomField(companyCustomFields["Razão Social"])?.TextValue;
            //            }

            //            string nomeFantasia = moskitCompany.GetCustomField(companyCustomFields["Nome Fantasia"])?.TextValue;
            //            string razaoSocial = moskitCompany.GetCustomField(companyCustomFields["Razão Social"])?.TextValue;
            //            string ie = moskitCompany.GetCustomField(companyCustomFields["IE."])?.TextValue;
            //            string segmento = moskitCompany.GetCustomField(companyCustomFields["Segmento"])?.TextValue;

            //            string cep = moskitCompany.GetCustomField(companyCustomFields["CEP."])?.TextValue;
            //            string logradouro = moskitCompany.GetCustomField(companyCustomFields["Endereço"])?.TextValue;
            //            string nro = moskitCompany.GetCustomField(companyCustomFields["Nro."])?.TextValue;
            //            string compl = moskitCompany.GetCustomField(companyCustomFields["Compl."])?.TextValue;
            //            string bairro = moskitCompany.GetCustomField(companyCustomFields["Bairro"])?.TextValue;
            //            string cidade = moskitCompany.GetCustomField(companyCustomFields["Cidade"])?.TextValue;
            //            string estado = moskitCompany.GetCustomField(companyCustomFields["UF."])?.TextValue;


            //            //
            //            // Vamos fazer uma busca no sintegra para obter as informacoes de IE, endereco e segmento
            //            //
            //            if (!IsNullOrEmpty(cnpjCpf) && ToString(cnpjCpf).Length > 11 &&
            //                (IsNullOrEmpty(cep) || IsNullOrEmpty(logradouro) || IsNullOrEmpty(nro) || IsNullOrEmpty(bairro) || IsNullOrEmpty(cidade) ||
            //                IsNullOrEmpty(estado) || IsNullOrEmpty(segmento))
            //            )
            //            {
            //                providerResult = cnpjWsProvider.Get<CnpjWsEmpresa>(cnpjCpf);

            //                if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                {
            //                    throw new GeneralException(providerResult.Message);
            //                }

            //                CnpjWsEmpresa cnpjWsEmpresa = (CnpjWsEmpresa)providerResult.Detail;

            //                bool foundCnpj = cnpjWsEmpresa != null;

            //                if (foundCnpj)
            //                {
            //                    razaoSocial = cnpjWsEmpresa.RazaoSocial;

            //                    CnpjWsEstabelecimento estabelecimento = cnpjWsEmpresa.Estabelecimento;

            //                    nomeFantasia = estabelecimento.NomeFantasia;

            //                    cep = estabelecimento.Cep;
            //                    logradouro = $"{estabelecimento.TipoLogradouro} {estabelecimento.Logradouro}".Trim();
            //                    nro = $"{estabelecimento.Numero}";
            //                    compl = $"{estabelecimento.Complemento}";
            //                    bairro = estabelecimento.Bairro;
            //                    cidade = estabelecimento.Cidade?.Nome;
            //                    estado = estabelecimento.Estado?.Sigla;

            //                    //string cnae = estabelecimento.AtividadePrincipal?.Id;
            //                    segmento = estabelecimento.AtividadePrincipal?.Descricao;
            //                    //int divisao = ToInt(estabelecimento.AtividadePrincipal?.Divisao);

            //                    List<CnpjWsInscricaoEstadual> ies = estabelecimento.InscricaoEstadual?.ToList();

            //                    //if (ies.Count > 0)
            //                    //{
            //                    //ie = ies.Where(e => e.Estado.Sigla.Equals(estado)).FirstOrDefault()?.InscricaoEstadualNumero;
            //                    //}
            //                    ie = ies.FirstOrDefault(e => e.Estado.Sigla.Equals(estado) && e.Ativo)?.InscricaoEstadualNumero;

            //                    //segmento = atividades.FirstOrDefault(i => i.Key == divisao).Value?[0];

            //                    //if (segmento == null)
            //                    //{
            //                    //    segmento = "65";
            //                    //}
            //                }
            //            }

            //            //moskitCompany.Name = name;
            //            //moskitCompany.Emails = !IsNullOrEmpty(email) ? new MoskitEmail[] { new MoskitEmail(email) } : null;
            //            //moskitCompany.Phones = !IsNullOrEmpty(phone) ? new MoskitPhone[] { new MoskitPhone(phone) } : null;
            //            //moskitCompany.Employees = ToArray(employees);
            //            moskitCompany.CustomFields = new MoskitCustomField[] {
            //                new MoskitCustomField(ToString(companyCustomFields["Razão Social"]), razaoSocial),
            //                //new MoskitCustomField(ToString(companyCustomFields["Nome Fantasia"]), nomeFantasia),
            //                new MoskitCustomField(ToString(companyCustomFields["IE."]), ie),
            //                new MoskitCustomField(ToString(companyCustomFields["CEP."]), cep),
            //                new MoskitCustomField(ToString(companyCustomFields["Endereço"]), logradouro),
            //                new MoskitCustomField(ToString(companyCustomFields["Nro."]), nro),
            //                new MoskitCustomField(ToString(companyCustomFields["Compl."]), compl),
            //                new MoskitCustomField(ToString(companyCustomFields["Bairro"]), bairro),
            //                new MoskitCustomField(ToString(companyCustomFields["Cidade"]), cidade),
            //                new MoskitCustomField(ToString(companyCustomFields["UF."]), estado),
            //                //new MoskitCustomField(ToString(companyCustomFields["Segmento"]), segmento)
            //            };

            //            providerResult = moskitProvider.Put(moskitCompany);

            //            if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //            {
            //                throw new GeneralException(providerResult.Message);
            //            }


            //            //            //
            //            //            // Cadastrar e consultar o Cidade e consultar UF
            //            //            //


            //            //            //
            //            //            // Cadastrar e consultar o Bairro
            //            //            //

            //            //            //
            //            //            // Cadastrar e consultar o endereço
            //            //            //

            //            //            SankhyaParceiro sankhyaParceiro = new SankhyaParceiro();
            //            //            sankhyaParceiro.TipPessoa = "J";
            //            //            sankhyaParceiro.NomeParc = moskitCompany.Name;

            //            //            //sankhyaParceiro.RazaoSocial = razaoSocial;
            //            //            //sankhyaParceiro.Telefone = telefone;
            //            //            //sankhyaParceiro.Email = email;


            //            //            //sankhyaParceiro.Cep = cep;
            //            //            //sankhyaParceiro.CodEnd = codEnd;
            //            //            //sankhyaParceiro.NumEnd = numero;
            //            //            //sankhyaParceiro.CodBai = codBairro;
            //            //            //sankhyaParceiro.CodCid = codCidade;
            //            //            //sankhyaParceiro.Complemento = complemento;


            //            //            sankhyaParceiro.CgcCpf = ClearString(cnpjCpf);
            //            //            sankhyaParceiro.ClassifIcms = "C";
            //            //            sankhyaParceiro.Cliente = "S";
            //            //            sankhyaParceiro.Ativo = "S";

            //            //            providerResult = sankhyaProvider.Post(sankhyaParceiro);

            //            //            if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //            //            {
            //            //                throw new GeneralException(providerResult.Message);
            //            //            }

            //            //            sankhyaParceiro = (SankhyaParceiro)providerResult.Detail;

            //            //            string hashNew = ToHash(razaoSocial + ie + cep + logradouro + numero + complemento + bairro + cidade + uf + sankhyaParceiro.CodParc);

            //            //            if (hashNew.Equals(hash))
            //            //            {
            //            //                //
            //            //                //Atualizar a empresa no moskit ou cria um evento de atualização
            //            //                //ou não vai precisar a rotina sankhya para moskit já vai atualizar a empresa.
            //            //                //
            //            //                //moskitCompany.CustomFields = new MoskitCustomField[] {
            //            //                //    new MoskitCustomField("CF_wPVm2bU2CdogXmK6", razaoSocial),
            //            //                //    new MoskitCustomField("CF_0WGqopUKCw62WMnP", ie),
            //            //                //    new MoskitCustomField("CF_49RM1vS3Sb7BzmBW", cep),
            //            //                //    new MoskitCustomField("CF_oJZmPOUKCVZk3Mgv", logradouro),
            //            //                //    new MoskitCustomField("CF_VrKMbkUaCPWgBmZY", numero),
            //            //                //    new MoskitCustomField("CF_49RM1VULCbeN0mBW", complemento),
            //            //                //    new MoskitCustomField("CF_y5lm5kUNC0av4qwW", bairro),
            //            //                //    new MoskitCustomField("CF_ylAm07U6C4z2nMvb", cidade),
            //            //                //    new MoskitCustomField("CF_Rg7MnpULC80g5Dvd", uf),
            //            //                //    new MoskitCustomField("CF_Lo1qjxU1CJQ0emer", sankhyaParceiro.CodParc),
            //            //                //    new MoskitCustomField("CF_Pj3qYrUeCjLXzMQe",ToHash(hash))
            //            //                //};

            //            //                //providerResult = moskitProvider.Put(moskitCompany);

            //            //                //if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //            //                //{
            //            //                //    throw new Exception(providerResult.Message);
            //            //                //}

            //            //            }

            //            @event.Status = "10";
            //            @event.StatusReason = "Processado com sucesso";
            //            @event.StatusDetail = null;
            //        }
            //        catch (Exception e)
            //        {
            //            HandleEventException(e, @event);
            //        }

            //        object ret = Update(@event);

            //        if (ret != null)
            //        {
            //            throw new GeneralException(ret);
            //        }
            //    }
            //}
            //catch (Exception e)
            //{
            //    Log(e);
            //}

            //Log("TaskMonitorarEmpresasMoskitParaSankhya finalizado");

            //Delay(60);
        }

        /// <summary>
        /// PUBLICADO
        /// Monitorar os Clientes e Contatos do Sankhya e quando for criado ou atualizado enviá-lo para o Moskit 
        /// </summary>
        private async Task TaskMonitorarClientesSankhyaParaMoskit(CancellationToken token)
        {
            try
            {
                DateTime now = DateTime.Now;

                DateTime startAt = ToDate(await GetCustomParameterAsync("TaskMonitorarClientesSankhyaParaMoskit_StartAt", $"{now.ToString("dd/MM/yyyy HH:mm:ss")}"));

                // Obtenho os providers
                ProviderBase sankhyaProvider = await GetProviderAsync<SankhyaProvider>();
                ProviderBase moskitProvider = await GetProviderAsync<MoskitProvider>();

                long responsableId = ToLong(await GetCustomParameterAsync("ResponsavelPadraoId", 97606));
                ProviderResult providerResult;
                
                Dictionary<string, string> companyCustomFields = null;
                Dictionary<string, string> contactCustomFields = null;

                object ret;

                //
                //
                //
                var partners = sankhyaProvider.List<SankhyaParceiro>(
                    new SankhyaProviderParam($"DTALTER >= TO_DATE('{startAt.ToString("yyyy-MM-dd HH:mm:ss")}', 'YYYY-MM-DD HH24:MI:SS')")
                );

                foreach (SankhyaParceiro partner in partners)
                {
                    //// Caso o servico de automação não esteja rodando
                    //if (!IsRunning)
                    //{
                    //    throw new ValidationException("Automação foi parada");
                    //}

                    ////Log(partner);

                    if (companyCustomFields == null)
                    {
                        companyCustomFields = await moskitProvider.ListAsync<MoskitCustomField>()
                            .Where(e => e.Module.Equals("COMPANY"))
                            .ToDictionaryAsync(e => e.Name, e => e.Id);
                    }

                    if (contactCustomFields == null)
                    {
                        contactCustomFields = await moskitProvider.ListAsync<MoskitCustomField>()
                            .Where(e => e.Module.Equals("CONTACT"))
                            .ToDictionaryAsync(e => e.Name, e => e.Id);
                    }

                    string partnerCode = $"C{partner.Codigo}@"; // Importante concatenar o C na frente do codigo
                                                                // pois match no moskit encontra qualquer ocorrencia, 
                                                                // ou seja qdo buscar por 1, vai encontrar 1, 11, 11, 011 etc

                    string name = ToUpper($"{partner.Nome}({partner.RazaoSocial}, {partner.CnpjCpf}, {partnerCode})");
                    string email = partner.Email;
                    string phone = partner.Telefone;
                    string cnpjCpf = partner.CnpjCpf;
                    string razaoSocial = ToUpper(partner.RazaoSocial);
                    string ie = partner.Ie;

                    string cep = partner.Cep;
                    string logradouro = ToUpper(partner.Endereco);
                    string numero = partner.EnderecoNumero;
                    string complemento = ToUpper(partner.Complemento);
                    string bairro = ToUpper(partner.Bairro);
                    int cidadeCodigo = partner.CidadeCodigo;
                    string cidade = ToUpper(partner.Cidade);
                    string uf = ToUpper(""); // partner.Uf;

                    //int codVendedor = partner.CodVendedor;
                    int codVendedor = partner.VendedorCodigo;
                    string hashPartner = ToHash(partner);

                    //
                    // Validacoes
                    //
                    if (partner.Ativo.Equals("N"))
                        continue;

                    if (partner.TipPessoa.Equals("F"))
                        continue;

                    if (!IsValidCnpj(partner.CnpjCpf))
                        continue;

                    //
                    // Vou buscar as informacoes cidade e uf
                    // pois essas informaçõe nao vem no cadastro de clientes
                    //

                    // Cidade
                    providerResult = sankhyaProvider.Get<SankhyaCidade>(cidadeCodigo);

                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                    {
                        throw new GeneralException(providerResult.Message);
                    }

                    SankhyaCidade sankhyaCidade = (SankhyaCidade)providerResult.Detail;

                    uf = sankhyaCidade?.UfCodigo;

                    //// estado
                    //providerResult = sankhyaProvider.Get<SankhyaEstado>(sankhyaCidade.Uf);

                    //if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                    //{
                    //    throw new GeneralException(providerResult.Message);
                    //}

                    //SankhyaEstado sankhyaEstado = (SankhyaEstado)providerResult.Detail;

                    //uf = sankhyaEstado?.Uf;

                    // Cidade
                    //providerResult = sankhyaProvider.Get<SankhyaVendedor>(codVendedor);

                    //if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                    //{
                    //    throw new GeneralException(providerResult.Message);
                    //}

                    //SankhyaVendedor sankhyaVendedor = (SankhyaVendedor)providerResult.Detail;

                    SankhyaVendedor sankhyaVendedor = sankhyaProvider.List<SankhyaVendedor>(
                        new SankhyaProviderParam($"CODVEND='{codVendedor}'")
                    ).FirstOrDefault();

                    string emailVendedor = sankhyaVendedor?.Email;

                    //
                    //
                    //
                    providerResult = await moskitProvider.GetAsync<MoskitUser>(
                        new MoskitProviderParam("username", "like", new object[] { emailVendedor })
                    );

                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        throw new GeneralException(providerResult.Message);

                    MoskitUser moskitUser = (MoskitUser)providerResult.Detail;

                    if (moskitUser != null)
                    {
                        responsableId = ToLong(moskitUser?.Id);

                        //if (responsableId == 0)
                        //{
                        //    //throw new DiscardedException("Vendedor não encontrado");
                        //    Log($"Usuário {sankhyaVendedor.Nome} não encontrado no Moskit com o email {emailVendedor}");
                        //    continue;
                        //}
                    }

                    ////
                    //// Contatos
                    ////
                    //List<MoskitEmployee> employees = new List<MoskitEmployee>();

                    //IEnumerable<SankhyaContato> contacts = sankhyaProvider.List<SankhyaContato>(
                    //    new SankhyaProviderParam($"CODPARC = {partner.Codigo}")
                    //);

                    //foreach (SankhyaContato sankhyaContato in contacts)
                    //{
                    //    int contactId = sankhyaContato.Codigo;
                    //    string contactCode = $"C{sankhyaContato.CodigoParceiro}/{sankhyaContato.Codigo}";
                    //    string contactName = ToUpper(sankhyaContato.Nome);
                    //    string contactEmail = sankhyaContato.Email;
                    //    string contactPhone = sankhyaContato.Telefone;
                    //    string contactHash = ToHash(sankhyaContato);

                    //    providerResult = moskitProvider.Get<MoskitContact>(
                    //        //new MoskitProviderParam("CF_2wpDlESnCGkAQqvL", "match", new object[] { contactCode })
                    //        new MoskitProviderParam(ToString(contactCustomFields["Código Integração Contato"]), "match", new object[] { contactCode })
                    //    );

                    //    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                    //    {
                    //        throw new GeneralException(providerResult.Message);
                    //    }

                    //    MoskitContact moskitContact = (MoskitContact)providerResult.Detail;

                    //    bool foundContact = moskitContact != null;

                    //    // Se encontrou e nada mudou vou para o proximo
                    //    if (foundContact)
                    //    {
                    //        // Isso aqui é importante, porque mesmo que nao tenha sido atualizado
                    //        // preciso criar a lista de employees
                    //        employees.Add(new MoskitEmployee(moskitContact));

                    //        if (moskitContact.GetCustomField(ToString(contactCustomFields["Hash Integração Contato"])) != null &&
                    //            moskitContact.GetCustomField(ToString(contactCustomFields["Hash Integração Contato"])).TextValue.Equals(contactHash)
                    //        )
                    //        {
                    //            //if (moskitContact.Responsible.Id == responsableId)
                    //            //{
                    //            continue;
                    //            //}
                    //        }
                    //    }

                    //    if (!foundContact)
                    //    {
                    //        moskitContact = new MoskitContact();
                    //        moskitContact.CreatedBy = new MoskitIdentity(responsableId);
                    //        //moskitContact.Responsible = new MoskitIdentity(responsableId);
                    //        moskitContact.DateCreated = DateTime.Now;
                    //    }

                    //    moskitContact.Name = contactName;
                    //    moskitContact.Phones = !IsNullOrEmpty(contactPhone) ? new MoskitPhone[] { new MoskitPhone(contactPhone) } : null;
                    //    moskitContact.Emails = !IsNullOrEmpty(contactEmail) ? new MoskitEmail[] { new MoskitEmail(contactEmail) } : null;
                    //    moskitContact.CustomFields = new MoskitCustomField[] {
                    //            //new MoskitCustomField("CF_2wpDlESnCGkAQqvL", contactCode),
                    //            new MoskitCustomField(ToString(contactCustomFields["Código Integração Contato"]), contactCode),
                    //            //new MoskitCustomField("CF_gPpD73SkCB1OEDvo", contactHash),
                    //            new MoskitCustomField(ToString(contactCustomFields["Hash Integração Contato"]), contactHash),
                    //    };
                    //    moskitContact.Responsible = new MoskitIdentity(responsableId);

                    //    providerResult = !foundContact ? moskitProvider.Post(moskitContact) : moskitProvider.Put(moskitContact);

                    //    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                    //    {
                    //        throw new GeneralException(providerResult.Message);
                    //    }

                    //    moskitContact = (MoskitContact)providerResult.Detail;

                    //    if (!foundContact)
                    //    {
                    //        employees.Add(new MoskitEmployee(moskitContact));
                    //    }
                    //}

                    //
                    // Vou buscar a empresa no MOSKIT, caso não exista vou cria-la
                    // Não vou atualizar nenhuma informação caso encontre
                    //
                    // MoskitProviderParam moskitProviderParam = new MoskitProviderParam(
                    //      "CF_Lo1qjxU1CJQ0emer", "match", new object[] { partnerCode }
                    // );

                    MoskitProviderParam moskitProviderParam = new MoskitProviderParam(
                        ToString(companyCustomFields["Código Integração Empresa"]), "match", new object[] { partnerCode }
                    );

                    providerResult = await moskitProvider.GetAsync<MoskitCompany>(moskitProviderParam);

                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        throw new GeneralException(providerResult.Message);

                    MoskitCompany moskitCompany = (MoskitCompany)providerResult.Detail;

                    bool foundCompany = moskitCompany != null;

                    if (!foundCompany)
                    {
                        //moskitCompany.Responsible = new MoskitIdentity(responsableId);
                        moskitProviderParam = new MoskitProviderParam(
                            "cnpj", "like", new object[] { cnpjCpf }
                        );

                        providerResult = await moskitProvider.GetAsync<MoskitCompany>(moskitProviderParam);

                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                            throw new GeneralException(providerResult.Message);

                        moskitCompany = (MoskitCompany)providerResult.Detail;

                        foundCompany = moskitCompany != null;
                    }

                    // Se encontrou e nada mudou vou para o proximo
                    if (foundCompany &&
                        moskitCompany.GetCustomField(ToString(companyCustomFields["Hash Integração Empresa"])) != null &&
                        moskitCompany.GetCustomField(ToString(companyCustomFields["Hash Integração Empresa"])).TextValue.Equals(hashPartner)
                        //&& ToLong(moskitCompany.Employees?.Length) == employees.Count
                    )
                    {
                        //throw new DiscardedException("Cliente não precisa ser atualizado");
                        continue;
                    }

                    if (!foundCompany)
                    {
                        moskitCompany = new MoskitCompany();
                        moskitCompany.CreatedBy = new MoskitIdentity(responsableId);
                        //moskitCompany.Responsible = new MoskitIdentity(responsableId);
                        moskitCompany.DateCreated = DateTime.Now;
                    }

                    moskitCompany.Name = name;
                    moskitCompany.Cnpj = cnpjCpf;
                    moskitCompany.Emails = !IsNullOrEmpty(email) ? new MoskitEmail[] { new MoskitEmail(email) } : null;
                    moskitCompany.Phones = !IsNullOrEmpty(phone) ? new MoskitPhone[] { new MoskitPhone(phone) } : null;
                    //moskitCompany.Employees = ToArray(employees);
                    moskitCompany.CustomFields = new MoskitCustomField[] {
                        new MoskitCustomField(ToString(companyCustomFields["Cnpj./Cpf."]), cnpjCpf),
                        new MoskitCustomField(ToString(companyCustomFields["Razão Social"]), razaoSocial),
                        new MoskitCustomField(ToString(companyCustomFields["Ie./Rg."]), ie),
                        new MoskitCustomField(ToString(companyCustomFields["Cep."]), cep),
                        new MoskitCustomField(ToString(companyCustomFields["Logradouro"]), logradouro),
                        new MoskitCustomField(ToString(companyCustomFields["Número Logradouro"]), numero),
                        new MoskitCustomField(ToString(companyCustomFields["Complemento"]), complemento),
                        new MoskitCustomField(ToString(companyCustomFields["Bairro"]), bairro),
                        new MoskitCustomField(ToString(companyCustomFields["Cidade"]), cidade),
                        new MoskitCustomField(ToString(companyCustomFields["Estado"]), uf),
                        new MoskitCustomField(ToString(companyCustomFields["Código Integração Empresa"]), partnerCode),
                        new MoskitCustomField(ToString(companyCustomFields["Código Sankhya"]), partner.Codigo),
                        new MoskitCustomField(ToString(companyCustomFields["Hash Integração Empresa"]), hashPartner)
                    };
                    moskitCompany.Responsible = new MoskitIdentity(responsableId);

                    providerResult = !foundCompany ? await moskitProvider.PostAsync(moskitCompany) : await moskitProvider.PutAsync(moskitCompany);

                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        throw new GeneralException(providerResult.Message);

                    await LogAsync(partner);
                }

                startAt = now.AddMinutes(-10);

                ret = await SetCustomParameterAsync("TaskMonitorarClientesSankhyaParaMoskit_StartAt", $"{startAt.ToString("dd/MM/yyyy HH:mm:ss")}");

                if (ret != null)
                    throw new GeneralException(ret);
            }
            catch (Exception e)
            {
                await LogAsync(e);
            }

            //Log("TaskMonitorarClientesSankhyaParaMoskit finalizado");

            //Delay(60);
        }

        /// <summary>
        /// CANCELADO
        /// Monitorar os Produtos no Sankhya e enviá-lo para o Moskit
        /// </summary>
        void TaskMonitorarProdutosSankhyaParaMoskit()
        {
            //Log("TaskMonitorarProdutosSankhyaParaMoskit iniciado...");

            //try
            //{
            //    // Obtenho os providers
            //    ProviderBase sankhyaProvider = GetProvider<SankhyaProvider>("099b217e-d03b-49dd-94cc-b0830045fc93");
            //    ProviderBase moskitProvider = GetProvider<MoskitProvider>("96bce9d8-0e1d-4246-9310-b04600ae5ecd");

            //    string dateTime = ToDate("01/01/2000").ToString("dd/MM/yyyy");
            //    //string dateTime = DateTime.Today.ToString("dd/MM/yyyy");
            //    long responsableId = ToLong(GetCustomParameter("ResponsavelId", 97606));
            //    string familiesFromSankhya = GetCustomParameter("FamiliesFromSankhya", "2 FLEX");

            //    IEnumerable<SankhyaProduto> sankhyaProdutos = sankhyaProvider.List<SankhyaProduto>(
            //        new SankhyaProviderParam($"DTALTER >= '{dateTime}'")
            //    );

            //    foreach (SankhyaProduto sankhyaProduto in sankhyaProdutos)
            //    {
            //        // Se o servico não estiver rodando vou abortar
            //        if (!IsRunning)
            //        {
            //            break;
            //        }

            //        // Dados do produto
            //        int produtoId = sankhyaProduto.Codigo;
            //        string productCode = $"C{produtoId}@"; // Isso é extremamento importante, formatar o sku com o format C_@
            //                                               // o moskit somente busca por like no SKU, logo C0, C00, C001 é tudo igual
            //                                               // fazer o sku começar com um C e terminar com um ponto(.) resolver o bug
            //        string name = ToUpper(sankhyaProduto.Descricao);
            //        string unit = sankhyaProduto.Unidade;
            //        string marca = sankhyaProduto.Marca;
            //        long price = ToLong(ToDecimal(0).ToString("F").Replace(",", ""));
            //        bool inactive = sankhyaProduto.ATIVO.Equals("N");

            //        string productHash = ToHash(sankhyaProduto);

            //        string productDescription = $"Hash Integração Produto: {productHash}";

            //        //string productName = $"{name}({0} {unit})";
            //        //string productName = $"{name}(Unidade: {unit}, Local ND: {0})";
            //        string productName = $"{name}({0}, Unidade: {unit})";

            //        // Validacoes
            //        if (!IsNullOrEmpty(familiesFromSankhya) && !familiesFromSankhya.Contains(marca))
            //        {
            //            continue;
            //        }

            //        //// Obter o preco a partir da tabela de preco
            //        //// Passo 1 - Obter a tabela
            //        //// Passo 2 - Obter o preco
            //        //SankhyaProviderParam sankhyaProviderParam = new SankhyaProviderParam();
            //        //sankhyaProviderParam.TabelaPrecoCodigoProduto = "{ \"$\": \"" + produtoId + "\" }";

            //        //List<SankhyaProdutoTabelaPreco> sankhyaTabelaPreco = sankhyaProvider.List<SankhyaProdutoTabelaPreco>(
            //        //    sankhyaProviderParam
            //        //).ToList();

            //        // Busco o produto no moskit
            //        ProviderResult providerResult = moskitProvider.Get<MoskitProduct>(
            //            new MoskitProviderParam("sku", "like", new object[] { productCode })
            //        );

            //        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //        {
            //            throw new Exception(providerResult.Message);
            //        }

            //        MoskitProduct moskitProduct = (MoskitProduct)providerResult.Detail;

            //        bool foundProduct = moskitProduct != null;

            //        // Se encontrou e nada mudou vou para o proximo
            //        if (foundProduct
            //            && ToString(moskitProduct.Description).Contains(productHash) // Porque produto não tem campos customizados,
            //                                                                         // vou ter que fazer assim
            //        )
            //        {
            //            continue;
            //        }

            //        // Crio ou atualizo o produto
            //        if (!foundProduct)
            //        {
            //            moskitProduct = new MoskitProduct();
            //            moskitProduct.Sku = productCode;
            //            moskitProduct.CreatedBy = new MoskitIdentity(responsableId);
            //        }

            //        moskitProduct.Name = productName;
            //        moskitProduct.Description = productDescription;
            //        moskitProduct.Price = price;
            //        moskitProduct.Active = !inactive;

            //        providerResult = !foundProduct ? moskitProvider.Post(moskitProduct) : moskitProvider.Put(moskitProduct);

            //        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //        {
            //            throw new GeneralException(providerResult.Message);
            //        }

            //        Log(sankhyaProduto);
            //    }
            //}
            //catch (Exception e)
            //{
            //    Log(e);
            //}

            //Log("TaskMonitorarProdutosSankhyaParaMoskit finalizado");

            //Delay(60);
        }

        /// <summary>
        /// CANCELADO
        /// Monitorar o estoque dos produtos
        /// </summary>
        void TaskMonitorarEstoqueSankhyaParaMoskit()
        {
            //Log("TaskMonitorarEstoqueSankhyaParaMoskit iniciado...");

            //try
            //{
            //    // Obtenho os providers
            //    ProviderBase sankhyaProvider = GetProvider<SankhyaProvider>("099b217e-d03b-49dd-94cc-b0830045fc93");
            //    ProviderBase moskitProvider = GetProvider<MoskitProvider>("96bce9d8-0e1d-4246-9310-b04600ae5ecd");

            //    long responsableId = ToLong(GetCustomParameter("ResponsavelId", 97606));

            //    IEnumerable<MoskitProduct> moskitProducts = moskitProvider.List<MoskitProduct>(null);

            //    foreach (MoskitProduct moskitProduct in moskitProducts)
            //    {
            //        // Se o servico não estiver rodando vou abortar
            //        if (!IsRunning)
            //        {
            //            break;
            //        }

            //        // Dados do produto
            //        string productCode = StringClear(moskitProduct.Sku, clearOthers: new String[] { "C", "@" });
            //        string productName = moskitProduct.Name;
            //        bool inactive = !moskitProduct.Active;

            //        // Validacoes
            //        if (inactive)
            //        {
            //            continue;
            //        }

            //        // Busco o estoque do produto
            //        string balance = String.Empty;

            //        IEnumerable sankhyaEstoques = sankhyaProvider.List<SankhyaEstoque>(
            //            new SankhyaProviderParam($"CODPROD = {productCode} AND (CODLOCAL = 110 OR CODLOCAL = 150)")
            //        );

            //        foreach (SankhyaEstoque sankhyaEstoque in sankhyaEstoques)
            //        {
            //            balance += $"Local {sankhyaEstoque.CodLocal}: {sankhyaEstoque.Estoque}, ";
            //        }

            //        if (IsNullOrEmpty(balance))
            //        {
            //            balance = "0, ";
            //        }

            //        balance = balance.Substring(0, balance.Length - 2);

            //        // Atualizo o produto
            //        int pos1 = productName.LastIndexOf("(");
            //        int pos2 = productName.IndexOf(", Unidade: ", pos1);

            //        moskitProduct.Name = $"{productName.Substring(0, pos1 + 1)}{balance}{productName.Substring(pos2)}";

            //        ProviderResult providerResult = moskitProvider.Put(moskitProduct);

            //        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //        {
            //            throw new GeneralException(providerResult.Message);
            //        }

            //        Log(moskitProduct);
            //    }
            //}
            //catch (Exception e)
            //{
            //    Log(e);
            //}

            //Log("TaskMonitorarEstoqueSankhyaParaMoskit finalizado");

            //Delay(60);
        }

        /// <summary>
        /// CANCELADO
        /// </summary>
        void TaskMonitorarMudancaProdutoNegocio()
        {
            //Log("TaskMonitorarMudancaProdutoNegocio iniciado...");

            //try
            //{
            //    ProviderBase sankhyaProvider = GetProvider<SankhyaProvider>("099b217e-d03b-49dd-94cc-b0830045fc93");
            //    ProviderBase moskitProvider = GetProvider<MoskitProvider>("96bce9d8-0e1d-4246-9310-b04600ae5ecd");

            //    IEnumerable events = List<Event>(
            //        $"Type=1 " +
            //        $"And Status='{Event.Unprocessed}'",
            //        "CreateDateTime ASC"
            //    );

            //    foreach (Event @event in events)
            //    {
            //        // Se o servico não estiver rodando vou abortar
            //        if (!IsRunning)
            //        {
            //            break;
            //        }

            //        try
            //        {
            //            // Dados do eventos
            //            string eventText = ToString(@event.EventText);
            //            JObject rawData = ToJObject(ToJObject(eventText)["raw"]);
            //            JObject data = ToJObject(rawData["data"]);

            //            long id = ToLong(data["id"]);
            //            string stageName = ToString(data["stage"]["name"]);
            //            string status = ToString(data["status"]);

            //            //
            //            // Busco o negocio
            //            //
            //            ProviderResult providerResult = moskitProvider.Get<MoskitDeal>(id);

            //            if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //            {
            //                throw new GeneralException(providerResult.Message);
            //            }

            //            MoskitDeal moskitDeal = (MoskitDeal)providerResult.Detail;

            //            bool found = moskitDeal != null;

            //            if (!found)
            //            {
            //                throw new FailedException($"Négocio não encontrado {id}");
            //            }

            //            long companyId = 0;

            //            if (moskitDeal.Companies.Length > 0)
            //            {
            //                companyId = moskitDeal.Companies[0].Id;
            //            }

            //            if (companyId == 0)
            //            {
            //                throw new FailedException("Empresa não informada para o negocio");
            //            }

            //            // Busca a empresa
            //            providerResult = moskitProvider.Get<MoskitCompany>(companyId);

            //            if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //            {
            //                throw new GeneralException(providerResult.Message);
            //            }

            //            MoskitCompany moskitCompany = (MoskitCompany)providerResult.Detail;

            //            if (moskitCompany == null)
            //            {
            //                throw new GeneralException($"Empresa não encontrada");
            //            }

            //            int partnerCode = ToInt(StringClear(moskitCompany.GetCustomField("CF_G21qVoUlCe3PGMAX")?.TextValue, clearOthers: new String[] { "C", "@" }));

            //            SankhyaProviderParam sankhyaProviderParam = new SankhyaProviderParam();
            //            sankhyaProviderParam.Filter = $"this.CODPARC = '{partnerCode}'";

            //            SankhyaParceiro sankhyaParceiro = sankhyaProvider.List<SankhyaParceiro>(sankhyaProviderParam).FirstOrDefault();

            //            //if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //            //{
            //            //    throw new GeneralException(providerResult.Message);
            //            //}

            //            //SankhyaParceiro sankhyaParceiro = (SankhyaParceiro)providerResult.Detail;

            //            //
            //            // Atualizacao do preco dos produtos de acordo com a tabela de preco do Sankhya
            //            //
            //            decimal total = moskitDeal.Price;

            //            if (total > 0)
            //            {
            //                total = ToDecimal(total.ToString().Substring(0, total.ToString().Length - 2) + "," + total.ToString().Substring(total.ToString().Length - 2));
            //            }

            //            MoskitDealProduct[] moskitDealProducts = moskitDeal.DealProducts;

            //            foreach (MoskitDealProduct moskitDealProduct in moskitDealProducts)
            //            {
            //                // Dados do produto
            //                long productId = moskitDealProduct.Product.Id;
            //                float quantity = moskitDealProduct.Quantity;
            //                long price = moskitDealProduct.Price;

            //                if (price == 0)
            //                {
            //                    // Buscar produto no moskit
            //                    providerResult = moskitProvider.Get<MoskitProduct>(productId);

            //                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                    {
            //                        throw new GeneralException(providerResult.Message);
            //                    }

            //                    MoskitProduct moskitProduct = (MoskitProduct)providerResult.Detail;

            //                    int productCode = ToInt(StringClear(moskitProduct.Sku, clearOthers: new String[] { "C", "@" }));

            //                    //
            //                    // Obtenho preco atraves da tabela de preco do Sankhya
            //                    //

            //                    // Obter o preco a partir da tabela de preco
            //                    // Passo 1 - Obter a tabela
            //                    // Passo 2 - Obter o preco
            //                    //SankhyaProviderParam sankhyaProviderParam = new SankhyaProviderParam();
            //                    //sankhyaProviderParam.TabelaPrecoCodigoProduto = "{ \"$\": \"" + productCode + "\" }";

            //                    ////SankhyaProdutoTabelaPreco sankhyaTabelaPreco = 
            //                    ////    sankhyaProvider.List<SankhyaProdutoTabelaPreco>(sankhyaProviderParam).ToList()
            //                    ////.FirstOrDefault();
            //                    //List<SankhyaProdutoTabelaPreco> sankhyaTabelaPrecos =
            //                    //    sankhyaProvider.List<SankhyaProdutoTabelaPreco>(sankhyaProviderParam).ToList();

            //                    //if (sankhyaTabelaPrecos.Count > 0)
            //                    //{
            //                    //    throw new FailedException($"Tabela de preço não encontrada para o produto {productCode}");
            //                    //}

            //                    //sankhyaProviderParam = new SankhyaProviderParam();
            //                    sankhyaProviderParam.TabelaPrecoCodigoProduto = $"{productCode}";
            //                    sankhyaProviderParam.TabelaPrecoCodigoParceiro = $"{partnerCode}";

            //                    //SankhyaProdutoTabelaPrecoDetalhes sankhyaProdutoTabelaPrecoDetalhes = sankhyaProvider.List<SankhyaProdutoTabelaPrecoDetalhes>(sankhyaProviderParam).
            //                    //    Where(e => e.NumTab == sankhyaTabelaPreco.Numero).FirstOrDefault();

            //                    //SankhyaProdutoTabelaPrecoDetalhes sankhyaProdutoTabelaPrecoDetalhes = sankhyaProvider.List<SankhyaProdutoTabelaPrecoDetalhes>(sankhyaProviderParam).
            //                    //    Where(e => e.NumTab == sankhyaTabelaPrecos[0].Numero).ToList().FirstOrDefault();

            //                    List<SankhyaProdutoTabelaPrecoDetalhes> sankhyaProdutoTabelaPrecoDetalhes =
            //                        sankhyaProvider.List<SankhyaProdutoTabelaPrecoDetalhes>(sankhyaProviderParam).ToList();

            //                    SankhyaProdutoTabelaPrecoDetalhes sankhyaProdutoTabelaPrecoDetalhe = sankhyaProdutoTabelaPrecoDetalhes
            //                        .Where(e => e.CodTab == sankhyaParceiro.TabelaPrecoCodigo).FirstOrDefault();


            //                    if (sankhyaProdutoTabelaPrecoDetalhe == null)
            //                    {
            //                        throw new ValidationException($"Tabela de preço não encontrada para o produto {productCode}");
            //                    }

            //                    //decimal initialPrice = ToDecimal(sankhyaProdutoTabelaPrecoDetalhes[0].Valor);
            //                    decimal initialPrice = ToDecimal(sankhyaProdutoTabelaPrecoDetalhe.PrecoBase);

            //                    decimal finalPrice = ToDecimal(quantity) * initialPrice;

            //                    moskitDealProduct.InitialPrice = ToLong(StringClear(initialPrice.ToString("c2"), clearOthers: new string[] { ",", ".", "R$" }));
            //                    moskitDealProduct.Price = ToLong(StringClear(initialPrice.ToString("c2"), clearOthers: new string[] { ",", ".", "R$" }));
            //                    moskitDealProduct.FinalPrice = ToLong(StringClear(finalPrice.ToString("c2"), clearOthers: new string[] { ",", ".", "R$" }));

            //                    total += finalPrice;
            //                }
            //            }

            //            moskitDeal.Price = ToLong(StringClear(total.ToString("c2"), clearOthers: new string[] { ",", ".", "R$" }));

            //            providerResult = moskitProvider.Put(moskitDeal);

            //            if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //            {
            //                throw new GeneralException(providerResult.Message);
            //            }

            //            // Atualizo o evento
            //            @event.Status = Event.Success;
            //            @event.StatusReason = "Processado com sucesso";
            //            @event.StatusDetail = null;
            //        }
            //        catch (Exception e)
            //        {
            //            HandleEventException(e, @event);
            //        }

            //        object ret = Update(@event);

            //        if (ret != null)
            //        {
            //            throw new GeneralException(ret);
            //        }
            //    }
            //}
            //catch (Exception e)
            //{
            //    Log(e);
            //}

            //Log("TaskMonitorarMudancaProdutoNegocio finalizado");

            ////Delay(60);
        }

        /// <summary>
        /// CANCELADO
        /// Implementar a tarefa para carregar todos os TIPOS DE NEGOCIACAO do SANKHYA em
        /// um campo personalizado no MOSKIT
        /// DEVE SER EXECUTADO APENAS UMA VEZ
        /// </summary>
        void TaskMonitorarTipoNegociacaoSankhyaParaMoskit()
        {
            //Log("TaskMonitorarTipoNegociacaoSankhyaParaMoskit iniciado...");

            //try
            //{
            //    // Obtenho os providers
            //    ProviderBase sankhyaProvider = GetProvider<SankhyaProvider>("099b217e-d03b-49dd-94cc-b0830045fc93");
            //    ProviderBase moskitProvider = GetProvider<MoskitProvider>("96bce9d8-0e1d-4246-9310-b04600ae5ecd");

            //    string dateTime = ToDate("01/01/2000").ToString("dd/MM/yyyy");
            //    //string dateTime = DateTime.Today.ToString("dd/MM/yyyy");
            //    long responsableId = ToLong(GetCustomParameter("ResponsavelId", 97606));
            //    //string familiesFromSankhya = GetCustomParameter("FamiliesFromSankhya", "2 FLEX");

            //    IEnumerable sankhyaTipoNegociacoes = sankhyaProvider.List<SankhyaTipoNegociacao>(
            //        new SankhyaProviderParam($"DHALTER >= '{dateTime}' AND ATIVO='S'")
            //    );

            //    foreach (SankhyaTipoNegociacao sankhyaTipoNegociacao in sankhyaTipoNegociacoes)
            //    {
            //        // Se o servico não estiver rodando vou abortar
            //        if (!IsRunning)
            //        {
            //            break;
            //        }

            //        // Dados do produto
            //        int code = sankhyaTipoNegociacao.Codigo;
            //        string description = ToUpper(sankhyaTipoNegociacao.Descricao);

            //        MoskitCustomFieldOption moskitCustomFieldOption = new MoskitCustomFieldOption();
            //        //moskitCustomFieldOption.Id = code;
            //        moskitCustomFieldOption.Label = $"{code} - {description}";
            //        moskitCustomFieldOption.CustomFieldId = "CF_rpGmBPiLinwWWqeR";

            //        ProviderResult providerResult = moskitProvider.Post(moskitCustomFieldOption);

            //        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //        {
            //            throw new GeneralException(providerResult.Message);
            //        }

            //        Log(sankhyaTipoNegociacao);
            //    }
            //}
            //catch (Exception e)
            //{
            //    Log(e);
            //}

            //Log("TaskMonitorarTipoNegociacaoSankhyaParaMoskit finalizado");

            //Delay(60);
        }

        /// <summary>
        /// CANCELADO             
        /// Monitor os Negócios no Moskit e sempre que for colocado em etapa específica, gerar o pedido no Sankhya
        ///  MOSKT -> ORCAMENTO
        /// codTipOper = 29 - PRE-ORCAMENTO - FATURAMENTO DIRETO
        ///              30 - ORCAMENTO - FATURAMENTO DIRETO
        ///              31 - 
        /// </summary>
        void TaskMonitorarNegocioMoskitParaPedidoSankhya()
        {
            //Log("TaskMonitorarNegocioMoskitParaPedidoSankhya iniciado...");

            //try
            //{
            //    IEnumerable<Event> events = List<Event>(
            //        $"Type=2 " +
            //        $"And Status='{Event.Unprocessed}'",
            //        "CreateDateTime ASC"
            //    );

            //    if (events.Count() == 0)
            //    {
            //        throw new ValidationException("Nenhum evento para ser processado");
            //    }

            //    ProviderBase sankhyaProvider = GetProvider<SankhyaProvider>("099b217e-d03b-49dd-94cc-b0830045fc93");
            //    ProviderBase moskitProvider = GetProvider<MoskitProvider>("96bce9d8-0e1d-4246-9310-b04600ae5ecd");

            //    Dictionary<string, string> customFields = moskitProvider.List<MoskitCustomField>()
            //        .Where(e => e.Module.Equals("DEAL"))
            //        .ToDictionary(e => e.Name, e => e.Id);

            //    foreach (Event @event in events)
            //    {
            //        // Caso o servico de automação não esteja rodando
            //        if (!IsRunning)
            //        {
            //            throw new ValidationException("Automação foi parada");
            //        }

            //        try
            //        {
            //            // Dados do eventos
            //            string eventText = ToString(@event.EventText);
            //            JObject rawData = ToJObject(ToJObject(eventText)["raw"]);
            //            JObject data = ToJObject(rawData["data"]);

            //            long id = ToLong(data["id"]);
            //            string stageName = ToString(data["stage"]["name"]);
            //            string status = ToString(data["status"]);

            //            //
            //            // Buscar o negocio
            //            //
            //            ProviderResult providerResult = moskitProvider.Get<MoskitDeal>(id);

            //            if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //            {
            //                throw new GeneralException(providerResult.Message);
            //            }

            //            MoskitDeal moskitDeal = (MoskitDeal)providerResult.Detail;

            //            bool found = moskitDeal != null;

            //            if (!found)
            //            {
            //                throw new FailedException($"Négocio não encontrado {id}");
            //            }

            //            //if (!stageName.Equals("Pré-orçamento") && !stageName.Equals("Orçamento"))
            //            //{
            //            //    throw new DiscardedException($"A Etapa {stageName} não monitorada");
            //            //}

            //            if (stageName.Equals("Pré-orçamento"))
            //            {
            //                long companyId = 0;

            //                if (moskitDeal.Companies.Length > 0)
            //                {
            //                    companyId = moskitDeal.Companies[0].Id;
            //                }

            //                if (companyId == 0)
            //                {
            //                    throw new FailedException("Empresa não informada para o negocio");
            //                }

            //                // Busca a empresa
            //                providerResult = moskitProvider.Get<MoskitCompany>(companyId);

            //                if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                {
            //                    throw new GeneralException(providerResult.Message);
            //                }

            //                MoskitCompany moskitCompany = (MoskitCompany)providerResult.Detail;

            //                if (moskitCompany == null)
            //                {
            //                    throw new FailedException($"Empresa não encontrada");
            //                }

            //                // Dados do negocio
            //                int partnerCode = ToInt(StringClear(moskitCompany.GetCustomField("CF_G21qVoUlCe3PGMAX")?.TextValue, clearOthers: new String[] { "C", "@" }));
            //                DateTime createDate = DateTime.Today;
            //                // int operationCode = 29;

            //                //int salesType = 27; // vendedor vai escolher em um combo (tipo de negociacao)
            //                // https://developer.sankhya.com.br/reference/get_tiponegociacao
            //                string salesType = string.Empty;

            //                // 
            //                // long[] options = moskitDeal.GetCustomField("CF_rpGmBPiLinwWWqeR")?.Options;
            //                long[] options = moskitDeal.GetCustomField(customFields["Tipo de Negociação"])?.Options;

            //                if (options != null)
            //                {
            //                    //providerResult = moskitProvider.Get<MoskitCustomField>(FormatString("CF_rpGmBPiLinwWWqeR/options/{0}", options[0]));
            //                    providerResult = moskitProvider.Get<MoskitCustomField>($"{customFields["Tipo de Negociação"]}/options/{options[0]}");

            //                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                    {
            //                        throw new GeneralException(providerResult.Message);
            //                    }

            //                    MoskitCustomField customField = (MoskitCustomField)providerResult.Detail;

            //                    salesType = ToString(customField.Label).ToLower();

            //                    int endPos = ToInt(salesType.IndexOf("-"));

            //                    salesType = ToString(salesType.Substring(0, endPos)).Trim();
            //                }

            //                // Campo EMPRESA
            //                string companyCode = string.Empty;

            //                options = moskitDeal.GetCustomField("CF_POEMywiZiLnxPDdk")?.Options;

            //                if (options != null)
            //                {
            //                    providerResult = moskitProvider.Get<MoskitCustomField>(FormatString("CF_POEMywiZiLnxPDdk/options/{0}", options[0]));

            //                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                    {
            //                        throw new GeneralException(providerResult.Message);
            //                    }

            //                    MoskitCustomField customField = (MoskitCustomField)providerResult.Detail;

            //                    companyCode = ToString(customField.Label).ToLower();

            //                    int endPos = ToInt(companyCode.IndexOf("-"));

            //                    companyCode = ToString(companyCode.Substring(0, endPos)).Trim();
            //                }

            //                // Vou buscar o vendedor
            //                User user = Find<User>($"Number='{moskitDeal.Responsible.Id}'");

            //                if (user == null)
            //                {
            //                    throw new ValidationException($"Usuário para o responsável {moskitDeal.Responsible.Id} não encontrado");
            //                }

            //                //int sellerCode = 2;
            //                int sellerCode = ToInt(user.IntegrationCode);

            //                if (sellerCode == 0)
            //                {
            //                    throw new ValidationException($"Vendedor Sankhya não encontrado para o usuário {user.Name}");
            //                }

            //                string movimentType = "P";
            //                string numNota = moskitDeal.GetCustomField("CF_3nGqEoirCyAe3mYA")?.TextValue;

            //                //
            //                // Criação do pedido
            //                //
            //                SankhyaPedido sankhyaPedido = new SankhyaPedido();
            //                sankhyaPedido.NumNota = null;
            //                sankhyaPedido.CodParceiro = partnerCode;
            //                sankhyaPedido.DataNegociacao = createDate.ToString("dd/MM/yyyy");
            //                sankhyaPedido.CodTipoOperacao = 29; // Pré-orcamento
            //                sankhyaPedido.CodTipoVenda = ToInt(salesType);
            //                sankhyaPedido.CodVendedor = sellerCode;
            //                sankhyaPedido.CodEmpresa = ToInt(companyCode);
            //                sankhyaPedido.TipoMovimento = movimentType;

            //                //sankhyaPedido.Status = "1"; stageName.Equals("Pré-orçamento") || stageName.Equals("Orçamento")
            //                sankhyaPedido.Status = stageName.Equals("Pré-orçamento") ? "1" : "2";

            //                if (IsNullOrEmpty(numNota))
            //                {
            //                    providerResult = sankhyaProvider.Post(sankhyaPedido);

            //                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                    {
            //                        string message = providerResult.Message;

            //                        MoskitDealNote moskitDealNote = new MoskitDealNote();
            //                        moskitDealNote.DealId = moskitDeal.Id;
            //                        moskitDealNote.DateCreated = DateTime.Now;
            //                        moskitDealNote.Description = message;
            //                        moskitDealNote.User = new MoskitUser(moskitDeal.Responsible.Id);

            //                        providerResult = moskitProvider.Post(moskitDealNote);

            //                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                        {
            //                            throw new GeneralException(providerResult.Message);
            //                        }

            //                        // vou voltar o negocio para 'Identificacao do interesse' 
            //                        moskitDeal.Stage = new MoskitStage(294073);

            //                        moskitDeal.CustomFields = new MoskitCustomField[] {
            //                        new MoskitCustomField("CF_3nGqEoirCyAe3mYA", ToString(sankhyaPedido.NumNota)),
            //                    };

            //                        providerResult = moskitProvider.Put(moskitDeal);

            //                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                        {
            //                            throw new GeneralException(providerResult.Message);
            //                        }

            //                        throw new DiscardedException(message);
            //                    }
            //                    else
            //                    {
            //                        sankhyaPedido = (SankhyaPedido)providerResult.Detail;

            //                        moskitDeal.CustomFields = new MoskitCustomField[] {
            //                        new MoskitCustomField("CF_3nGqEoirCyAe3mYA", ToString(sankhyaPedido.NumNota)),
            //                    };

            //                        // moskitDeal.Stage = new MoskitStage(311336);

            //                        providerResult = moskitProvider.Put(moskitDeal);

            //                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                        {
            //                            throw new GeneralException(providerResult.Message);
            //                        }
            //                    }
            //                }
            //                else
            //                {
            //                    sankhyaPedido.NumNota = ToInt(numNota);
            //                }

            //                //
            //                // Itens do pedido
            //                //
            //                List<SankhyaPedidoItem> sankhyaPedidoItems = new List<SankhyaPedidoItem>();

            //                MoskitDealProduct[] moskitDealProducts = moskitDeal.DealProducts;

            //                foreach (MoskitDealProduct moskitDealProduct in moskitDealProducts)
            //                {
            //                    // Dados do produto
            //                    long productId = moskitDealProduct.Product.Id;

            //                    // Buscar produto no moskit
            //                    providerResult = moskitProvider.Get<MoskitProduct>(productId);

            //                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                    {
            //                        throw new GeneralException(providerResult.Message);
            //                    }

            //                    MoskitProduct moskitProduct = (MoskitProduct)providerResult.Detail;

            //                    // Dados do produto
            //                    int productCode = ToInt(StringClear(moskitProduct.Sku, clearOthers: new String[] { "C", "@" }));

            //                    decimal price = moskitDealProduct.Price; // preço está com desconto

            //                    if (price > 0)
            //                    {
            //                        price = ToDecimal(price.ToString().Substring(0, price.ToString().Length - 2) + "," + price.ToString().Substring(price.ToString().Length - 2));
            //                    }

            //                    float quantity = moskitDealProduct.Quantity;

            //                    string productName = moskitProduct.Name;

            //                    int startPos = productName.IndexOf(", Unidade: ");
            //                    productName = productName.Substring(startPos + 11);

            //                    //int endPos = productName.IndexOf(", Grupo: ");
            //                    int endPos = productName.IndexOf(")");
            //                    productName = productName.Substring(0, endPos);

            //                    string unit = StringClear(productName);

            //                    SankhyaPedidoItem sankhyaPedidoItem = new SankhyaPedidoItem();
            //                    ////sankhyaPedidoItem.InformarPreco = "true";
            //                    //sankhyaPedidoItem.NumNota = new SankhyaValueEmpty();
            //                    //// sankhyaPedidoItem.NumNota = new SankhyaValueEmpty(numNota);
            //                    //sankhyaPedidoItem.CodProduto = new SankhyaValueInteger(productCode);
            //                    //sankhyaPedidoItem.QtdNegociada = new SankhyaValueFloat(quantity);
            //                    ////sankhyaPedidoItem.CodLocalOrigem =
            //                    //sankhyaPedidoItem.CodUnidade = new SankhyaValueString(unit);
            //                    //sankhyaPedidoItem.PercDesconto = new SankhyaValueFloat(0);
            //                    //sankhyaPedidoItem.VlrUnitario = new SankhyaValueDecimal(price);
            //                    ////sankhyaPedidoItem.Sequencia = new SankhyaValueInteger(sankhyaPedidoItems.Count + 1);

            //                    sankhyaPedidoItems.Add(sankhyaPedidoItem);
            //                }

            //                SankhyaPedidoItems items = new SankhyaPedidoItems();
            //                items.InformarPreco = "true";
            //                items.Items = sankhyaPedidoItems;

            //                sankhyaPedido.Items = items;

            //                //
            //                // Vou remover todos os itens do pedido, para serem inseridos novamente
            //                // TODO Buscar o pedido antes
            //                //
            //                int x = 0;
            //                foreach (SankhyaPedidoItem item in sankhyaPedidoItems)
            //                {
            //                    SankhyaPedidoItem sankhyaPedidoItem = new SankhyaPedidoItem();
            //                    //sankhyaPedidoItem.NumNota = new SankhyaValueEmpty(numNota);
            //                    //sankhyaPedidoItem.Sequencia = new SankhyaValueInteger(++x);

            //                    providerResult = sankhyaProvider.Delete(sankhyaPedidoItem);

            //                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                    {
            //                        // throw new GeneralException(providerResult.Message);
            //                    }
            //                }

            //                //
            //                // 
            //                //
            //                providerResult = sankhyaProvider.Post(sankhyaPedido);

            //                if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                {
            //                    string message = providerResult.Message;

            //                    MoskitDealNote moskitDealNote = new MoskitDealNote();
            //                    moskitDealNote.DealId = moskitDeal.Id;
            //                    moskitDealNote.DateCreated = DateTime.Now;
            //                    moskitDealNote.Description = message;
            //                    moskitDealNote.User = new MoskitUser(moskitDeal.Responsible.Id);

            //                    providerResult = moskitProvider.Post(moskitDealNote);

            //                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                    {
            //                        throw new GeneralException(providerResult.Message);
            //                    }

            //                    // vou voltar o negocio para 'Identificacao do interesse' 
            //                    moskitDeal.Stage = new MoskitStage(294073);

            //                    //
            //                    //
            //                    //
            //                    providerResult = moskitProvider.Put(moskitDeal);

            //                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                    {
            //                        throw new GeneralException(providerResult.Message);
            //                    }

            //                    throw new DiscardedException(message);
            //                }
            //                else
            //                {
            //                    sankhyaPedido = (SankhyaPedido)providerResult.Detail;
            //                }
            //            }
            //            else if (stageName.Equals("Orçamento"))
            //            {
            //                //
            //                // Enviando para o Orcamento no Sankhya
            //                //
            //                long numeroNota = ToLong(moskitDeal.GetCustomField(customFields["Pré-Orcamento Sankhya"]));

            //                SankhyaPedidoFaturamento sankhyaPedidoFaturamento = new SankhyaPedidoFaturamento();
            //                sankhyaPedidoFaturamento.CodTipOper = 30; // Orcamento
            //                sankhyaPedidoFaturamento.DtFaturamento = DateTime.Now.ToString("dd/MM/yyyy");
            //                sankhyaPedidoFaturamento.TipoFaturamento = "FaturamentoDireto";
            //                sankhyaPedidoFaturamento.DataValidada = true;
            //                // sankhyaPedidoFaturamento.Serie
            //                sankhyaPedidoFaturamento.NotasComMoeda = new SankhyaPedidoFaturamentoNotasComMoeda();
            //                sankhyaPedidoFaturamento.Nota = new SankhyaPedidoFaturamentoNota[] { new SankhyaPedidoFaturamentoNota(numeroNota) };
            //                sankhyaPedidoFaturamento.FaturarTodosItens = true;

            //                providerResult = sankhyaProvider.Post(sankhyaPedidoFaturamento);

            //                if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                {
            //                    string message = providerResult.Message;

            //                    MoskitDealNote moskitDealNote = new MoskitDealNote();
            //                    moskitDealNote.DealId = moskitDeal.Id;
            //                    moskitDealNote.DateCreated = DateTime.Now;
            //                    moskitDealNote.Description = message;
            //                    moskitDealNote.User = new MoskitUser(moskitDeal.Responsible.Id);

            //                    providerResult = moskitProvider.Post(moskitDealNote);

            //                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                    {
            //                        throw new GeneralException(providerResult.Message);
            //                    }

            //                    // vou voltar o negocio para 'Pré-orçamento' 
            //                    moskitDeal.Stage = new MoskitStage(294074);
            //                }
            //                else
            //                {
            //                    sankhyaPedidoFaturamento = (SankhyaPedidoFaturamento)providerResult.Detail;

            //                    moskitDeal.CustomFields = new MoskitCustomField[] {
            //                        new MoskitCustomField(customFields["Orçamento Sankhya"], ToString("181609")),
            //                    };

            //                    providerResult = moskitProvider.Put(moskitDeal);

            //                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                    {
            //                        throw new GeneralException(providerResult.Message);
            //                    }

            //                    ////
            //                    //// Confirmando o orcamento
            //                    ////
            //                    //SankhyaPedidoConfirmacao sankhyaPedidoConfirmacao = new SankhyaPedidoConfirmacao();
            //                    //sankhyaPedidoConfirmacao.NumNota = 181609;

            //                    //providerResult = sankhyaProvider.Post(sankhyaPedidoConfirmacao);

            //                    //if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                    //{
            //                    //    // throw new GeneralException(providerResult.Message);
            //                    //    string message = providerResult.Message;

            //                    //    MoskitDealNote moskitDealNote = new MoskitDealNote();
            //                    //    moskitDealNote.DealId = moskitDeal.Id;
            //                    //    moskitDealNote.DateCreated = DateTime.Now;
            //                    //    moskitDealNote.Description = message;
            //                    //    moskitDealNote.User = new MoskitUser(moskitDeal.Responsible.Id);

            //                    //    providerResult = moskitProvider.Post(moskitDealNote);

            //                    //    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                    //    {
            //                    //        throw new GeneralException(providerResult.Message);
            //                    //    }

            //                    //    // vou voltar o negocio para 'Pré-orçamento' 
            //                    //    moskitDeal.Stage = new MoskitStage(294074);
            //                    //}
            //                    //else
            //                    //{

            //                    //}
            //                }
            //            }
            //            else if (stageName.Equals("Pedido de Venda"))
            //            {
            //                ////
            //                //// Enviando para o Pedido no Sankhya
            //                ////
            //                //long stageId = 311337; // Etapa 'Pedido'

            //                long numeroNota = ToLong(moskitDeal.GetCustomField(customFields["Orçamento Sankhya"]));

            //                SankhyaPedidoFaturamento sankhyaPedidoFaturamento = new SankhyaPedidoFaturamento();
            //                sankhyaPedidoFaturamento.CodTipOper = 31; // Pedido
            //                sankhyaPedidoFaturamento.DtFaturamento = DateTime.Now.ToString("dd/MM/yyyy");
            //                sankhyaPedidoFaturamento.TipoFaturamento = "FaturamentoDireto";
            //                sankhyaPedidoFaturamento.DataValidada = true;
            //                // sankhyaPedidoFaturamento.Serie
            //                sankhyaPedidoFaturamento.NotasComMoeda = new SankhyaPedidoFaturamentoNotasComMoeda();
            //                sankhyaPedidoFaturamento.Nota = new SankhyaPedidoFaturamentoNota[] { new SankhyaPedidoFaturamentoNota(numeroNota) };
            //                sankhyaPedidoFaturamento.FaturarTodosItens = true;

            //                providerResult = sankhyaProvider.Post(sankhyaPedidoFaturamento);

            //                if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                {
            //                    // throw new GeneralException(providerResult.Message);
            //                    string message = providerResult.Message;

            //                    MoskitDealNote moskitDealNote = new MoskitDealNote();
            //                    moskitDealNote.DealId = moskitDeal.Id;
            //                    moskitDealNote.DateCreated = DateTime.Now;
            //                    moskitDealNote.Description = message;
            //                    moskitDealNote.User = new MoskitUser(moskitDeal.Responsible.Id);

            //                    providerResult = moskitProvider.Post(moskitDealNote);

            //                    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
            //                    {
            //                        throw new GeneralException(providerResult.Message);
            //                    }
            //                }
            //            }

            //            // Atualizo o evento
            //            @event.Status = Event.Success;
            //            @event.StatusReason = "Processado com sucesso";
            //            @event.StatusDetail = null;
            //        }
            //        catch (Exception e)
            //        {
            //            HandleEventException(e, @event);
            //        }

            //        object ret = Update(@event);

            //        if (ret != null)
            //        {
            //            throw new GeneralException(ret);
            //        }
            //    }
            //}
            //catch (Exception e)
            //{
            //    Log(e);
            //}

            //Log("TaskMonitorarNegocioMoskitParaPedidoSankhya finalizado");

            //Delay(60);
        }

        /// <summary>
        /// PUBLICADO
        /// Ao mover o negocio para o PRE-ORCAMENTO, gerar apenas o cabecalho do pre-orcamento no SANKHYA
        /// - Atualizar o CODIGO DO PRE-ORCAMENTO no MOSKIT
        /// </summary>
        private async Task TaskMonitorarMudancaFaseNegocioMoskitParaSankhya(CancellationToken token)
        {
            try
            {
                //ProviderBase moskitProvider = GetProvider<MoskitProvider>("96bce9d8-0e1d-4246-9310-b04600ae5ecd");
                ProviderBase moskitProvider = await GetProviderAsync<MoskitProvider>();

                //ProviderBase sankhyaProvider = GetProvider<SankhyaProvider>("099b217e-d03b-49dd-94cc-b0830045fc93");
                ProviderBase sankhyaProvider = await GetProviderAsync<SankhyaProvider>();

                Dictionary<string, string> dealCustomFields = null;

                var events = ListAsync<Event>(
                    $"Type=2 " +
                    $"And Status='{Event.Unprocessed}'",
                    "CreateDateTime ASC"
                );

                await foreach (Event @event in events.WithCancellation(token))
                {
                    //// Caso o servico de automação não esteja rodando
                    //if (!IsRunning)
                    //{
                    //    throw new ValidationException("Automação foi parada");
                    //}

                    object ret;

                    try
                    {
                        // Dados do eventos
                        string eventText = ToString(@event.EventText);
                        JObject rawData = ToJObject(ToJObject(eventText)["raw"]);
                        JObject data = ToJObject(rawData["after"]);

                        long dealId = ToLong(data["id"]);
                        long stageId = ToLong(data["stage"]["id"]);

                        if (stageId != 294074)
                            throw new DiscardedException($"Somente a etapa Pré-Orcamento é monitorada");

                        if (dealCustomFields == null)
                        {
                            dealCustomFields = await moskitProvider.ListAsync<MoskitCustomField>()
                                .Where(e => e.Module.Equals("DEAL"))
                                .ToDictionaryAsync(e => e.Name, e => e.Id);
                        }

                        //
                        // Buscar o negocio
                        //
                        ProviderResult providerResult = moskitProvider.Get<MoskitDeal>(dealId);

                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                            throw new GeneralException(providerResult.Message);

                        MoskitDeal moskitDeal = (MoskitDeal)providerResult.Detail;

                        bool found = moskitDeal != null;

                        if (!found)
                            throw new FailedException($"Négocio não encontrado {dealId}");

                        long? companyId = moskitDeal.Companies?.FirstOrDefault()?.Id;

                        if (companyId == 0)
                            throw new FailedException("Empresa não informada para o negocio");

                        int preOrcamento = ToInt(StringClear(moskitDeal.GetCustomField(dealCustomFields["Pré-Orcamento Sankhya"])?.TextValue));

                        if (preOrcamento != 0)
                            throw new FailedException($"O négocio já tem um pré-orcamento no Sankhya");

                        //
                        // Busca a empresa
                        //
                        providerResult = await moskitProvider.GetAsync<MoskitCompany>(companyId);

                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                            throw new GeneralException(providerResult.Message);

                        MoskitCompany moskitCompany = (MoskitCompany)providerResult.Detail;

                        if (moskitCompany == null)
                            throw new FailedException($"Empresa não encontrada");

                        // Dados do negocio
                        int partnerCode = ToInt(StringClear(moskitCompany.GetCustomField("CF_G21qVoUlCe3PGMAX")?.TextValue, clearOthers: new String[] { "C", "@" }));

                        if (partnerCode == 0)
                        {
                            //throw new ValidationException($"Código da empresa Sankhya não informado");

                            SankhyaParceiro sankhyaParceiro = sankhyaProvider.List<SankhyaParceiro>(
                                new SankhyaProviderParam($"CGC_CPF='{StringClear(moskitCompany.Cnpj)}'")
                            ).FirstOrDefault();

                            partnerCode = ToInt(sankhyaParceiro?.Codigo);

                            if (partnerCode == 0)
                                throw new FailedException($"Empresa não encontrada no Sankhya");
                        }

                        //DateTime createDate = DateTime.Today;
                        // int operationCode = 29;

                        //int salesType = 27; // vendedor vai escolher em um combo (tipo de negociacao)
                        // https://developer.sankhya.com.br/reference/get_tiponegociacao
                        string salesType = string.Empty;

                        // 
                        long[] options = moskitDeal.GetCustomField("CF_rpGmBPiLinwWWqeR")?.Options;
                        //long[] options = moskitDeal.GetCustomField(customFields["Tipo de Negociação"])?.Options;

                        if (options != null)
                        {
                            providerResult = await moskitProvider.GetAsync<MoskitCustomField>(FormatString("CF_rpGmBPiLinwWWqeR/options/{0}", options[0]));
                            //providerResult = moskitProvider.Get<MoskitCustomField>($"{customFields["Tipo de Negociação"]}/options/{options[0]}");

                            if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                                throw new GeneralException(providerResult.Message);

                            MoskitCustomField customField = (MoskitCustomField)providerResult.Detail;

                            salesType = ToString(customField.Label).ToLower();

                            int endPos = ToInt(salesType.IndexOf("-"));

                            salesType = ToString(salesType.Substring(0, endPos)).Trim();
                        }

                        // Campo EMPRESA
                        string companyCode = string.Empty;

                        options = moskitDeal.GetCustomField("CF_POEMywiZiLnxPDdk")?.Options;

                        if (options != null)
                        {
                            providerResult = await moskitProvider.GetAsync<MoskitCustomField>(FormatString("CF_POEMywiZiLnxPDdk/options/{0}", options[0]));

                            if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                                throw new GeneralException(providerResult.Message);

                            MoskitCustomField customField = (MoskitCustomField)providerResult.Detail;

                            companyCode = ToString(customField.Label).ToLower();

                            int endPos = ToInt(companyCode.IndexOf("-"));

                            companyCode = ToString(companyCode.Substring(0, endPos)).Trim();
                        }

                        //
                        // Vou buscar o vendedor
                        //
                        //User user = Find<User>($"Number='{moskitDeal.Responsible.Id}'");

                        //if (user == null)
                        //{
                        //    throw new ValidationException($"Usuário para o responsável {moskitDeal.Responsible.Id} não encontrado");
                        //}

                        ////int sellerCode = 2;
                        //int sellerCode = ToInt(user.IntegrationCode);

                        //if (sellerCode == 0)
                        //{
                        //    throw new ValidationException($"Vendedor Sankhya não encontrado para o usuário {user.Name}");
                        //}

                        providerResult = await moskitProvider.GetAsync<MoskitUser>(moskitDeal.Responsible.Id);

                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                            throw new GeneralException(providerResult.Message);

                        MoskitUser moskitUser = (MoskitUser)providerResult.Detail;

                        string emailVendedor = moskitUser?.Username;

                        SankhyaVendedor sankhyaVendedor = sankhyaProvider.List<SankhyaVendedor>(
                            new SankhyaProviderParam($"EMAIL='{moskitUser?.Username}'")
                        ).FirstOrDefault();

                        int sellerCode = ToInt(sankhyaVendedor?.Codigo);

                        if (sellerCode == 0)
                            throw new ValidationException($"Vendedor Sankhya não encontrado para o usuário {moskitUser.Name}");

                        //
                        //
                        //
                        //string movimentType = "P";
                        //string numNota = moskitDeal.GetCustomField("CF_3nGqEoirCyAe3mYA")?.TextValue;

                        //
                        // Criação do pedido
                        //
                        SankhyaPedido sankhyaPedido = new SankhyaPedido();
                        sankhyaPedido.NumNota = null;
                        sankhyaPedido.CodParceiro = partnerCode;
                        sankhyaPedido.DataNegociacao = DateTime.Today.ToString("dd/MM/yyyy");
                        sankhyaPedido.CodTipoOperacao = 29; // Pré-orcamento
                        sankhyaPedido.CodTipoVenda = ToInt(salesType);
                        sankhyaPedido.CodVendedor = sellerCode;
                        //sankhyaPedido.CodVendedor = 21;
                        //sankhyaPedido.CodUsuarioInc = 56;
                        sankhyaPedido.CodEmpresa = ToInt(companyCode);
                        sankhyaPedido.TipoMovimento = "P";
                        sankhyaPedido.Status = "1";
                        sankhyaPedido.CentroResultado = 103;
                        sankhyaPedido.TipoFrete = "N";
                        sankhyaPedido.CifFob = "C";
                        sankhyaPedido.CodNatureza = 1010000;

                        providerResult = sankhyaProvider.Post(sankhyaPedido);

                        //if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        //{
                        //    string message = providerResult.Message;

                        //    MoskitDealNote moskitDealNote = new MoskitDealNote();
                        //    moskitDealNote.DealId = moskitDeal.Id;
                        //    moskitDealNote.DateCreated = DateTime.Now;
                        //    moskitDealNote.Description = message;
                        //    moskitDealNote.User = new MoskitUser(moskitDeal.Responsible.Id);

                        //    providerResult = moskitProvider.Post(moskitDealNote);

                        //    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        //    {
                        //        throw new GeneralException(providerResult.Message);
                        //    }

                        //    //// vou voltar o negocio para 'Identificacao do interesse' 
                        //    //moskitDeal.Stage = new MoskitStage(294073);

                        //    moskitDeal.CustomFields = new MoskitCustomField[] {
                        //        new MoskitCustomField("CF_3nGqEoirCyAe3mYA", ToString(sankhyaPedido.NumNota)),
                        //    };

                        //    providerResult = moskitProvider.Put(moskitDeal);

                        //    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        //    {
                        //        throw new GeneralException(providerResult.Message);
                        //    }

                        //    throw new DiscardedException(message);
                        //}
                        //else
                        //{
                        //    sankhyaPedido = (SankhyaPedido)providerResult.Detail;

                        //    // moskitDeal.Stage = new MoskitStage(311336);

                        //    moskitDeal.CustomFields = new MoskitCustomField[] {
                        //        new MoskitCustomField("CF_3nGqEoirCyAe3mYA", ToString(sankhyaPedido.NumNota)),
                        //    };

                        //    providerResult = moskitProvider.Put(moskitDeal);

                        //    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        //    {
                        //        throw new GeneralException(providerResult.Message);
                        //    }

                        //    //
                        //    // Crio um evento tipo = 5 para ser processado futuramente
                        //    //
                        //    Event newEvent = new Event();
                        //    newEvent.Type = 5;
                        //    newEvent.Status = "00";
                        //    newEvent.EventText = ToJson(new { negocioMoskit = dealId, orcamentoSankhya = sankhyaPedido.NumNota });
                        //    newEvent.StatusReason = "Aguardando processamento";
                        //    newEvent.StatusDetail = null;

                        //    ret = Add(newEvent);

                        //    if (ret != null)
                        //    {
                        //        throw new GeneralException(ret);
                        //    }
                        //}

                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                            throw new GeneralException(providerResult.Message);

                        sankhyaPedido = (SankhyaPedido)providerResult.Detail;

                        if (!IsNullOrEmpty(sankhyaPedido.Aviso))
                        {
                            MoskitDealNote moskitDealNote = new MoskitDealNote();
                            moskitDealNote.DealId = moskitDeal.Id;
                            moskitDealNote.DateCreated = DateTime.Now;
                            moskitDealNote.Description = sankhyaPedido.Aviso;
                            moskitDealNote.User = new MoskitUser(moskitDeal.Responsible.Id);

                            providerResult = await moskitProvider.PostAsync(moskitDealNote);

                            if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                                throw new GeneralException(providerResult.Message);
                        }

                        moskitDeal.CustomFields = new MoskitCustomField[] {
                            new MoskitCustomField("CF_3nGqEoirCyAe3mYA", ToString(sankhyaPedido.NumNota)),
                        };

                        providerResult = await moskitProvider.PutAsync(moskitDeal);

                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                            throw new GeneralException(providerResult.Message);

                        //
                        // Crio um evento tipo = 5 para ser processado futuramente
                        //
                        if (!IsNullOrEmpty(sankhyaPedido.NumNota))
                        {
                            Event newEvent = new Event();
                            newEvent.Type = 5;
                            newEvent.Status = "00";
                            newEvent.EventText = ToJson(new
                            {
                                negocioMoskit = dealId,
                                orcamentoSankhya = sankhyaPedido.NumNota
                            });
                            newEvent.StatusReason = "Aguardando processamento";
                            newEvent.StatusDetail = null;

                            ret = await AddAsync(newEvent);

                            if (ret != null)
                                throw new GeneralException(ret);
                        }
                        //if (IsNullOrEmpty(numNota))
                        //{

                        //}
                        //else
                        //{
                        //    sankhyaPedido.NumNota = ToInt(numNota);
                        //}

                        ////
                        //// Itens do pedido
                        ////
                        //List<SankhyaPedidoItem> sankhyaPedidoItems = new List<SankhyaPedidoItem>();

                        //MoskitDealProduct[] moskitDealProducts = moskitDeal.DealProducts;

                        //foreach (MoskitDealProduct moskitDealProduct in moskitDealProducts)
                        //{
                        //    // Dados do produto
                        //    long productId = moskitDealProduct.Product.Id;

                        //    // Buscar produto no moskit
                        //    providerResult = moskitProvider.Get<MoskitProduct>(productId);

                        //    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        //    {
                        //        throw new GeneralException(providerResult.Message);
                        //    }

                        //    MoskitProduct moskitProduct = (MoskitProduct)providerResult.Detail;

                        //    // Dados do produto
                        //    int productCode = ToInt(StringClear(moskitProduct.Sku, clearOthers: new String[] { "C", "@" }));

                        //    decimal price = moskitDealProduct.Price; // preço está com desconto

                        //    if (price > 0)
                        //    {
                        //        price = ToDecimal(price.ToString().Substring(0, price.ToString().Length - 2) + "," + price.ToString().Substring(price.ToString().Length - 2));
                        //    }

                        //    float quantity = moskitDealProduct.Quantity;

                        //    string productName = moskitProduct.Name;

                        //    int startPos = productName.IndexOf(", Unidade: ");
                        //    productName = productName.Substring(startPos + 11);

                        //    //int endPos = productName.IndexOf(", Grupo: ");
                        //    int endPos = productName.IndexOf(")");
                        //    productName = productName.Substring(0, endPos);

                        //    string unit = StringClear(productName);

                        //    SankhyaPedidoItem sankhyaPedidoItem = new SankhyaPedidoItem();
                        //    //sankhyaPedidoItem.InformarPreco = "true";
                        //    sankhyaPedidoItem.NumNota = new SankhyaValueEmpty();
                        //    // sankhyaPedidoItem.NumNota = new SankhyaValueEmpty(numNota);
                        //    sankhyaPedidoItem.CodProduto = new SankhyaValueInteger(productCode);
                        //    sankhyaPedidoItem.QtdNegociada = new SankhyaValueFloat(quantity);
                        //    //sankhyaPedidoItem.CodLocalOrigem =
                        //    sankhyaPedidoItem.CodUnidade = new SankhyaValueString(unit);
                        //    sankhyaPedidoItem.PercDesconto = new SankhyaValueFloat(0);
                        //    sankhyaPedidoItem.VlrUnitario = new SankhyaValueDecimal(price);
                        //    //sankhyaPedidoItem.Sequencia = new SankhyaValueInteger(sankhyaPedidoItems.Count + 1);

                        //    sankhyaPedidoItems.Add(sankhyaPedidoItem);
                        //}

                        //SankhyaPedidoItems items = new SankhyaPedidoItems();
                        //items.InformarPreco = "true";
                        //items.Items = sankhyaPedidoItems;

                        //sankhyaPedido.Items = items;

                        ////
                        //// Vou remover todos os itens do pedido, para serem inseridos novamente
                        //// TODO Buscar o pedido antes
                        ////
                        //int x = 0;
                        //foreach (SankhyaPedidoItem item in sankhyaPedidoItems)
                        //{
                        //    SankhyaPedidoItem sankhyaPedidoItem = new SankhyaPedidoItem();
                        //    sankhyaPedidoItem.NumNota = new SankhyaValueEmpty(numNota);
                        //    sankhyaPedidoItem.Sequencia = new SankhyaValueInteger(++x);

                        //    providerResult = sankhyaProvider.Delete(sankhyaPedidoItem);

                        //    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        //    {
                        //        // throw new GeneralException(providerResult.Message);
                        //    }
                        //}

                        ////
                        //// 
                        ////
                        //providerResult = sankhyaProvider.Post(sankhyaPedido);

                        //if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        //{
                        //    string message = providerResult.Message;

                        //    MoskitDealNote moskitDealNote = new MoskitDealNote();
                        //    moskitDealNote.DealId = moskitDeal.Id;
                        //    moskitDealNote.DateCreated = DateTime.Now;
                        //    moskitDealNote.Description = message;
                        //    moskitDealNote.User = new MoskitUser(moskitDeal.Responsible.Id);

                        //    providerResult = moskitProvider.Post(moskitDealNote);

                        //    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        //    {
                        //        throw new GeneralException(providerResult.Message);
                        //    }

                        //    // vou voltar o negocio para 'Identificacao do interesse' 
                        //    moskitDeal.Stage = new MoskitStage(294073);

                        //    //
                        //    //
                        //    //
                        //    providerResult = moskitProvider.Put(moskitDeal);

                        //    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        //    {
                        //        throw new GeneralException(providerResult.Message);
                        //    }

                        //    throw new DiscardedException(message);
                        //}
                        //else
                        //{
                        //    sankhyaPedido = (SankhyaPedido)providerResult.Detail;
                        //}

                        // Atualizo o evento
                        @event.Status = Event.Success;
                        @event.StatusReason = "Processado com sucesso";
                        @event.StatusDetail = null;
                    }
                    catch (Exception e)
                    {
                        HandleEventException(e, @event);
                    }

                    ret = await UpdateAsync(@event);

                    if (ret != null)
                        throw new GeneralException(ret);
                }
            }
            catch (Exception e)
            {
                await LogAsync(e);
            }

            //Log("TaskMonitorarMudancaFaseNegocioMoskitParaSankhya finalizado");

            //Delay(60);
        }

        /// <summary>
        /// PUBLICADO
        /// Monitorar os negocios no MOSKIT e ir atualizando cada negocio conforme o pre-orcamento é atualizado no SANKHYA
        /// - Atualizar os produtos
        /// - Atualizar as etapas negocios(PEDIDO)
        /// - Caso o pre-orcamento seja REPROVADO no SANKHYA mover o negocio no MOSKIT para PERDEU
        /// - Caso o pre-orcamento seja FATURADA no SANKHYA mover o negocio no MOSKIT para GANHOU
        /// </summary>
        public async Task TaskMonitorarOrcamentoSankhya(CancellationToken token)
        {
            try
            {
                //ProviderBase moskitProvider = GetProvider<MoskitProvider>("96bce9d8-0e1d-4246-9310-b04600ae5ecd");
                ProviderBase moskitProvider = await GetProviderAsync<MoskitProvider>();

                //ProviderBase sankhyaProvider = GetProvider<SankhyaProvider>("099b217e-d03b-49dd-94cc-b0830045fc93");
                ProviderBase sankhyaProvider = await GetProviderAsync<SankhyaProvider>();

                Dictionary<string, string> customFields = null;

                var events = ListAsync<Event>(
                    $"Type=5 " +
                    $"And Status='{Event.Unprocessed}'",
                    "CreateDateTime ASC"
                );

                await foreach (Event @event in events.WithCancellation(token))
                {
                    //// Caso o servico de automação não esteja rodando
                    //if (!IsRunning)
                    //{
                    //    throw new ValidationException("Automação foi parada");
                    //}

                    object ret;

                    try
                    {
                        if (customFields == null)
                        {
                            customFields = await moskitProvider.ListAsync<MoskitCustomField>()
                                .Where(e => e.Module.Equals("DEAL"))
                                .ToDictionaryAsync(e => e.Name, e => e.Id);
                        }

                        // Dados do eventos
                        string eventText = ToString(@event.EventText);
                        JObject data = ToJObject(eventText);

                        long dealId = ToLong(data["negocioMoskit"]);
                        long budgetId = ToLong(data["orcamentoSankhya"]);

                        //
                        // Buscar o negocio
                        //
                        ProviderResult providerResult = await moskitProvider.GetAsync<MoskitDeal>(dealId);

                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                            throw new GeneralException(providerResult.Message);

                        MoskitDeal moskitDeal = (MoskitDeal)providerResult.Detail;

                        bool found = moskitDeal != null;

                        if (!found)
                            throw new FailedException($"Négocio não encontrado {dealId}");

                        if (!moskitDeal.Status.Equals(MoskitDeal.OPEN))
                            throw new DiscardedException($"O negócio precisa esta em aberto");

                        //
                        //
                        //
                        long preOrcamento = ToLong(budgetId);
                        long orcamento = ToLong(moskitDeal.GetCustomField(customFields["Orçamento Sankhya"])?.TextValue);
                        long pedido = ToLong(moskitDeal.GetCustomField(customFields["Pedido Sankhya"])?.TextValue);
                        long nota = ToLong(moskitDeal.GetCustomField(customFields["Nota Sankhya"])?.TextValue);
                        long operacao = 29;
                        decimal vlrNota = 0;
                        Dictionary<string, object> row;

                        SankhyaProviderParam sankhyaProviderParam = new SankhyaProviderParam();
                        List<SankhyaQuery> sankhyaQueryResultList = null;

                        //sankhyaProviderParam = new SankhyaProviderParam();
                        //sankhyaProviderParam.Sql = $"SELECT * FROM TGFVAR WHERE NUNOTAORIG={preOrcamento}";

                        //sankhyaQueryResultList = sankhyaProvider.List<SankhyaQuery>(sankhyaProviderParam).ToList();

                        //orcamento = ToLong(sankhyaQueryResultList.FirstOrDefault()?.Rows.FirstOrDefault()?["NUNOTA"]);

                        //if (orcamento != 0)
                        //{
                        //    sankhyaProviderParam.Sql = $"SELECT CODTIPOPER,VLRNOTA FROM TGFCAB WHERE NUNOTA={orcamento}";

                        //    sankhyaQueryResultList = sankhyaProvider.List<SankhyaQuery>(sankhyaProviderParam).ToList();

                        //    row = sankhyaQueryResultList.FirstOrDefault()?.Rows.FirstOrDefault();

                        //    operacao = ToLong(row?["CODTIPOPER"]);
                        //    vlrNota = ToDecimal(row?["VLRNOTA"]);

                        //    //
                        //    //
                        //    //
                        //    sankhyaProviderParam.Sql = $"SELECT * FROM TGFVAR WHERE NUNOTAORIG={orcamento}";

                        //    sankhyaQueryResultList = sankhyaProvider.List<SankhyaQuery>(sankhyaProviderParam).ToList();

                        //    pedido = ToLong(sankhyaQueryResultList.FirstOrDefault()?.Rows.FirstOrDefault()?["NUNOTA"]);

                        //    if (pedido != 0)
                        //    {
                        //        sankhyaProviderParam.Sql = $"SELECT CODTIPOPER,VLRNOTA FROM TGFCAB WHERE NUNOTA={pedido}";

                        //        sankhyaQueryResultList = sankhyaProvider.List<SankhyaQuery>(sankhyaProviderParam).ToList();

                        //        row = sankhyaQueryResultList.FirstOrDefault()?.Rows.FirstOrDefault();

                        //        operacao = ToLong(row?["CODTIPOPER"]);
                        //        vlrNota = ToDecimal(row?["VLRNOTA"]);

                        //        //
                        //        //
                        //        //
                        //        sankhyaProviderParam.Sql = $"SELECT * FROM TGFVAR WHERE NUNOTAORIG={pedido}";

                        //        sankhyaQueryResultList = sankhyaProvider.List<SankhyaQuery>(sankhyaProviderParam).ToList();

                        //        nota = ToLong(sankhyaQueryResultList.FirstOrDefault()?.Rows.FirstOrDefault()?["NUNOTA"]);

                        //        if (nota != 0)
                        //        {
                        //            sankhyaProviderParam.Sql = $"SELECT CODTIPOPER,VLRNOTA FROM TGFCAB WHERE NUNOTA={nota}";

                        //            sankhyaQueryResultList = sankhyaProvider.List<SankhyaQuery>(sankhyaProviderParam).ToList();

                        //            row = sankhyaQueryResultList.FirstOrDefault()?.Rows.FirstOrDefault();

                        //            operacao = ToLong(row?["CODTIPOPER"]);
                        //            vlrNota = ToDecimal(row?["VLRNOTA"]);
                        //        }
                        //    }
                        //}

                        bool changed = false;
                        bool canceled = false;
                        MoskitDealNote moskitDealNote = null;

                        if (orcamento == 0)
                        {
                            sankhyaProviderParam.Sql = $"SELECT * FROM TGFVAR WHERE NUNOTAORIG={preOrcamento}";

                            sankhyaQueryResultList = sankhyaProvider.List<SankhyaQuery>(sankhyaProviderParam).ToList();

                            orcamento = ToLong(sankhyaQueryResultList.FirstOrDefault()?.Rows.FirstOrDefault()?["NUNOTA"]);

                            if (orcamento != 0)
                            {
                                sankhyaProviderParam.Sql = $"SELECT CODTIPOPER,VLRNOTA FROM TGFCAB WHERE NUNOTA={orcamento}";

                                sankhyaQueryResultList = sankhyaProvider.List<SankhyaQuery>(sankhyaProviderParam).ToList();

                                row = sankhyaQueryResultList.FirstOrDefault()?.Rows.FirstOrDefault();

                                operacao = ToLong(row?["CODTIPOPER"]);
                                vlrNota = ToDecimal(row?["VLRNOTA"]);

                                //
                                //
                                //
                                List<MoskitDealProduct> moskitDealProducts = new List<MoskitDealProduct>();

                                sankhyaProviderParam = new SankhyaProviderParam();
                                sankhyaProviderParam.Filter = $"this.NUNOTA={orcamento}";

                                List<SankhyaPedidoItem> sankhyaPedidoItems = sankhyaProvider.List<SankhyaPedidoItem>(
                                    sankhyaProviderParam
                                ).ToList();

                                foreach (SankhyaPedidoItem sankhyaPedidoItem in sankhyaPedidoItems)
                                {
                                    // Busco o produto no moskit
                                    var moskitProducts = await moskitProvider.ListAsync<MoskitProduct>(
                                        new MoskitProviderParam("sku", "like", new object[] { ToString(sankhyaPedidoItem.ProdutoCodigo) })
                                    ).ToListAsync();

                                    MoskitProduct moskitProduct = moskitProducts.FirstOrDefault(e => ToString(e.Sku).Equals(ToString(sankhyaPedidoItem.ProdutoCodigo)));

                                    if (moskitProduct == null)
                                    {
                                        moskitProduct = new MoskitProduct();
                                        moskitProduct.CreatedBy = moskitDeal.Responsible;
                                        moskitProduct.Sku = ToString(sankhyaPedidoItem.ProdutoCodigo);
                                        moskitProduct.Name = sankhyaPedidoItem.Produto?.Descricao;
                                        moskitProduct.Price = ToLong(StringClear(ToDecimal(sankhyaPedidoItem.VlrUnitario).ToString("c2"), clearOthers: new string[] { ",", ".", "R$" }));
                                        moskitProduct.Active = true;

                                        providerResult = await moskitProvider.PostAsync(moskitProduct);

                                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                                            throw new GeneralException(providerResult.Message);
                                    }

                                    MoskitDealProduct moskitDealProduct = new MoskitDealProduct();
                                    moskitDealProduct.Product = moskitProduct;
                                    moskitDealProduct.Quantity = ToLong(sankhyaPedidoItem.QtdNegociada);
                                    moskitDealProduct.Price = moskitProduct.Price;

                                    moskitDealProducts.Add(moskitDealProduct);
                                }

                                moskitDeal.DealProducts = moskitDealProducts.ToArray();

                                //if (moskitDeal.Stage.Id == 311336)
                                //{
                                //    throw new ValidationException("Nada mudou");
                                //}

                                moskitDeal.Stage = new MoskitStage(311336); //orcamento

                                changed = true;
                            }
                        }
                        else if (pedido == 0)
                        {
                            sankhyaProviderParam.Sql = $"SELECT * FROM TGFVAR WHERE NUNOTAORIG={orcamento}";

                            sankhyaQueryResultList = sankhyaProvider.List<SankhyaQuery>(sankhyaProviderParam).ToList();

                            pedido = ToLong(sankhyaQueryResultList.FirstOrDefault()?.Rows.FirstOrDefault()?["NUNOTA"]);

                            if (pedido != 0)
                            {
                                sankhyaProviderParam.Sql = $"SELECT CODTIPOPER, VLRNOTA FROM TGFCAB WHERE NUNOTA={pedido}";

                                sankhyaQueryResultList = sankhyaProvider.List<SankhyaQuery>(sankhyaProviderParam).ToList();

                                row = sankhyaQueryResultList.FirstOrDefault()?.Rows.FirstOrDefault();

                                operacao = ToLong(row?["CODTIPOPER"]);
                                vlrNota = ToDecimal(row?["VLRNOTA"]);

                                moskitDeal.Stage = new MoskitStage(311337); // pedido

                                changed = true;
                            }
                        }
                        else if (nota == 0)
                        {
                            sankhyaProviderParam.Sql = $"SELECT * FROM TGFVAR WHERE NUNOTAORIG={pedido}";

                            sankhyaQueryResultList = sankhyaProvider.List<SankhyaQuery>(sankhyaProviderParam).ToList();

                            nota = ToLong(sankhyaQueryResultList.FirstOrDefault()?.Rows.FirstOrDefault()?["NUNOTA"]);

                            if (nota != 0)
                            {
                                sankhyaProviderParam.Sql = $"SELECT CODTIPOPER,VLRNOTA FROM TGFCAB WHERE NUNOTA={nota}";

                                sankhyaQueryResultList = sankhyaProvider.List<SankhyaQuery>(sankhyaProviderParam).ToList();

                                row = sankhyaQueryResultList.FirstOrDefault()?.Rows.FirstOrDefault();

                                operacao = ToLong(row?["CODTIPOPER"]);
                                vlrNota = ToDecimal(row?["VLRNOTA"]);

                                //moskitDeal.Stage = new MoskitStage(0);
                                moskitDeal.Status = MoskitDeal.WON;
                                moskitDeal.CloseDate = DateTime.Today;

                                changed = true;
                            }
                        }
                        //else
                        //{
                        //    //moskitDeal.Stage = new MoskitStage(0);
                        //    moskitDeal.Status = MoskitDeal.LOST;
                        //    moskitDeal.LostReason = new MoskitIdentity(197243);
                        //    moskitDeal.CloseDate = DateTime.Today;

                        //    changed = true;
                        //}

                        //
                        // Cancelado
                        //
                        sankhyaProviderParam = new SankhyaProviderParam();
                        sankhyaProviderParam.Sql = $"SELECT * FROM TGFCAN WHERE NUNOTA={preOrcamento}";

                        sankhyaQueryResultList = sankhyaProvider.List<SankhyaQuery>(sankhyaProviderParam).ToList();

                        row = sankhyaQueryResultList.FirstOrDefault()?.Rows.FirstOrDefault();

                        if (row != null)
                        {
                            preOrcamento = 0;
                            orcamento = 0;
                            pedido = 0;
                            nota = 0;
                            string motivoCanc = ToString(row?["MOTCANCEL"]);
                            string dataCanc = ToString(row?["DTCANC"]);

                            //
                            // Valter Batista, 30/08/2024
                            // Conforme o Alexandre, tudo que cancelar, vai para Perdeu.
                            //
                            moskitDeal.Status = MoskitDeal.LOST;
                            moskitDeal.LostReason = new MoskitIdentity(197243);
                            moskitDeal.CloseDate = DateTime.Today;
                            //moskitDeal.Stage = new MoskitStage(0);
                            //moskitDeal.Stage = new MoskitStage(294073); // Identificacao de interesse

                            moskitDealNote = new MoskitDealNote();
                            moskitDealNote.DealId = moskitDeal.Id;
                            moskitDealNote.DateCreated = DateTime.Now;
                            moskitDealNote.Description = $"Pre-Orçamento cancelado no Sankhya, {motivoCanc} em {dataCanc}";
                            moskitDealNote.User = new MoskitUser(moskitDeal.Responsible.Id);

                            changed = true;

                            canceled = true;
                        }

                        ////
                        ////
                        ////
                        //long id = preOrcamento;

                        //if (orcamento != 0)
                        //{
                        //    id = ToLong(orcamento);
                        //}

                        //if (pedido != 0)
                        //{
                        //    id = ToLong(pedido);
                        //}

                        //if (nota != 0)
                        //{
                        //    id = ToLong(nota);
                        //}

                        //List<MoskitDealProduct> moskitDealProducts = new List<MoskitDealProduct>();

                        //sankhyaProviderParam = new SankhyaProviderParam();
                        //sankhyaProviderParam.Filter = $"this.NUNOTA={id}";

                        //List<SankhyaPedidoItem> sankhyaPedidoItems = sankhyaProvider.List<SankhyaPedidoItem>(
                        //    sankhyaProviderParam
                        //).ToList();

                        //foreach (SankhyaPedidoItem sankhyaPedidoItem in sankhyaPedidoItems)
                        //{
                        //    // Busco o produto no moskit
                        //    MoskitProduct moskitProduct = moskitProvider.List<MoskitProduct>(
                        //        new MoskitProviderParam("sku", "like", new object[] { ToString(sankhyaPedidoItem.CodProduto) })
                        //    )?.FirstOrDefault(e => ToString(e.Sku).Equals(ToString(sankhyaPedidoItem.CodProduto)));

                        //    if (moskitProduct == null)
                        //    {
                        //        moskitProduct = new MoskitProduct();
                        //        moskitProduct.CreatedBy = moskitDeal.Responsible;
                        //        moskitProduct.Sku = ToString(sankhyaPedidoItem.CodProduto);
                        //        moskitProduct.Name = sankhyaPedidoItem.Descricao;
                        //        moskitProduct.Price = ToLong(StringClear(ToDecimal(sankhyaPedidoItem.VlrUnitario).ToString("c2"), clearOthers: new string[] { ",", ".", "R$" }));
                        //        moskitProduct.Active = true;

                        //        providerResult = moskitProvider.Post(moskitProduct);

                        //        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        //        {
                        //            throw new GeneralException(providerResult.Message);
                        //        }
                        //    }

                        //    MoskitDealProduct moskitDealProduct = new MoskitDealProduct();
                        //    moskitDealProduct.Product = moskitProduct;
                        //    moskitDealProduct.Quantity = ToLong(sankhyaPedidoItem.QtdNegociada);
                        //    moskitDealProduct.Price = moskitProduct.Price;

                        //    moskitDealProducts.Add(moskitDealProduct);
                        //}

                        //moskitDeal.DealProducts = moskitDealProducts.ToArray();

                        ////
                        ////
                        ////
                        //switch (operacao)
                        //{
                        //    case 29: break;
                        //    case 30:

                        //        if (moskitDeal.Stage.Id == 311336)
                        //        {
                        //            throw new ValidationException("Nada mudou");
                        //        }

                        //        moskitDeal.Stage = new MoskitStage(311336); //orcamento

                        //        break;

                        //    case 31:

                        //        if (moskitDeal.Stage.Id == 311337)
                        //        {
                        //            throw new ValidationException("Nada mudou");
                        //        }

                        //        moskitDeal.Stage = new MoskitStage(311337); //pedido

                        //        break;

                        //    case 9000:
                        //        //moskitDeal.Stage = new MoskitStage(0);
                        //        moskitDeal.Status = MoskitDeal.WON;
                        //        moskitDeal.CloseDate = DateTime.Today;

                        //        break;

                        //    case 3: // Perdido
                        //            //moskitDeal.Stage = new MoskitStage(0);
                        //        moskitDeal.Status = MoskitDeal.LOST;
                        //        moskitDeal.LostReason = new MoskitIdentity(197243);
                        //        moskitDeal.CloseDate = DateTime.Today;

                        //        break;
                        //}

                        //
                        //
                        //
                        if (changed)
                        {
                            moskitDeal.CustomFields = new MoskitCustomField[] {
                                new MoskitCustomField(ToString(customFields["Pré-Orcamento Sankhya"]), ToString(preOrcamento)),
                                new MoskitCustomField(ToString(customFields["Orçamento Sankhya"]), ToString(orcamento)),
                                new MoskitCustomField(ToString(customFields["Pedido Sankhya"]), ToString(pedido)),
                                new MoskitCustomField(ToString(customFields["Nota Sankhya"]), ToString(nota)),
                            };

                            moskitDeal.Price = ToLong(StringClear(vlrNota.ToString("c2"), clearOthers: new string[] { ",", ".", "R$" }));

                            providerResult = await moskitProvider.PutAsync(moskitDeal);

                            if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                                throw new GeneralException(providerResult.Message);

                            if (canceled && moskitDealNote != null)
                            {
                                providerResult = await moskitProvider.PostAsync(moskitDealNote);

                                if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                                    throw new GeneralException(providerResult.Message);
                            }
                        }

                        ////
                        //// 
                        ////
                        //if (sankhyaPedido.Status.Equals("1"))
                        //{
                        //    throw new ValidationException($"Aguardando atualização do orçamento no Sankhya");
                        //}

                        if (preOrcamento != 0 && moskitDeal.Status.Equals(MoskitDeal.OPEN))
                            throw new ValidationException($"Aguardando atualização do pedido no Sankhya");

                        // Atualizo o evento
                        @event.Status = Event.Success;
                        @event.StatusReason = "Processado com sucesso";
                        @event.StatusDetail = null;
                    }
                    catch (Exception e)
                    {
                        HandleEventException(e, @event);
                    }

                    ret = await UpdateAsync(@event);

                    if (ret != null)
                        throw new GeneralException(ret);
                }
            }
            catch (Exception e)
            {
                await LogAsync(e);
            }

            //Log("TaskMonitorarOrcamentoSankhya finalizado");

            //Delay(60);
        }
    }
}
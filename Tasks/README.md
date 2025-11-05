## CODIGO ANTIGO ##


                #region CustomFields

                ////
                //// Logica para criacao dos campos personalizados
                //// a partir da automacao, é so um teste para ver se funciona
                ////

                //Dictionary<string, object> customFields = new Dictionary<string, object>();
                //customFields.Add("Tipo de Negociação", new object[] { "DEAL", "SINGLE_OPTION", true });

                //foreach (var customField in customFields)
                //{
                //    MoskitProviderParam moskitProviderParam = new MoskitProviderParam("name", "like", new object[] { customField.Key });

                //    providerResult = moskitProvider.Get<MoskitCustomField>(moskitProviderParam);

                //    if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                //    {
                //        throw new GeneralException(providerResult.Message);
                //    }

                //    MoskitCustomField moskitCustomField = (MoskitCustomField)providerResult.Detail;

                //    if (moskitCustomField == null)
                //    {
                //        moskitCustomField = new MoskitCustomField();
                //        moskitCustomField.Name = customField.Key;
                //        moskitCustomField.Module = ToString(((object[])customField.Value)[0]);
                //        moskitCustomField.Type = ToString(((object[])customField.Value)[1]);
                //        moskitCustomField.Active = ToBool(((object[])customField.Value)[2]);

                //        providerResult = moskitProvider.Post<MoskitCustomField>(moskitCustomField);


                //        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                //        {
                //            throw new GeneralException(providerResult.Message);
                //        }

                //        moskitCustomField = (MoskitCustomField)providerResult.Detail;
                //    }

                //    //    customFields[customField.Key] = moskitCustomField.Id;
                //}

                ////customFields = new Dictionary<string, object>();
                ////customFields.Add("Código Integração Contato", "CF_vG0mRlSkCBjeKqbV");

                #endregion






                    //// fields
                    //string listFields = "";
                    //PropertyInfo propertyInfo = typeof(T).GetProperty("Fields");

                    //if (propertyInfo != null)
                    //{
                    //    listFields = $"{propertyInfo.GetValue(null)}";
                    //}

                    //var parans = ToJson(new
                    //{
                    //    serviceName = serviceName,
                    //    requestBody = new
                    //    {
                    //        dataSet = new
                    //        {
                    //            rootEntity = "Parceiro",
                    //            includePresentationFields = "S",
                    //            offsetPage = page,
                    //            entity = new
                    //            {
                    //                fieldset = new
                    //                {
                    //                    //list = "CODPARC,NOMEPARC,TIPPESSOA,CGC_CPF,CODCID,ATIVO,CLIENTE,FORNECEDOR,CLASSIFICMS"
                    //                    list = listFields
                    //                }
                    //            }
                    //        }
                    //    }
                    //});






            // Webhook
            //string id = "companyId=e12cde5d-9202-43a6-bba1-b01400889c2f&type=1";
            //id = Convert.ToBase64String(Encoding.Unicode.GetBytes(id)); //
            //id = $"https://www.vsisolucoes.com.br/vsintegra6/api/v1/system/events/webhook/{id}";

            // https://www.vsisolucoes.com.br/vsintegra6/api/v1/system/events/webhook/YwBvAG0AcABhAG4AeQBJAGQAPQBlADEAMgBjAGQAZQA1AGQALQA5ADIAMAAyAC0ANAAzAGEANgAtAGIAYgBhADEALQBiADAAMQA0ADAAMAA4ADgAOQBjADIAZgAmAHQAeQBwAGUAPQAwAA==
            // Criacao, edicao empresa

            // https://www.vsisolucoes.com.br/vsintegra6/api/v1/system/events/webhook/YwBvAG0AcABhAG4AeQBJAGQAPQBlADEAMgBjAGQAZQA1AGQALQA5ADIAMAAyAC0ANAAzAGEANgAtAGIAYgBhADEALQBiADAAMQA0ADAAMAA4ADgAOQBjADIAZgAmAHQAeQBwAGUAPQAxAA==
            // Criacao, edicao contato

            if (IsAppRunning())
            {
                Environment.Exit(0);
            }




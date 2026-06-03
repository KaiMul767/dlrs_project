using Dlrs00EntityLib;
using Dlrs02ServiceLib;
using Dlrs02ServiceLib.HandOverClasses;
using Dlrs21WebAPI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Constraints;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Data;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Linq;
using static Dlrs00EntityLib.CustomClasses;


var builder = WebApplication.CreateBuilder(args);
//builder.WebHost.UseUrls("https://localhost:7080");
// Add services to the container.
builder.Services.AddControllers();
builder.Services.Configure<RouteOptions>(options =>
{
    options.ConstraintMap["regex"] = typeof(RegexInlineRouteConstraint);
});
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddRequestTimeouts();
//builder.Services.AddSwaggerGen();
builder.Services.AddScoped<HandoverUserService>();
builder.Services.AddScoped<HandoverJwtTokenService>(sp =>
    new HandoverJwtTokenService(DlrsApiConst.key, DlrsApiConst.Issuer, DlrsApiConst.Audience));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "JwtBearer";
    options.DefaultChallengeScheme = "JwtBearer";
}).AddJwtBearer("JwtBearer", jwtoptions =>
{
    jwtoptions.IncludeErrorDetails = true;
    jwtoptions.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidIssuer = DlrsApiConst.Issuer,
        ValidAudience = DlrsApiConst.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(DlrsApiConst.key)),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        RequireExpirationTime = true,
        ValidateIssuerSigningKey = true
    };
});
builder.Services.AddAuthorization();
var app = builder.Build();

// Configure the HTTP request pipeline.
//Configure start 

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

app.UseRouting();
app.MapControllers();

app.UseAuthentication();
app.UseAuthorization();
app.UseRequestTimeouts();
app.UseHttpsRedirection();
app.UseStaticFiles();
//Configure ends

//apies
//app.MapPost("/api/JwtEasy", (JwtTokenUser model) =>ApiConst.CreateToken(model)).AllowAnonymous(); // 

app.MapPost("/api/DlrsZoneList", async (CustomClasses.ZoneKeyInfo model) =>
{
    return Results.Created("abc", await new DlrsApiConst().GetZoneList(model));

}).AllowAnonymous();


app.MapPost("/api/DlrsJwt", async (CustomClasses.JwtTokenUser model) =>
{
    return Results.Created("abc", await new DlrsApiConst().CreateToken(model));
}).AllowAnonymous();

app.MapPost("/api/DlrsdbRequest", async ([FromBody] Object _Obj1) =>
{
    try
    {
        var base64EncodedBytes = System.Convert.FromBase64String(_Obj1.ToString());
        var utfStr1 = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        var pap1 = JsonConvert.DeserializeObject<CustomClasses.DlrsApiAccParms>(utfStr1.ToString());
        string JsonDs1 = await new DlrsApiConst().GetQueryResults(pap1);  
        return Results.Ok(JsonDs1);
    }
    catch (global::System.Exception ex)
    {
        return Results.NotFound();
    }
}).RequireAuthorization().WithRequestTimeout(TimeSpan.FromMinutes(10));// new TimeSpan(0,10,0)); // .AllowAnonymous();


app.MapPost("/api/IpnConfirmation", async ([FromBody] DlrsApiIpnRepClases.IpnResponseModel ipn) =>
{
    var result = new DlrsApiIpnRepClases.DlrsIpnResponse();

    try
    {

        DataSet ds = DlrsApiConst.CreateIpnDataSet(ipn);
        var pap1 = new CustomClasses.DlrsApiAccParms
        {
            ComCod = "0000",
            ProcID = "KEY_SYS_KHATSELL_IPN01",
            parm01 = ipn.trnx_info.mer_trnx_id,
            parmJson2 = JsonConvert.SerializeObject(ds, Formatting.Indented),
            ds2nam = ds.DataSetName
        };

        string jsonstring = await new DlrsApiConst().GetQueryResults(pap1);
        string decompressedJson = CustomFunctions.StrDecompress(jsonstring);
        var ds1 = JsonConvert.DeserializeObject<DataSet>(decompressedJson);

        if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0)
        {
            var json = JsonConvert.SerializeObject(ds1.Tables[0]);
            var ipntranstatus = JsonConvert.DeserializeObject<List<Dlrs02ServiceLib.DlrsApiIpnRepClases.dbipnres>>(json);

            if (ipntranstatus != null && ipntranstatus.Count > 0 &&
                ipntranstatus[0].trnid == ipn.trnx_info.mer_trnx_id &&
                ipntranstatus[0].trnstat == "IPN_REQUESTED")
            {
                result.ack_code = "ack001";
                result.ack_msg = "Acknowledged Successfully.";
            }
            else
            {
                result.ack_code = "ack003";
                result.ack_msg = "Transaction not valid or already processed.";
            }
        }
        else
        {
            result.ack_code = "ack004";
            result.ack_msg = "No transaction record found.";
        }

        // Step 3: Create confirmation dataset
        DataSet ds2 = DlrsApiConst.CreateConfirmationDataSet(result);
        var pap2 = new CustomClasses.DlrsApiAccParms
        {
            ComCod = "0000",
            ProcID = "KEY_SYS_KHATSELL_CONFIRM01",
            parm01 = ipn.trnx_info.mer_trnx_id,
            parm02 = ipn.msg_code,
            parmJson2 = JsonConvert.SerializeObject(ds2, Formatting.Indented),
            ds2nam = ds2.DataSetName
        };

        string TRstatcpmpress = await new DlrsApiConst().GetQueryResults(pap2);
        string ResTRstatDEcompress = CustomFunctions.StrDecompress(TRstatcpmpress);
        var resObj = JsonConvert.DeserializeObject<TransactionResponse>(ResTRstatDEcompress);

        // Step 4: Optional Challan block (controlled by toggle)
        if ((resObj?.Table != null && resObj.Table.Count > 0))
        {
            string trnid = resObj.Table[0].trnid;
            string trnstat = resObj.Table[0].trnstat;

            if (trnstat == "PAID")
            {
                var pap4 = new CustomClasses.DlrsApiAccParms
                {
                    ComCod = "0000",
                    ProcID = "KEY_SYS_KHATSELL_GENREQUID_CHL02",
                    parm01 = trnid,
                };

                string GenerateidCompress = await new DlrsApiConst().GetQueryResults(pap4);
                string GenerateiddCompress = CustomFunctions.StrDecompress(GenerateidCompress);
                var ds4 = JsonConvert.DeserializeObject<DataSet>(GenerateiddCompress);
                var dr4 = ds4.Tables[0].Rows[0];
                string chlReqId = dr4["chlreqid"]?.ToString()?.Trim() ?? "";

                string baseUrl = "https://ekpay.gov.bd/";
                string token = await DlrsApiCustomFuns.GetTokenAsyncforchallan();
                if (string.IsNullOrEmpty(token))
                    return Results.Json(new { ack_code = "ack006", ack_msg = "Challan token error" });

                string creditAccount = "1-4637-0001-1221";
                var challanPayload = new
                {
                    REQUEST_ID = chlReqId,
                    REF_NO = ipn.trnx_info.mer_trnx_id,
                    TRAN_DATE = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                    APPLICANT_NAME = ipn.cust_info.cust_name ?? "N/A",
                    REFERENCE_NAME = "KHATSALES",
                    MOBILE_NO = ipn.cust_info.cust_mobo_no ?? "N/A",
                    ADDRESS = ipn.cust_info.cust_email ?? "N/A",
                    PURPOSE = "GENERAL",
                    TRANAMOUNT = ipn.trnx_info.trnx_amt,
                    PAY_TRXID = ipn.trnx_info.trnx_id,
                    CREDIT_INFO = new[]
                    {
                        new { SLNO = 1, CREDIT_ACCOUNT = creditAccount, AMOUNT = ipn.trnx_info.trnx_amt }
                    }
                };

                HttpResponseMessage response = await DlrsApiCustomFuns.SendChallanRequestAsync(baseUrl, token, challanPayload);

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    token = await DlrsApiCustomFuns.GetTokenAsyncforchallan();
                    if (string.IsNullOrEmpty(token))
                        return Results.Json(new { ack_code = "ack007", ack_msg = "Challan re-token error" });

                    response = await DlrsApiCustomFuns.SendChallanRequestAsync(baseUrl, token, challanPayload);
                }
                if (!response.IsSuccessStatusCode)
                    return Results.Json(new { ack_code = "ack008", ack_msg = "Challan API failed" });

                string challanResult = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(challanResult))
                    return Results.Json(new { ack_code = "ack009", ack_msg = "Challan empty response" });

                var chalanres = JsonConvert.DeserializeObject<ChallanresPonse01>(challanResult);
                var pap5 = await PaymentProcessor.SaveParamChallanRes01(chalanres, trnid);
                string GeneratechresCompress = await new DlrsApiConst().GetQueryResults(pap5);
                string GeneratecharesdCompress = CustomFunctions.StrDecompress(GeneratechresCompress);
            }
        }

        return Results.Json(result);
    }
    catch (Exception ex)
    {
        return Results.Json(new DlrsApiIpnRepClases.DlrsIpnResponse
        {
            ack_code = "ack500",
            ack_msg = "Internal error: " + ex.Message
        });
    }
}).AllowAnonymous();



app.MapPost("/api/CaseIpnConfirmation", async ([FromBody] DlrsApiIpnRepClases.IpnResponseModel ipn2) =>
{
    var result = new DlrsApiIpnRepClases.DlrsIpnResponse();

    try
    {

        DataSet ds = DlrsApiConst.CreateIpnDataSet(ipn2);
        var pap1 = new CustomClasses.DlrsApiAccParms
        {
            ComCod = "0000",
            ProcID = "KEY_SYS_CASEPAY_IPN",
            parm01 = ipn2.trnx_info.mer_trnx_id,
            parmJson2 = JsonConvert.SerializeObject(ds, Formatting.Indented),
            ds2nam = ds.DataSetName
        };

        string jsonstring = await new DlrsApiConst().GetQueryResults(pap1);
        string decompressedJson = CustomFunctions.StrDecompress(jsonstring);
        var ds1 = JsonConvert.DeserializeObject<DataSet>(decompressedJson);

        if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0)
        {
            var json = JsonConvert.SerializeObject(ds1.Tables[0]);
            var ipntranstatus = JsonConvert.DeserializeObject<List<Dlrs02ServiceLib.DlrsApiIpnRepClases.dbipnres>>(json);

            if (ipntranstatus != null && ipntranstatus.Count > 0 &&
                ipntranstatus[0].trnid == ipn2.trnx_info.mer_trnx_id &&
                ipntranstatus[0].trnstat == "IPN_REQUESTED")
            {
                result.ack_code = "ack001";
                result.ack_msg = "Acknowledged Successfully.";
            }
            else
            {
                result.ack_code = "ack003";
                result.ack_msg = "Transaction not valid or already processed.";
            }
        }
        else
        {
            result.ack_code = "ack004";
            result.ack_msg = "No transaction record found.";
        }

        // Step 3: Create confirmation dataset
        DataSet ds2 = DlrsApiConst.CreateConfirmationDataSet(result);
        var pap2 = new CustomClasses.DlrsApiAccParms
        {
            ComCod = "0000",
            ProcID = "KEY_SYS_CASPAY_CONFIRM",
            parm01 = ipn2.trnx_info.mer_trnx_id,
            parm02 = ipn2.msg_code,
            parmJson2 = JsonConvert.SerializeObject(ds2, Formatting.Indented),
            ds2nam = ds2.DataSetName
        };

        string TRstatcpmpress = await new DlrsApiConst().GetQueryResults(pap2);
        string ResTRstatDEcompress = CustomFunctions.StrDecompress(TRstatcpmpress);
        var resObj = JsonConvert.DeserializeObject<TransactionResponse>(ResTRstatDEcompress);

        //// Step 4: Optional Challan block (controlled by toggle)
        //if ((resObj?.Table != null && resObj.Table.Count > 0))
        //{
        //    string trnid = resObj.Table[0].trnid;
        //    string trnstat = resObj.Table[0].trnstat;

        //    if (trnstat == "PAID")
        //    {
        //        var pap4 = new CustomClasses.DlrsApiAccParms
        //        {
        //            ComCod = "0000",
        //            ProcID = "KEY_SYS_KHATSELL_GENREQUID_CHL02",
        //            parm01 = trnid,
        //        };

        //        string GenerateidCompress = await new DlrsApiConst().GetQueryResults(pap4);
        //        string GenerateiddCompress = CustomFunctions.StrDecompress(GenerateidCompress);
        //        var ds4 = JsonConvert.DeserializeObject<DataSet>(GenerateiddCompress);
        //        var dr4 = ds4.Tables[0].Rows[0];
        //        string chlReqId = dr4["chlreqid"]?.ToString()?.Trim() ?? "";

        //        string baseUrl = "https://ekpay.gov.bd/";
        //        string token = await DlrsApiCustomFuns.GetTokenAsyncforchallan();
        //        if (string.IsNullOrEmpty(token))
        //            return Results.Json(new { ack_code = "ack006", ack_msg = "Challan token error" });

        //        string creditAccount = "1-4637-0001-1221";
        //        var challanPayload = new
        //        {
        //            REQUEST_ID = chlReqId,
        //            REF_NO = ipn2.trnx_info.mer_trnx_id,
        //            TRAN_DATE = DateTime.UtcNow.ToString("yyyy-MM-dd"),
        //            APPLICANT_NAME = ipn2.cust_info.cust_name ?? "N/A",
        //            REFERENCE_NAME = "KHATSALES",
        //            MOBILE_NO = ipn2.cust_info.cust_mobo_no ?? "N/A",
        //            ADDRESS = ipn2.cust_info.cust_email ?? "N/A",
        //            PURPOSE = "GENERAL",
        //            TRANAMOUNT = ipn2.trnx_info.trnx_amt,
        //            PAY_TRXID = ipn2.trnx_info.trnx_id,
        //            CREDIT_INFO = new[]
        //            {
        //                new { SLNO = 1, CREDIT_ACCOUNT = creditAccount, AMOUNT = ipn2.trnx_info.trnx_amt }
        //            }
        //        };

        //        HttpResponseMessage response = await DlrsApiCustomFuns.SendChallanRequestAsync(baseUrl, token, challanPayload);

        //        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        //        {
        //            token = await DlrsApiCustomFuns.GetTokenAsyncforchallan();
        //            if (string.IsNullOrEmpty(token))
        //                return Results.Json(new { ack_code = "ack007", ack_msg = "Challan re-token error" });

        //            response = await DlrsApiCustomFuns.SendChallanRequestAsync(baseUrl, token, challanPayload);
        //        }
        //        if (!response.IsSuccessStatusCode)
        //            return Results.Json(new { ack_code = "ack008", ack_msg = "Challan API failed" });

        //        string challanResult = await response.Content.ReadAsStringAsync();
        //        if (string.IsNullOrWhiteSpace(challanResult))
        //            return Results.Json(new { ack_code = "ack009", ack_msg = "Challan empty response" });

        //        var chalanres = JsonConvert.DeserializeObject<ChallanresPonse01>(challanResult);
        //        var pap5 = await PaymentProcessor.SaveParamChallanRes01(chalanres, trnid);
        //        string GeneratechresCompress = await new DlrsApiConst().GetQueryResults(pap5);
        //        string GeneratecharesdCompress = CustomFunctions.StrDecompress(GeneratechresCompress);
        //    }
        //}

        return Results.Json(result);
    }
    catch (Exception ex)
    {
        return Results.Json(new DlrsApiIpnRepClases.DlrsIpnResponse
        {
            ack_code = "ack500",
            ack_msg = "Internal error: " + ex.Message
        });
    }
}).AllowAnonymous();




app.MapPost("/api/CheckTransactionStatus", async ([FromBody] DlrsApiIpnRepClases.SearchTransactionRequest request) =>
{
    if (request == null || string.IsNullOrEmpty(request.tranid) || string.IsNullOrEmpty(request.transDate))
    {
        return Results.BadRequest(new { Status = "Failed", Message = "Invalid request" });
    }

    try
    {
        var client = new HttpClient
        {
            BaseAddress = new Uri("https://pg.ekpay.gov.bd/"),
            Timeout = TimeSpan.FromSeconds(30)
        };

        var searchPayload = new
        {
            username = "dlrs_gov_bd", // your merchant ID
            trnx_id = request.tranid,
            trans_date = request.transDate
        };

        var jsonContent = JsonConvert.SerializeObject(searchPayload);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("ekpaypg/v1/search-transaction", content);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            return Results.Json(new { Status = "Failed", Message = "Invalid data" }, statusCode: 400);
        }

        var searchResponse = JsonConvert.DeserializeObject<DlrsApiIpnRepClases.IpnResponseModel>(responseContent);

        if (searchResponse == null)
        {
            return Results.Ok(new { Status = "Failed", Message = "Invalid response from EkPay" });
        }

        if (searchResponse.msg_code == "1020")
        {
            return Results.Ok(new
            {
                Status = "Success",
                Message = "Transaction completed successfully",
                TransactionId = searchResponse.trnx_info?.trnx_id,
                Amount = searchResponse.trnx_info?.trnx_amt,
                PaymentInstrument = searchResponse.pi_det_info?.pi_name
            });
        }
        else
        {
            return Results.Ok(new
            {
                Status = "Pending",
                Message = $"Transaction status: {searchResponse.msg_det} (Code: {searchResponse.msg_code})"
            });
        }
    }
    catch (Exception ex)
    {
        return Results.Problem($"Server error: {ex.Message}");
    }
}).AllowAnonymous();


app.MapPost("/api/HandOverlogin", async ([FromBody] Dlrs02ServiceLib.HandOverClasses.HandOverVerifyKhatianVM.UserLoginModel loginModel, Dlrs02ServiceLib.HandOverClasses.HandoverUserService userService, Dlrs02ServiceLib.HandOverClasses.HandoverJwtTokenService tokenService) =>
{
    var validationResult = userService.IsValidUser(loginModel);

    if (validationResult.IsValid)
    {
        var token = tokenService.GenerateToken(loginModel.Username);
        return Results.Ok(new { Token = token });
    }
    return Results.Json(new { Message = validationResult.ErrorMessage }, statusCode: 401);
}).AllowAnonymous();


app.MapPost("/api/khatian/SubmitHanoverKhatInfo", async ([FromBody] JsonElement jsonElement) =>
{

    if (jsonElement.ValueKind != JsonValueKind.Object)
    {
        return Results.BadRequest("Invalid data format.");
    }

    if (!jsonElement.TryGetProperty("compressedData", out JsonElement compressedDataElement))
    {
        return Results.BadRequest("Missing 'compressedData' property.");
    }

    string compressedData = compressedDataElement.GetString();
    if (string.IsNullOrEmpty(compressedData))
    {
        return Results.BadRequest("Compressed data is empty.");
    }

    try
    {
        string jsonString = CustomFunctions.StrDecompress(compressedData);
        using (JsonDocument doc = JsonDocument.Parse(jsonString))
        {
            if (doc.RootElement.TryGetProperty("data", out JsonElement dataElement))
            {
                jsonString = dataElement.GetRawText();
            }
        }

        string apiUrl = "https://lsg-micro-api.land.gov.bd/dlrms/api/public/preethi-khatians";
        HttpContent content = new StringContent(jsonString, Encoding.UTF8, "application/json");

        using (HttpClient client = new HttpClient())
        {
            string token = await new Dlrs02ServiceLib.HandOverClasses.HandOverProcessClass().GetAuthorizationTokenAsync();
            if (string.IsNullOrEmpty(token))
            {
                return Results.Problem("Failed to retrieve authorization token.", statusCode: 401);
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            HttpResponseMessage response = await client.PostAsync(apiUrl, content);
            string responseContent = await response.Content.ReadAsStringAsync();
            return Results.Content(responseContent, "application/json");
        }

    }
    catch (Exception ex)
    {

        Console.WriteLine($"Exception occurred: {ex.Message}");
        return Results.Problem($"Exception: {ex.Message}", statusCode: 500);
    }
}).AllowAnonymous();

app.Run();

//[JsonSerializable(typeof(Todo[]))]
[JsonSerializable(typeof(CustomClasses.JwtTokenUser))]
[JsonSerializable(typeof(CustomClasses.JwtTokenInfo))]

internal partial class AppJsonSerializerContext : JsonSerializerContext
{

}

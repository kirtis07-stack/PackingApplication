using Newtonsoft.Json;
using PackingApplication.Helper;
using PackingApplication.Models.RequestEntities;
using PackingApplication.Models.ResponseEntities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlTypes;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PackingApplication.Services
{
    public class PackingService
    {
        HTTPMethod method = new HTTPMethod();
        string packingURL = ConfigurationManager.AppSettings["packingURL"];
        private static Logger Log = Logger.GetLogger();
        public async Task<List<ProductionResponse>> getAllPackingListByPackingType(string packingType)
        {
            var getPackingResponse = await method.GetCallApi(packingURL + "Production/GetAllProductionByPackingType?packingType=" + packingType);
            if (string.IsNullOrWhiteSpace(getPackingResponse))
                return new List<ProductionResponse>();
            var getPacking = JsonConvert.DeserializeObject<List<ProductionResponse>>(getPackingResponse) 
                ?? new List<ProductionResponse>();
            return getPacking;
        }

        public async Task<ProductionResponse> getLastBoxDetails(string packingType, long productionId)
        {
            var getPackingResponse = await method.GetCallApi(packingURL + "Production/GetLastBoxDetails?packingType=" + packingType + "&productionId=" + productionId);
            if (string.IsNullOrWhiteSpace(getPackingResponse))
                return new ProductionResponse();
            var getPacking = JsonConvert.DeserializeObject<ProductionResponse>(getPackingResponse)
                ?? new ProductionResponse();
            return getPacking;
        }

        public ProductionResponse AddUpdatePOYPacking(long packingId, ProductionRequest productionRequest)
        {
            Log.writeMessage("API call AddUpdatePOYPacking - Start : " + DateTime.Now);
            string jsonRequest = JsonConvert.SerializeObject(productionRequest, Formatting.Indented);
            Log.writeMessage("AddUpdatePOYPacking : Production/Add" + jsonRequest);
            if (packingId == 0)
            {
                var getPackingResponse = method.PostCallApi(packingURL + "Production/Add", productionRequest).Result;
                if (getPackingResponse.StatusCode != 200)
                {
                    var error = JsonConvert.DeserializeObject<ApiErrorResponse>(getPackingResponse.ResponseBody);
                    MessageBox.Show(error?.Message ?? "Something went wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
                Log.writeMessage("AddResponse : " + getPackingResponse);
                return JsonConvert.DeserializeObject<ProductionResponse>(getPackingResponse.ResponseBody);
            }
            else
            {
                var getPackingResponse = method.PutCallApi(packingURL + "Production/Update?productionId=" + packingId, productionRequest).Result;
                if (getPackingResponse.StatusCode != 200)
                {
                    var error = JsonConvert.DeserializeObject<ApiErrorResponse>(getPackingResponse.ResponseBody);
                    MessageBox.Show(error?.Message ?? "Something went wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
                Log.writeMessage("UpdateResponse : " + getPackingResponse);
                return JsonConvert.DeserializeObject<ProductionResponse>(getPackingResponse.ResponseBody);
            }
        }

        public async Task<ProductionResponse> getProductionById(long productionId)
        {
            var getPackingResponse = await method.GetCallApi(packingURL + "Production/GetById?PackingId=" + productionId);
            if (string.IsNullOrWhiteSpace(getPackingResponse))
                return new ProductionResponse();
            var getPacking = JsonConvert.DeserializeObject<ProductionResponse>(getPackingResponse) 
                ?? new ProductionResponse();
            return getPacking;
        }

        public async Task<List<ProductionResponse>> getAllProductionByQualityandSaleOrder(int qualityId, int saleOrderId)
        {
            var getPackingResponse = await method.GetCallApi(packingURL + "Production/GetAllProductionByQualityandSaleOrder?qualityId=" + qualityId + "&saleOrderId=" + saleOrderId);
            if (string.IsNullOrWhiteSpace(getPackingResponse))
                return new List<ProductionResponse>();
            var getPacking = JsonConvert.DeserializeObject<List<ProductionResponse>>(getPackingResponse) 
                ?? new List<ProductionResponse>();
            return getPacking;
        }

        public async Task<List<ProductionResponse>> getAllProductionByWindingTypeandSaleOrder(int windingTypeId, int saleOrderId)
        {
            var getPackingResponse = await method.GetCallApi(packingURL + "Production/GetAllProductionByWindingTypeandSaleOrder?windingTypeId=" + windingTypeId + "&saleOrderId=" + saleOrderId);
            if (string.IsNullOrWhiteSpace(getPackingResponse))
                return new List<ProductionResponse>();
            var getPacking = JsonConvert.DeserializeObject<List<ProductionResponse>>(getPackingResponse)
                ?? new List<ProductionResponse>();
            return getPacking;
        }

        public async Task<List<QualityGridResponse>> getAllByLotIdandSaleOrderItemIdandPackingType(int lotId, long saleOrderItemId)
        {
            var getPackingResponse = await method.GetCallApi(packingURL + "Production/GetAllByLotIdandSaleOrderItemId?lotId=" + lotId + "&saleOrderItemId=" + saleOrderItemId);
            if (string.IsNullOrWhiteSpace(getPackingResponse))
                return new List<QualityGridResponse>();              // handle empty response
            var getPacking = JsonConvert.DeserializeObject<List<QualityGridResponse>>(getPackingResponse)
                     ?? new List<QualityGridResponse>();             // handle null JSON
            return getPacking;
        }

        public async Task<List<ProductionResponse>> getAllBoxNoByPackingType(GetProductionList productionRequest)
        {
            var getPackingResponse = method.PostCallApi(packingURL + "Production/GetAllBoxNoByPackingType", productionRequest).Result;
            if (getPackingResponse.StatusCode != 200)
            {
                var error = JsonConvert.DeserializeObject<ApiErrorResponse>(getPackingResponse.ResponseBody);
                MessageBox.Show(error?.Message ?? "Something went wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            Log.writeMessage("getAllBoxNoByPackingType : " + getPackingResponse);
            return JsonConvert.DeserializeObject<List<ProductionResponse>>(getPackingResponse.ResponseBody);
        }

        public async Task<List<ProductionResponse>> getProductionDetailsBySelectedParameter(GetProductionList productionRequest)
        {
            //string ProductionDate = null;
            //if (!string.IsNullOrEmpty(productionRequest.ProductionDate))
            //{
            //    if (DateTime.TryParseExact(productionRequest.ProductionDate, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
            //    {
            //        ProductionDate = parsedDate.ToString("yyyy-MM-dd");
            //    }
            //}
            var getPackingResponse = method.PostCallApi(packingURL + "Production/GetProductionDetailsBySelectedParameter", productionRequest).Result;
            if (getPackingResponse.StatusCode != 200)
            {
                var error = JsonConvert.DeserializeObject<ApiErrorResponse>(getPackingResponse.ResponseBody);
                MessageBox.Show(error?.Message ?? "Something went wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            Log.writeMessage("getProductionDetailsBySelectedParameter : " + getPackingResponse);
            return JsonConvert.DeserializeObject<List<ProductionResponse>>(getPackingResponse.ResponseBody);
        }

        public int AddPrintSlip(ProductionPrintSlipRequest slipRequest)
        {
            Log.writeMessage("API call AddPrintSlip - Start : " + DateTime.Now);
            string jsonRequest = JsonConvert.SerializeObject(slipRequest, Formatting.Indented);
            Log.writeMessage("AddPrintSlip : ProductionPrintSlip/Add" + jsonRequest);

            var getSlipResponse = method.PostCallApi(packingURL + "ProductionPrintSlip/Add", slipRequest).Result;
            if (getSlipResponse.StatusCode != 200)
            {
                var error = JsonConvert.DeserializeObject<ApiErrorResponse>(getSlipResponse.ResponseBody);
                MessageBox.Show(error?.Message ?? "Something went wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
            Log.writeMessage("AddPrintSlipResponse : " + getSlipResponse);
            return JsonConvert.DeserializeObject<int>(getSlipResponse.ResponseBody);
        }

        public async Task<List<WindingTypeGridResponse>> getAllByWindingTypeandLotId(int windingTypeId, long lotId)
        {
            var getPackingResponse = await method.GetCallApi(packingURL + "Production/GetAllByWindingTypeandLotId?windingTypeId=" + windingTypeId + "&lotId=" + lotId);
            if (string.IsNullOrWhiteSpace(getPackingResponse))
                return new List<WindingTypeGridResponse>();              // handle empty response
            var getPacking = JsonConvert.DeserializeObject<List<WindingTypeGridResponse>>(getPackingResponse)
                     ?? new List<WindingTypeGridResponse>();             // handle null JSON
            return getPacking;
        }

        public async Task<List<ProductionResponse>> getAllBoxesForPrint(GetProductionListForPrint productionRequest)
        {
            var getPackingResponse = method.PostCallApi(packingURL + "Production/GetAllBoxesForPrint", productionRequest).Result;
            if (getPackingResponse.StatusCode != 200)
            {
                var error = JsonConvert.DeserializeObject<ApiErrorResponse>(getPackingResponse.ResponseBody);
                MessageBox.Show(error?.Message ?? "Something went wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            Log.writeMessage("getProductionDetailsBySelectedParameter : " + getPackingResponse);
            return JsonConvert.DeserializeObject<List<ProductionResponse>>(getPackingResponse.ResponseBody);
        }

        public int UpdatePrintingOptions(UpdatePrintingOptionsRequest productionRequest)
        {
            Log.writeMessage("API call UpdatePrintingOptions - Start : " + DateTime.Now);
            string jsonRequest = JsonConvert.SerializeObject(productionRequest, Formatting.Indented);
            Log.writeMessage("UpdatePrintingOptions : Production/UpdatePrintingOptions" + jsonRequest);

            var getProdResponse = method.PostCallApi(packingURL + "Production/UpdatePrintingOptions", productionRequest).Result;
            if (getProdResponse.StatusCode != 200)
            {
                var error = JsonConvert.DeserializeObject<ApiErrorResponse>(getProdResponse.ResponseBody);
                MessageBox.Show(error?.Message ?? "Something went wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
            Log.writeMessage("UpdatePrintingOptions : " + getProdResponse);
            return JsonConvert.DeserializeObject<int>(getProdResponse.ResponseBody);
        }

        public async Task<decimal> GetProducedQtyByLotIdandSaleOrderItemId(int lotId, long saleOrderItemId)
        {
            var getPackingResponse = await method.GetCallApi(packingURL + "Production/GetProducedQtyByLotIdandSaleOrderItemId?lotId=" + lotId + "&saleOrderItemId=" + saleOrderItemId);
            if (string.IsNullOrWhiteSpace(getPackingResponse))
                return 0;              // handle empty response
            var getPacking = JsonConvert.DeserializeObject<decimal>(getPackingResponse);             // handle null JSON
            return getPacking;
        }
    }
}

using DataRepository;
using IBusinessLogic;
using IDataRepository;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class BL_Shuffling : IShuffling
    {
        IShufflingRepo _IShufflingRepo;

        public BL_Shuffling()
        {
            _IShufflingRepo = new ShufflingRepo();
        }
      
        public async Task<List<CourierModel>> GetCouriers(int cityId)
        {
            try
            {
                return await _IShufflingRepo.GetCouriers(cityId);



            }
            catch(Exception ex)
            {
                return null;
            }


        }

        public async Task<List<PickupListModel>> GetCallPickupData(int cityId, string fromDate, string toDate ,  string statusID, string LocationID, int pTypeID)
        {
            try
            {
                if (string.IsNullOrEmpty(fromDate))
                {
                    fromDate = DateTime.Now.ToString("dd/MM/yyyy");
                    toDate = DateTime.Now.ToString("dd/MM/yyyy");
                }
                List<PickupListModel> objPT = await _IShufflingRepo.GetCallPickupData(cityId, fromDate, toDate ,  statusID,  LocationID,  pTypeID);
                return objPT;


            }
            catch (Exception ex)
            {
                string aa = ex.Message;
                return null;
            }


        }
        public async Task<List<PickupSummaryModel>> GetCallPickupSummary(int cityId, string fromDate, string toDate, string LocationID, int pTypeID)
        {
            try
            {
                if (string.IsNullOrEmpty(fromDate))
                {
                    fromDate = DateTime.Now.ToString("dd/MM/yyyy");
                    toDate = DateTime.Now.ToString("dd/MM/yyyy");
                }
                List<PickupSummaryModel> objPT = await _IShufflingRepo.GetCallPickupSummary(cityId, fromDate, toDate,  LocationID,  pTypeID);
                return objPT;


            }
            catch
            {
                return null;
            }


        }

        public async Task<string> ShuffleCourier(CallPickupModel model)
        {
            string message = string.Empty;
            try
            {
                message = await _IShufflingRepo.ShuffleCourier(model);

            }
            catch (Exception ex)
            {

                message = ex.Message;
            }

            return message;
        }
        public async Task<string> ShuffleStatus(CallPickupModel model)
        {
            string message = string.Empty;
            try
            {
                message = await _IShufflingRepo.ShuffleStatus(model);

            }
            catch (Exception ex)
            {

                message = ex.Message;
            }

            return message;
        }
        
        public async Task<FcmTokenModel> GetFcmToken(string courierId, int cityID)
        {
            try
            {

                FcmTokenModel obFcm = await _IShufflingRepo.GetFcmToken(courierId, cityID);
                return obFcm;


            }
            catch
            {
                return null;
            }


        }

        public async Task<List<PickupListModel>> GetCallPickupLogData(int ticketID)
        {
            try
            {
                
                List<PickupListModel> objPT = await _IShufflingRepo.GetCallPickupLogData(ticketID);
                return objPT;


            }
            catch (Exception ex)
            {
                string aa = ex.Message;
                return null;
            }


        }
    }
}

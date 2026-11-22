using ServiceContracts.DTOs.CouponDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface ICouponService
    {
        Task<CouponResponse> AddCoupon(string userID, CouponAddRequest request);
        Task<CouponResponse?> GetCouponByID(Guid couponID);
        Task<bool> DeleteCoupon(string userID, Guid couponID);
        Task<CouponResponse> RestoreCoupon(string userID, Guid couponID);
        Task<CouponResponse> DeactivateCoupon(string userID, Guid couponID);
        Task<CouponResponse> ReactivateCoupon(string userID, Guid couponID);
        Task<CouponResponse> UpdateCoupon(string userID, Guid couponID, CouponUpdateRequest request);
        Task<List<CouponResponse>> GetCoupons(int page);
        Task<List<CouponResponse>> GetDeletedCoupons(int page);
        Task<List<CouponResponse>> SearchCoupon(CouponSearchRequest request,int page); //not implemented yet
        Task<decimal> ValidateCoupon(string? code, decimal? subTotal);
        
    }
}

using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTOs.CouponDTO;
using ServiceContracts.Helper;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using ServiceContracts.Enums;
namespace Services
{
    public class CouponService: ICouponService
    {
        private readonly ApplicationDbContext _dbContext;
        public CouponService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<CouponResponse> AddCoupon(string userID, CouponAddRequest request)
        {
            bool isValid = InputValidator.validateInput(request);
            if (!isValid)
            {
                throw new ArgumentException("Error! Please fill all required fields correctly");
            }
            if (request.discountType == DiscountType.Percentage && request.discountValue >= 30)
            {
                throw new ArgumentException("Error! Discount Amount Cannot be More than 100%");
            }
            if(request.MinOrderAmount > 0 && request.maxDiscountAmount > request.MinOrderAmount)
            {
                throw new ArgumentException("Maximum discount cannot exceed minimum order amount");
            }
            if(request.expiry <= DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException("Error! Expiry Date of a coupon must be in the future");
            }
            string code = GenerateCouponCode();
            bool duplicate = await _dbContext.Coupon.AsNoTracking().AnyAsync(temp => temp.code  == code && !temp.isDeleted);
            if (duplicate)
            {
                throw new InvalidOperationException("Error! Duplicate Coupon Code Detected");
            }
            Coupon coupon = request.ConvertToCoupon();
            coupon.code = code;
            coupon.createdAt = DateTime.UtcNow;
            coupon.createdBy = Guid.Parse(userID);

            await _dbContext.AddAsync(coupon);
            await _dbContext.SaveChangesAsync();

            return coupon.ConvertToCouponResponse();
        }
        public async Task<CouponResponse?> GetCouponByID(Guid couponID)
        {
            Coupon? coupon = await _dbContext.Coupon.AsNoTracking().FirstOrDefaultAsync(temp => temp.id == couponID && !temp.isDeleted);
            if(coupon == null)
            {
                return null;
            }
            return coupon.ConvertToCouponResponse();
        }
        public async Task<bool> DeleteCoupon(string userID, Guid couponID)
        {
            Coupon? coupon = await _dbContext.Coupon.FirstOrDefaultAsync(temp => temp.id == couponID && !temp.isDeleted);
            if (coupon == null)
            {
                throw new InvalidOperationException("Error! Coupon Could not be Found");
            }
            coupon.isDeleted = true;
            coupon.deletedAt = DateTime.UtcNow;
            coupon.deletedBy = Guid.Parse(userID);
            coupon.isActive = false;

            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<CouponResponse> RestoreCoupon(string userID, Guid couponID)
        {
            Coupon? coupon = await _dbContext.Coupon.FirstOrDefaultAsync(temp => temp.id == couponID && temp.isDeleted);
            if (coupon == null)
            {
                throw new InvalidOperationException("Error! Deleted Coupon Could not be Found");
            }
            coupon.isDeleted = false;
            coupon.deletedAt = null;
            coupon.deletedBy = null;

            coupon.updatedAt = DateTime.UtcNow;
            coupon.updatedBy = Guid.Parse(userID);

            if(coupon.expiry >= DateOnly.FromDateTime(DateTime.UtcNow))
            {
                coupon.isActive = true;
            }

            await _dbContext.SaveChangesAsync();
            return coupon.ConvertToCouponResponse();
        }
        public async Task<CouponResponse> DeactivateCoupon(string userID, Guid couponID)
        {
            Coupon? coupon = await _dbContext.Coupon.FirstOrDefaultAsync(temp => temp.id == couponID && !temp.isDeleted);
            if (coupon == null)
            {
                throw new InvalidOperationException("Error! Coupon Could not be Found");
            }
            if (!coupon.isActive)
            {
                throw new InvalidOperationException("Error! Coupon is Already Deactivated");
            }

            coupon.isActive = false;
            coupon.updatedAt = DateTime.UtcNow;
            coupon.updatedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return coupon.ConvertToCouponResponse();
        }
        public async Task<CouponResponse> ReactivateCoupon(string userID, Guid couponID)
        {
            Coupon? coupon = await _dbContext.Coupon.FirstOrDefaultAsync(temp => temp.id == couponID && !temp.isDeleted);
            if (coupon == null)
            {
                throw new InvalidOperationException("Error! Coupon Could not be Found");
            }
            if (coupon.isActive)
            {
                throw new InvalidOperationException("Error! Coupon is Already Active");
            }
            if(coupon.expiry < DateOnly.FromDateTime(DateTime.Today))
            {
                throw new InvalidOperationException("Error! Cannot Re-Activate an Expired Coupon");
            }
            coupon.isActive = true;
            coupon.updatedAt = DateTime.UtcNow;
            coupon.updatedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return coupon.ConvertToCouponResponse();
        }
        public async Task<CouponResponse> UpdateCoupon(string userID, Guid couponID, CouponUpdateRequest request)
        {
            if(request.discountType == null && request.discountValue == null && request.expiry == null &&
                request.MinOrderAmount == null && request.maxDiscountAmount == null)
            {
                throw new ArgumentException("Error! Please fill at least 1 field");
            }
            Coupon? coupon = await _dbContext.Coupon.FirstOrDefaultAsync(temp => temp.id == couponID && !temp.isDeleted);
            if (coupon == null)
            {
                throw new InvalidOperationException("Error! Coupon Could not be Found");
            }
            if(request.expiry != null)
            {
                if(request.expiry < DateOnly.FromDateTime(DateTime.Today))
                {
                    coupon.isActive = false;
                }
                else
                {
                    coupon.isActive = true;
                }
                coupon.expiry = request.expiry.Value;
            }
            string type = request.discountType ?? coupon.discountType;
            decimal value = request.discountValue ?? coupon.discountValue;
            decimal min = request.MinOrderAmount ?? coupon.MinOrderAmount;
            decimal max = request.maxDiscountAmount ?? coupon.maxDiscountAmount;

            if (type == DiscountType.Percentage.ToString() && value >= 100)
                throw new ArgumentException("Error! Discount Amount Cannot be 100% or more");
            if (min > 0 && max > min)
                throw new ArgumentException("Error! Maximum discount cannot exceed minimum order amount");

            coupon.discountType = type;
            coupon.discountValue = value;
            coupon.MinOrderAmount = min;
            coupon.maxDiscountAmount = max;
            coupon.updatedAt = DateTime.UtcNow;
            coupon.updatedBy = Guid.Parse(userID);

            //if (request.discountType == DiscountType.Percentage.ToString() && request.discountValue < 100)
            //{
            //    coupon.discountType = DiscountType.Percentage.ToString();
            //    coupon.discountValue = request.discountValue.Value;

            //}
            //if(request.discountType == DiscountType.Fixed.ToString() && request.discountValue < request.maxDiscountAmount)
            //{
            //    coupon.discountType = DiscountType.Fixed.ToString();
            //    coupon.discountValue = request.discountValue.Value;
            //}
            //if(request.maxDiscountAmount != null && request.MinOrderAmount > 0)
            //{
            //    coupon.maxDiscountAmount = request.maxDiscountAmount.Value;
            //}
            //if(request.MinOrderAmount != null && request.MinOrderAmount > 0)
            //{
            //    coupon.MinOrderAmount = request.MinOrderAmount.Value;
            //}

            //coupon.updatedAt = DateTime.UtcNow;
            //coupon.updatedBy = Guid.Parse(userID);


            await _dbContext.SaveChangesAsync();
            return coupon.ConvertToCouponResponse();
        }
        public async Task<List<CouponResponse>> GetCoupons(int page)
        {
            page = Math.Max(1, page);
            int pageSize = 10;
            return await _dbContext.Coupon.AsNoTracking().
                Where(temp => !temp.isDeleted).OrderByDescending(temp => temp.createdAt).ThenBy(temp => temp.id).Skip((page  - 1) * pageSize).
                Take(pageSize).Select(temp => temp.ConvertToCouponResponse()).ToListAsync();
        }
        public async Task<List<CouponResponse>> GetDeletedCoupons(int page)
        {
            page = Math.Max(1, page);
            int pageSize = 10;
            return await _dbContext.Coupon.AsNoTracking().
                Where(temp => temp.isDeleted).OrderByDescending(temp => temp.deletedAt).ThenBy(temp => temp.id).Skip((page - 1) * pageSize).
                Take(pageSize).Select(temp => temp.ConvertToCouponResponse()).ToListAsync();
        }
        public async Task<List<CouponResponse>> SearchCoupon(CouponSearchRequest request, int page)
        {
            page = Math.Max(1, page);
            int pageSize = 5;

            IQueryable<Coupon> query = _dbContext.Coupon.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(request.search))
            {
                query = query.Where(temp => temp.code.Contains(request.search));
            }
            query = query.Where(temp => temp.isActive == request.isExpired);
            return await query.OrderBy(temp => temp.code).ThenBy(temp => temp.id).Skip((page - 1) * pageSize).Take(pageSize)
                .Select(temp => temp.ConvertToCouponResponse()).ToListAsync();
        }
        public string GenerateCouponCode()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Range(0, 10)
                .Select(x => chars[RandomNumberGenerator.GetInt32(chars.Length)])
                .ToArray());
        }
        public async Task<decimal> ValidateCoupon(string? code, decimal? subTotal)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return 0;
            }
            if( subTotal == null || subTotal <= 0)
            {
                return 0;
            }
            code = code.Trim().ToUpper();
            Coupon? coupon = await _dbContext.Coupon.FirstOrDefaultAsync(temp => temp.code == code && !temp.isDeleted && temp.isActive);
            if(coupon == null)
            {
                throw new InvalidOperationException("Error! This coupon is invalid or has expired");
            }
            if(coupon.expiry < DateOnly.FromDateTime(DateTime.UtcNow))
            {
                throw new InvalidOperationException("Error! This coupon is invalid or has expired");
            }
            if(subTotal < coupon.MinOrderAmount)
            {
                throw new InvalidOperationException($"Add items worth {coupon.MinOrderAmount:0.##} or more to use this coupon");
            }   
            if(coupon.discountType == DiscountType.Fixed.ToString())
            {
                return Math.Min(coupon.discountValue, subTotal.Value * 0.3m);
            }
            decimal actualDiscount = 0;
            if(coupon.discountType == DiscountType.Percentage.ToString())
            {
                actualDiscount = coupon.discountValue * subTotal.Value / 100;
            }
            if(coupon.maxDiscountAmount > 0 && actualDiscount > coupon.maxDiscountAmount)
            {
                return coupon.maxDiscountAmount;
            }
            return actualDiscount;
        }
    }
}

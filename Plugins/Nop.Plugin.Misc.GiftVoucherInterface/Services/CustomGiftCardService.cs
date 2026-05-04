using System;
using System.Collections.Generic;
using System.Linq;
using Nop.Core.Data;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Events;
using Nop.Plugin.Misc.CorpQueryPlugin.Models;
using Nop.Plugin.Misc.CorpQueryPlugin.Services;
using Nop.Services.Events;
using Nop.Services.Logging;
using Nop.Services.Orders;

namespace Nop.Plugin.Misc.GiftVoucherInterface.Services
{
	public class CustomGiftCardService : GiftCardService, IConsumer<EntityUpdated<GiftCard>>
    {
        readonly ILogger logger;
        readonly CorpQueryService corpQueryService;
        readonly GiftVoucherInterfaceSettings settings;

        public CustomGiftCardService(
			ILogger logger,
			CorpQueryService corpQueryService,
			GiftVoucherInterfaceSettings settings,
			IRepository<GiftCard> giftCardRepository,
			IEventPublisher eventPublisher)
            : base(giftCardRepository, eventPublisher)
        {
            this.logger = logger;
            this.corpQueryService = corpQueryService;
            this.settings = settings;
        }

        public void ExecuteBackgroundTask()
        {
			//find all ACTIVE gift cards created more than X mins ago and deactivate them

			//logger.Information("GiftVoucherInterface: Running background task");	//WDV045
			var giftCards = base.GetAllGiftCards(null, null, DateTime.UtcNow.AddMinutes(-settings.ResultValidFor), true);
            foreach (var giftCard in giftCards)
            {
                logger.Information(String.Format("GiftVoucherInterface: Gift card {0} not used after {1} mins, deactivating", giftCard.GiftCardCouponCode, settings.ResultValidFor));

                giftCard.IsGiftCardActivated = false;
                base.UpdateGiftCard(giftCard);
            }

            //find all really old inactive gift cards which have never been used and delete 
            giftCards = base.GetAllGiftCards(null, null, DateTime.UtcNow.AddDays(-30), true);
            foreach (var giftCard in giftCards)
            {
                logger.Information(String.Format("GiftVoucherInterface: Gift card {0} not used after 30 days, deleting", giftCard.GiftCardCouponCode, settings.ResultValidFor));
                base.DeleteGiftCard(giftCard);
            }
        }

        public void HandleEvent(EntityUpdated<GiftCard> eventMessage)
        {
            //the moment a gift card has been used we want to deactivate it
            var giftCard = eventMessage.Entity;

            if (giftCard.IsGiftCardActivated && giftCard.GiftCardUsageHistory.Any())
            {
                logger.Information(String.Format("GiftVoucherInterface: Gift card {0} was used, deactivating", giftCard.GiftCardCouponCode));

                giftCard.IsGiftCardActivated = false;
                base.UpdateGiftCard(giftCard);
            }
        }

		//when a gift card is initially applied to an order, the ShoppingCartController requests the gift card like so
		//
		//    var giftCard = _giftCardService.GetAllGiftCards(null, null, null, null, giftcardcouponcode).FirstOrDefault();
		//
		//in my opinion, this is wrong. it SHOULD be specifying isGiftCardActivated = true
		//because you may have 10 gift cards in the system, all with the same coupon code, but with only one of those cards being active
		//
		//nopcommerce just takes the first gift card it can find with that coupon code, so it will end up pulling
		//one of the deactivated cards, and then won't be able to use it
		//
		//there are two solutions to this problem:
		//
		//1. modify the source code
		//
		//line 896 of Presentation\Nop.Web\Controllers\ShoppingCartController.cs
		//change this line:
		//    var giftCard = _giftCardService.GetAllGiftCards(null, null, null, null, giftcardcouponcode).FirstOrDefault();
		//to this:
		//    var giftCard = _giftCardService.GetAllGiftCards(null, null, null, true, giftcardcouponcode).FirstOrDefault();
		//
		//or 2:
		//
		//modify the GetAllGiftCards method so that when a coupon code is specified, it will always limit the search to active gift cards

		public IList<GiftCard> GetAllGiftCards(int? purchasedWithOrderId = null, DateTime? startTime = null, DateTime? endTime = null, bool? isGiftCardActivated = null, string giftCardCouponCode = "")
        {
            //hack option no. 2 (see notes above)
            if (giftCardCouponCode != null)
                isGiftCardActivated = true;

            var giftCards = base.GetAllGiftCards(purchasedWithOrderId, startTime, endTime, isGiftCardActivated, giftCardCouponCode);

            //if no coupon code was specified, or if gift cards were found, then return result from base class
            if (giftCardCouponCode == null || giftCards.Any())
                return giftCards;

            var result = new List<GiftCard>();
            
            VoucherQueryResult corpResult = null;
            try
            {
                corpResult = corpQueryService.GetVoucherBalance(giftCardCouponCode, settings.VoucherType);
            }
            catch (Exception ex)
            {
                logger.Error(String.Format("GiftVoucherInterface: Error when querying {0} balance", giftCardCouponCode), ex);
            }

            if (corpResult != null && corpResult.RemainingAmount > 0 && corpResult.ExpiryDate > DateTime.UtcNow)
            {

                var giftCard = new GiftCard
                {
                    CreatedOnUtc = DateTime.UtcNow,
                    Amount = corpResult.RemainingAmount,
                    IsGiftCardActivated = true,
                    GiftCardCouponCode = giftCardCouponCode,
                    Message = "[GiftVoucherInterface]",
                };
                base.InsertGiftCard(giftCard);
                result.Add(giftCard);
            }
            return result;

        }

        public override IList<GiftCard> GetActiveGiftCardsAppliedByCustomer(Customer customer)
        {
            return base.GetActiveGiftCardsAppliedByCustomer(customer);
        }

        public override GiftCard GetGiftCardById(int giftCardId)
        {
            return base.GetGiftCardById(giftCardId);
        }

        public override void UpdateGiftCard(GiftCard giftCard)
        {
            base.UpdateGiftCard(giftCard);
        }

        public override void DeleteGiftCard(GiftCard giftCard)
        {
            throw new NotImplementedException();
        }

        public override string GenerateGiftCardCode()
        {
            throw new NotImplementedException();
        }

        public override void InsertGiftCard(GiftCard giftCard)
        {
            throw new NotImplementedException();
        }

		void IConsumer<EntityUpdated<GiftCard>>.HandleEvent(EntityUpdated<GiftCard> eventMessage)
		{
			throw new NotImplementedException();
		}
	}
}
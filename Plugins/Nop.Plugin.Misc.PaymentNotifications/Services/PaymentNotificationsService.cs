using Nop.Core;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Messages;
using Nop.Core.Domain.Orders;
using Nop.Services.Events;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Messages;
using Nop.Services.Orders;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Nop.Plugin.Misc.PaymentNotifications.Services
{
	public class PaymentNotificationsService : IConsumer<OrderPaidEvent>
	{
		private readonly ILogger _logger;
		private readonly PaymentNotificationsSettings _settings;
		private readonly IMessageTokenProvider _messageTokenProvider;
		private readonly IEmailAccountService _emailAccountService;
		private readonly EmailAccountSettings _emailAccountSettings;
		private readonly ITokenizer _tokenizer;
		private readonly IQueuedEmailService _queuedEmailService;
		private readonly ILanguageService _languageService;
		private readonly IMessageTemplateService _messageTemplateService;
		private readonly IOrderService _orderService;
		private readonly LocalizationSettings _localizationSettings;
		private readonly IStoreContext _storeContext;


		public PaymentNotificationsService(ILogger logger,
			PaymentNotificationsSettings settings,
			IMessageTokenProvider messageTokenProvider,
			IEmailAccountService emailAccountService,
			EmailAccountSettings emailAccountSettings,
			ITokenizer tokenizer,
			IQueuedEmailService queuedEmailService,
			ILanguageService languageService,
			IMessageTemplateService messageTemplateService,
			IOrderService orderService,
			LocalizationSettings localizationSettings,
			IStoreContext storeContext)
		{
			_logger = logger;
			_settings = settings;
			_messageTokenProvider = messageTokenProvider;
			_emailAccountService = emailAccountService;
			_emailAccountSettings = emailAccountSettings;
			_tokenizer = tokenizer;
			_queuedEmailService = queuedEmailService;
			_languageService = languageService;
			_messageTemplateService = messageTemplateService;
			_orderService = orderService;
			_localizationSettings = localizationSettings;
			_storeContext = storeContext;
		}

		public void HandleEvent(OrderPaidEvent eventMessage)
		{
			var order = eventMessage.Order;

			//send email notifications
			int orderPaidStoreOwnerNotificationQueuedEmailId = 0;

			if (_settings.SendStoreOwnerNotification)
				orderPaidStoreOwnerNotificationQueuedEmailId = SendOrderPaidStoreOwnerNotification(order, _localizationSettings.DefaultAdminLanguageId);

			var note = string.Empty;

			if (orderPaidStoreOwnerNotificationQueuedEmailId > 0)
			{
				note = string.Format("\"Order paid\" email (to store owner) has been queued. Queued email identifier: {0}.", orderPaidStoreOwnerNotificationQueuedEmailId);
			}
			else
			{
				note = "\"Order paid\" email (to store owner) not sent by PaymentNotificationService.";
			}
			order.OrderNotes.Add(new OrderNote()
			{
				Note = note,
				DisplayToCustomer = false,
				CreatedOnUtc = DateTime.UtcNow
			});
			_orderService.UpdateOrder(order);


			int orderPaidCustomerNotificationQueuedEmailId = 0;
			if (_settings.SendCustomerNotification)
				orderPaidCustomerNotificationQueuedEmailId = SendOrderPaidCustomerNotification(order, order.CustomerLanguageId);

			if (orderPaidCustomerNotificationQueuedEmailId > 0)
			{
				note = string.Format("\"Order paid\" email (to customer) has been queued. Queued email identifier: {0}.", orderPaidCustomerNotificationQueuedEmailId);
			}
			else
			{
				note = "\"Order paid\" email (to customer) not sent by PaymentNotificationService.";
			}
			order.OrderNotes.Add(new OrderNote()
			{
				Note = note,
				DisplayToCustomer = false,
				CreatedOnUtc = DateTime.UtcNow
			});
			_orderService.UpdateOrder(order);
		}

		public virtual int SendOrderPaidStoreOwnerNotification(Order order, int languageId)
		{
			if (order == null)
				throw new ArgumentNullException("order");

			languageId = EnsureLanguageIsActive(languageId);

			var messageTemplate = GetLocalizedActiveMessageTemplate("OrderPaid.StoreOwnerNotification", languageId);
			if (messageTemplate == null)
				return 0;

			var emailAccount = GetEmailAccountOfMessageTemplate(messageTemplate, languageId);
			var orderTokens = GenerateTokens(order, languageId, emailAccount);
			var toEmail = emailAccount.Email;
			var toName = emailAccount.DisplayName;
			return SendNotification(messageTemplate, emailAccount, languageId, orderTokens, toEmail, toName);
		}

		public virtual int SendOrderPaidCustomerNotification(Order order, int languageId)
		{
			if (order == null)
				throw new ArgumentNullException("order");

			languageId = EnsureLanguageIsActive(languageId);

			var messageTemplate = GetLocalizedActiveMessageTemplate("OrderPaid.CustomerNotification", languageId);
			if (messageTemplate == null)
				return 0;

			var emailAccount = GetEmailAccountOfMessageTemplate(messageTemplate, languageId);
			var orderTokens = GenerateTokens(order, languageId, emailAccount);
			var toEmail = order.BillingAddress.Email;
			var toName = string.Format("{0} {1}", order.BillingAddress.FirstName, order.BillingAddress.LastName);
			return SendNotification(messageTemplate, emailAccount, languageId, orderTokens, toEmail, toName);
		}

		private int EnsureLanguageIsActive(int languageId)
		{
			var language = _languageService.GetLanguageById(languageId);
			if (language == null || !language.Published)
				language = _languageService.GetAllLanguages().FirstOrDefault();

			return language.Id;
		}

		private MessageTemplate GetLocalizedActiveMessageTemplate(string messageTemplateName, int languageId)
		{
			var messageTemplate = _messageTemplateService.GetMessageTemplateByName(messageTemplateName, _storeContext.CurrentStore.Id);
			if (messageTemplate == null)
				return null;

			//var isActive = messageTemplate.GetLocalized((mt) => mt.IsActive, languageId);
			//use
			var isActive = messageTemplate.IsActive;
			if (!isActive)
				return null;

			return messageTemplate;
		}

		private IList<Token> GenerateTokens(Order order, int languageId, EmailAccount email)
		{
			var tokens = new List<Token>();
			_messageTokenProvider.AddStoreTokens(tokens, _storeContext.CurrentStore, email);
			_messageTokenProvider.AddOrderTokens(tokens, order, languageId);
			_messageTokenProvider.AddCustomerTokens(tokens, order.Customer);

			return tokens;
		}

		private EmailAccount GetEmailAccountOfMessageTemplate(MessageTemplate messageTemplate, int languageId)
		{
			var emailAccounId = messageTemplate.GetLocalized(mt => mt.EmailAccountId, languageId);
			var emailAccount = _emailAccountService.GetEmailAccountById(emailAccounId);
			if (emailAccount == null)
				emailAccount = _emailAccountService.GetEmailAccountById(_emailAccountSettings.DefaultEmailAccountId);
			if (emailAccount == null)
				emailAccount = _emailAccountService.GetAllEmailAccounts().FirstOrDefault();
			return emailAccount;

		}

		private int SendNotification(MessageTemplate messageTemplate, EmailAccount emailAccount, int languageId, IEnumerable<Token> tokens, string toEmailAddress, string toName)
		{
			//retrieve localized message template data
			var bcc = messageTemplate.GetLocalized((mt) => mt.BccEmailAddresses, languageId);
			var subject = messageTemplate.GetLocalized((mt) => mt.Subject, languageId);
			var body = messageTemplate.GetLocalized((mt) => mt.Body, languageId);

			//Replace subject and body tokens 
			var subjectReplaced = _tokenizer.Replace(subject, tokens, false);
			var bodyReplaced = _tokenizer.Replace(body, tokens, true);

			var email = new QueuedEmail()
			{
				Priority = QueuedEmailPriority.High,
				From = emailAccount.Email,
				FromName = emailAccount.DisplayName,
				To = toEmailAddress,
				ToName = toName,
				CC = string.Empty,
				Bcc = bcc,
				Subject = subjectReplaced,
				Body = bodyReplaced,
				CreatedOnUtc = DateTime.UtcNow,
				EmailAccountId = emailAccount.Id
			};
			_queuedEmailService.InsertQueuedEmail(email);
			return email.Id;
		}
	}
}
/*
** nopCommerce ajax cart implementation
*/
var AjaxCart =
{
	loadWaiting: false,
	usepopupnotifications: false,
	topcartselector: '',
	topwishlistselector: '',
	flyoutcartselector: '',

	init: function (usepopupnotifications, topcartselector, topwishlistselector, flyoutcartselector)
	{
		this.loadWaiting = false;
		this.usepopupnotifications = usepopupnotifications;
		this.topcartselector = topcartselector;
		this.topwishlistselector = topwishlistselector;
		this.flyoutcartselector = flyoutcartselector;
	},

	setLoadWaiting: function (display)
	{
		displayAjaxLoading(display);
		this.loadWaiting = display;
	},

	//add a product to the cart/wishlist from the catalog pages
	addproducttocart_catalog: function (urladd)
	{
		if (this.loadWaiting !== false)
		{
			return;
		}
		this.setLoadWaiting(true);

		$.ajax(
		{
			cache: false,
			url: urladd,
			type: 'post',
			success: this.success_process,
			complete: this.resetLoadWaiting,
			error: this.ajaxFailure
		});
	},

	//add a product to the cart/wishlist from the product details page
	addproducttocart_details: function (urladd, formselector)
	{
		if (this.loadWaiting !== false)
		{
			return;
		}
		setCookie("urladd", urladd, 1)
		setCookie("formselector", $(formselector).serialize(), 1)

		var ckurl = urladd.replace("addproducttocart", "checkproducttocart");
		$.ajax(
		{
			cache: false,
			url: ckurl,
			type: 'post',
			success: function (data)
			{
				if (data.specs.length > 0)
				{
					if (confirm('This is a single shoe (' + data.specs + '). Are you sure?'))
					{
						var urladd = getCookie("urladd");
						deleteCookie("urladd");
						var formselector = getCookie("formselector");
						deleteCookie("formselector");
						AjaxCart.setLoadWaiting(true);
						$.ajax(
						{
							cache: false,
							url: urladd,
							data: formselector,
							type: 'post',
							success: AjaxCart.success_process,
							complete: AjaxCart.resetLoadWaiting,
							error: AjaxCart.ajaxFailure
						});
					}
				}
				else
				{
					var urladd = getCookie("urladd");
					deleteCookie("urladd");
					var formselector = getCookie("formselector");
					deleteCookie("formselector");
					AjaxCart.setLoadWaiting(true);
					$.ajax(
					{
						cache: false,
						url: urladd,
						data: formselector,
						type: 'post',
						success: AjaxCart.success_process,
						complete: AjaxCart.resetLoadWaiting,
						error: AjaxCart.ajaxFailure
					});
				}
			}
		});
	},

	//add a product to compare list
	addproducttocomparelist: function (urladd)
	{
		if (this.loadWaiting !== false)
		{
			return;
		}
		this.setLoadWaiting(true);

		$.ajax(
		{
			cache: false,
			url: urladd,
			type: 'post',
			success: this.success_process,
			complete: this.resetLoadWaiting,
			error: this.ajaxFailure
		});
	},

	success_process: function (response)
	{
		if (response.updatetopcartsectionhtml)
		{
			$(AjaxCart.topcartselector).html(response.updatetopcartsectionhtml);
		}
		if (response.updatetopwishlistsectionhtml)
		{
			//WDV007
			//fbq('track', 'AddToWishlist');//WDV017
			$(AjaxCart.topwishlistselector).html(response.updatetopwishlistsectionhtml);
			location.reload();
		}
		if (response.updateflyoutcartsectionhtml)
		{
			//WDV007
			//fbq('track', 'AddToCart');//WDV017
			$(AjaxCart.flyoutcartselector).replaceWith(response.updateflyoutcartsectionhtml);
		}

		if (response.refresh)
		{
			location.reload();
		}

		if (response.message)
		{
			//display notification
			if (response.success === true)
			{
				//success
				if (AjaxCart.usepopupnotifications === true)
				{
					displayPopupNotification(response.message, 'success', true);
				}
				else
				{
					//specify timeout for success messages
					displayBarNotification(response.message, 'success', 3500);
				}
			}
			else
			{
				//error
				if (AjaxCart.usepopupnotifications === true)
				{
					displayPopupNotification(response.message, 'error', true);
				}
				else
				{
					//no timeout for errors
					displayBarNotification(response.message, 'error', 0);
				}
			}
			return false;
		}

		if (response.redirect)
		{
			location.href = response.redirect;
			return true;
		}
		return false;
	},

	resetLoadWaiting: function ()
	{
		AjaxCart.setLoadWaiting(false);
	},

	ajaxFailure: function ()
	{
		alert('Failed to add the product. Please refresh the page and try one more time.');
	}
};
// Quantity buttons
//function qtySum(){
//   var arr = document.getElementsByName('qtyInput');
//   var tot=0;
//   for(var i=0;i<arr.length;i++){
//       if(parseInt(arr[i].value))
//           tot += parseInt(arr[i].value);
//   }

//   var cardQty = document.querySelector(".qtyTotal");
//   cardQty.innerHTML = tot;
//} 
//qtySum();

$(function () {

	$(".qtyButtons input").after('<div class="qtyInc"></div>');
	$(".qtyButtons input").before('<div class="qtyDec"></div>');
	$(".qtyDec, .qtyInc").on("click", function () {

		var $button = $(this);
		var oldValue = $button.parent().find("input").val();
		var newVal = 1;
		if ($button.hasClass('qtyInc')) {
			newVal = parseFloat(oldValue) + 1;
		} else {
			// don't allow decrementing below zero
			if (oldValue > 1) {
				newVal = parseFloat(oldValue) - 1;
			} else {
				if ($button.parent().find("input").hasClass("Guests")) {
					newVal = 1;
				} else {
					newVal = parseFloat(oldValue) - 1;
					if (newVal < 0) {
						newVal = 0;
					}
				}
			}
		}

		var oldValueTour = $button.parent().find("input.tour-count").val();
		var newValTour = 1;
		if ($button.hasClass('qtyInc')) {
			newValTour = parseFloat(oldValueTour) + 1;
		} else {
			// don't allow decrementing below zero
			if (oldValueTour > 1) {
				newValTour = parseFloat(oldValueTour) - 1;
			} else {
				if ($button.parent().find("input").hasClass("Guests")) {
					newValTour = 1;
				} else {
					newValTour = parseFloat(oldValueTour) - 1;
					if (newValTour < 0) {
						newValTour = 0;
					}
				}
			}
		}

		$button.parent().find("input").val(newVal);
		var totalValue = 0;
		$(".panel-dropdown-content input.transfer-count").each(function (index, element) {
			totalValue += parseFloat($(this).val());
		});
		$(".qtyTotal").text(totalValue);
		//qtySum();
		$(".qtyTotal").addClass("rotate-x");

		$button.parent().find("input.tour-count").val(newValTour);
		var totalValueTour = 0;
		$(".panel-dropdown-content input.tour-count").each(function (index, element) {
			totalValueTour += parseFloat($(this).val());
		});
		$(".qtyTotalTour").text(totalValueTour);
		//qtySum();
		$(".qtyTotalTour").addClass("rotate-x");
	});

	//function removeAnimation() { $(".qtyTotal").removeClass("rotate-x"); }
	//const counter = document.querySelector(".qtyTotal");
	//counter.addEventListener("animationend", removeAnimation);
});
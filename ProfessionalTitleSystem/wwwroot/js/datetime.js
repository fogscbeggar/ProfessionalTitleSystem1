function getCurrentDateTime() {
	    const now = new Date();
	    const year = now.getFullYear();
	    const month = String(now.getMonth() + 1).padStart(2, '0'); // 月份是从0开始的
	    const day = String(now.getDate()).padStart(2, '0');
	    const hours = String(now.getHours()).padStart(2, '0');
	    const minutes = String(now.getMinutes()).padStart(2, '0');
	    const seconds = String(now.getSeconds()).padStart(2, '0');
	    const weekday = ['日', '一', '二', '三', '四', '五', '六'][now.getDay()]; // 星期几，中文表示
	    return year+"-"+month+"-"+day+" 周"+weekday+" "+hours+":"+minutes+":"+seconds;
	}
	
	$(function(){
		$("#date").html(getCurrentDateTime());
		
		var indexTime=setInterval(function(){
			$("#date").html(getCurrentDateTime())
		},1000)
		
	})
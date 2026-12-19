/* ============================================================
   Almotkaml ERP × Adminator 4.5 — سلوك الهيكل (vanilla JS)
   - تف/طي القوائم الفرعية (nav-item-group)
   - القوائم المنسدلة في الشريط العلوي (dd-wrap)
   - درج القائمة على الشاشات الصغيرة (drawer)
   - تبديل الوضع الليلي/النهاري
   ============================================================ */
(function () {
	'use strict';

	function closeDropdowns(except) {
		var open = document.querySelectorAll('.dd-wrap.is-open');
		for (var i = 0; i < open.length; i++) {
			if (open[i] !== except) open[i].classList.remove('is-open');
		}
	}

	function closeDrawer() {
		document.body.classList.remove('has-drawer-open');
	}

	document.addEventListener('click', function (e) {
		var t = e.target;
		var closest = t && t.closest ? t.closest.bind(t) : null;
		if (!closest) return;

		// تف/طي مجموعة قائمة فرعية
		var navBtn = closest('[data-nav-toggle]');
		if (navBtn) {
			var group = navBtn.closest('.nav-item-group');
			if (group) {
				var open = group.classList.toggle('is-open');
				navBtn.setAttribute('aria-expanded', open ? 'true' : 'false');
			}
			return;
		}

		// فتح/إغلاق قائمة منسدلة (حساب/تنبيهات)
		var ddBtn = closest('[data-dropdown]');
		if (ddBtn) {
			var wrap = ddBtn.closest('.dd-wrap');
			if (wrap) {
				var willOpen = !wrap.classList.contains('is-open');
				closeDropdowns(wrap);
				wrap.classList.toggle('is-open', willOpen);
			}
			e.stopPropagation();
			return;
		}

		// إغلاق القوائم المنسدلة عند النقر خارجها
		if (!closest('.dd-wrap')) closeDropdowns(null);

		// درج القائمة (جوال/تابلت)
		if (closest('[data-drawer-open]')) {
			document.body.classList.add('has-drawer-open');
			return;
		}
		if (closest('[data-drawer-close]')) {
			closeDrawer();
			return;
		}
	});

	document.addEventListener('keydown', function (e) {
		if (e.key === 'Escape' || e.keyCode === 27) {
			closeDropdowns(null);
			closeDrawer();
		}
	});

	// الوضع الليلي/النهاري — نفس مفتاح القالب: dash26-theme
	var themeBtn = document.getElementById('themeToggle');
	if (themeBtn) {
		themeBtn.addEventListener('click', function () {
			var root = document.documentElement;
			var next = root.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
			root.setAttribute('data-theme', next);
			try { localStorage.setItem('dash26-theme', next); } catch (err) { /* تجاهل */ }
		});
	}
})();

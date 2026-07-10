document.addEventListener('DOMContentLoaded', function () {

    // Header
    (function () {

        const header = document.querySelector('.header')

        if (!header) return false

        const scrollableNav = document.querySelector('.scrollable-nav')

        headerCompact()

        window.onscroll = function () {
            headerCompact()
        }

        function headerCompact() {
            if (document.body.scrollTop > 110 || document.documentElement.scrollTop > 110) {
                header.classList.add('header_compact')
                if (scrollableNav) {
                    scrollableNav.classList.add('scrollable-nav_compact')
                }
            }
            else {
                header.classList.remove('header_compact')
                if (scrollableNav) {
                    scrollableNav.classList.remove('scrollable-nav_compact')
                }
            }
        }

    }());



    // Hero-slider
    (function () {

        const heroSlider = document.querySelectorAll('.hero-slider')

        if (!heroSlider.length) return false

        heroSlider.forEach(item => {
            new Swiper(item.querySelector('.slider__container'), {
                pagination: {
                    el: item.querySelector('.slider__fraction'),
                    type: 'fraction'
                },
                navigation: {
                    nextEl: item.querySelector('.slider__btn_next'),
                    prevEl: item.querySelector('.slider__btn_prev')
                },
                loop: true,
                lazy: {
                    //  tell swiper to load images before they appear
                    loadPrevNext: true,
                    // amount of images to load
                    loadPrevNextAmount: 2,
                }
            })
        })

    }());



    // Upgrades
    (function () {

        const upgrades = document.querySelectorAll('.upgrades')

        if (!upgrades.length) return false

        const list = document.querySelectorAll('.upgrades__list')
        const items = document.querySelectorAll('.upgrades__items')
        const item = document.querySelectorAll('.upgrades__item')
        let sliders = []

        if (window.innerWidth < 768) {
            initSlider()
        }
        else {
            destroySlider()
        }

        window.addEventListener('resize', function () {
            if (window.innerWidth < 768) {
                if (!sliders.length) {
                    initSlider()
                }
            }
            else {
                if (sliders.length) {
                    destroySlider()
                }
            }
        }, false)

        function initSlider() {
            addSwiperClasses()

            upgrades.forEach(item => {
                sliders.push(new Swiper(item.querySelector('.upgrades__list'), {
                    slidesPerView: 1.3,
                    spaceBetween: 16
                }))
            })
        }

        function destroySlider() {
            sliders.forEach(slider => {
                slider.destroy()
            })

            sliders = []

            removeSwiperClasses()
        }

        function addSwiperClasses() {
            list.forEach(item => {
                item.classList.add('swiper-container')
            })
            items.forEach(item => {
                item.classList.add('swiper-wrapper')
            })
            item.forEach(item => {
                item.classList.add('swiper-slide')
            })
        }

        function removeSwiperClasses() {
            list.forEach(item => {
                item.classList.remove('swiper-container')
            })
            items.forEach(item => {
                item.classList.remove('swiper-wrapper')
            })
            item.forEach(item => {
                item.classList.remove('swiper-slide')
            })
        }

    }());



    // Upgrade-item
    (function () {

        const upgradeItem = document.querySelectorAll('.upgrade-item')

        if (!upgradeItem.length) return false

        upgradeItem.forEach(item => {
            new Swiper(item.querySelector('.slider__container'), {
                pagination: {
                    el: item.querySelector('.slider__fraction'),
                    type: 'fraction'
                },
                navigation: {
                    nextEl: item.querySelector('.slider__btn_next'),
                    prevEl: item.querySelector('.slider__btn_prev')
                },
                nested: true
            })
        })

    }());



    // Hotels
    (function () {

        const hotels = document.querySelectorAll('.hotels')

        if (!hotels.length) return false

        const list = document.querySelectorAll('.hotels__list')
        const items = document.querySelectorAll('.hotels__items')
        const item = document.querySelectorAll('.hotels__item')
        let sliders = []

        if (window.innerWidth < 768) {
            initSlider()
        }
        else {
            destroySlider()
        }

        window.addEventListener('resize', function () {
            if (window.innerWidth < 768) {
                initSlider()
            }
            else {
                destroySlider()
            }
        }, false)

        function initSlider() {
            addSwiperClasses()

            hotels.forEach(item => {
                sliders.push(new Swiper(item.querySelector('.hotels__list'), {
                    slidesPerView: 1.3,
                    spaceBetween: 12,
                    lazy: {
                        //  tell swiper to load images before they appear
                        loadPrevNext: true,
                        // amount of images to load
                        loadPrevNextAmount: 2,
                    }
                }))
            })
        }

        function destroySlider() {
            if (sliders.length) {
                sliders.forEach(slider => {
                    slider.destroy()
                })

                sliders = []

                removeSwiperClasses()
            }
        }

        function addSwiperClasses() {
            list.forEach(item => {
                item.classList.add('swiper-container')
            })
            items.forEach(item => {
                item.classList.add('swiper-wrapper')
            })
            item.forEach(item => {
                item.classList.add('swiper-slide')
            })
        }

        function removeSwiperClasses() {
            list.forEach(item => {
                item.classList.remove('swiper-container')
            })
            items.forEach(item => {
                item.classList.remove('swiper-wrapper')
            })
            item.forEach(item => {
                item.classList.remove('swiper-slide')
            })
        }

    }());



    // Hotel-item
    (function () {

        const hotelItem = document.querySelectorAll('.hotel-item')

        if (!hotelItem.length) return false

        hotelItem.forEach(item => {
            new Swiper(item.querySelector('.slider__container'), {
                pagination: {
                    el: item.querySelector('.slider__fraction'),
                    type: 'fraction'
                },
                navigation: {
                    nextEl: item.querySelector('.slider__btn-2_next'),
                    prevEl: item.querySelector('.slider__btn-2_prev')
                },
                nested: true
            })
        })

    }());

    //Hotel-item
    (function () {

        const hotelItem = document.querySelector('.hotel-item')

        if (!hotelItem) return false

        const moreButtons = document.querySelectorAll('.hotel-item__more-btn')
        const lessButtons = document.querySelectorAll('.hotel-item__less-btn')

        moreButtons.forEach(function (moreButton) {
            moreButton.addEventListener('click', function (event) {
                const id = event.target.dataset.id
                document.querySelector(`.hotel-item[data-id='${id}']`).classList.add('hotel-item_full')
            })
        })

        lessButtons.forEach(function (lessButton) {
            lessButton.addEventListener('click', function (event) {
                const id = event.target.dataset.id
                document.querySelector(`.hotel-item[data-id='${id}']`).classList.remove('hotel-item_full')
            })
        })

    }());

    // Terms accordeon 

    const termsHeaderBtns = document.querySelectorAll('.term__content-btn');

    termsHeaderBtns.forEach(termBtn => {
        termBtn.addEventListener('click', e => {

            const termContentId = e.target.closest('.term__content-heading').id;
            const termContent = document.querySelector('[data-id=' + termContentId + ']');


            const activeBtn = document.querySelector('.term__content-btn--active');
            const activeContent = document.querySelector('.term__content-content--opened');

            if (activeBtn) {
                if (activeBtn !== e.target) {
                    activeBtn.classList.remove('term__content-btn--active');
                    activeContent.classList.remove('term__content-content--opened');
                }
            }

            if (e.target.classList.contains('term__content-btn--active')) {
                e.target.classList.remove('term__content-btn--active');
                termContent.classList.remove('term__content-content--opened');
            } else {
                e.target.classList.add('term__content-btn--active');
                termContent.classList.add('term__content-content--opened');
            }
        });
    });

    const introVideo = document.querySelector('.intro__video-file');
    const introPlayBtn = document.querySelector('.intro__video-play');
    const introPlayIcon = document.querySelector('.intro__video-play svg');
    let isPlaying = false;
    if (introVideo) {
        introPlayBtn.addEventListener('click', () => {
            if (isPlaying) {
                isPlaying = false;
                introVideo.pause();
                introPlayIcon.style.display = 'block';

            } else {
                isPlaying = true;
                introVideo.play();
                introPlayIcon.style.display = 'none';
            }
        });

    }
});




// scrollable-nav
$(function ($) {

    const $scrollableNav = $('.scrollable-nav')

    if (!$scrollableNav.length) return false

    const $button = $('.scrollable-nav__btn')
    const $dealPageNav = $('.deal-page__nav')
    const $a = $('.scrollable-nav__item a')
    const $section = $('.deal-page__section')
    const $dealPageSidebar = $('.deal-page__sidebar')
    const $dealPageSidebarContent = $('.deal-page__sidebar-content')
    const $dealPageMain = $('.deal-page__main')
    let activeSectionIndex = 1
    let animated = false

    scrollableNavSticky()
    sidebarContentPosition()

    $button.on('click', function () {
        if ($scrollableNav.hasClass('scrollable-nav_active')) {
            $scrollableNav.removeClass('scrollable-nav_active')
        }
        else {
            $scrollableNav.addClass('scrollable-nav_active')
        }
    })

    $(window).on('scroll', function () {
        scrollableNavSticky()
        sidebarContentPosition()

        // Links
        if (!animated) {
            $.each($section, function (i) {
                if ($(window).scrollTop() >= $(this).offset().top - 160) {
                    activeSectionIndex = i + 1
                }
            })

            $a.removeClass('active')
            $(`.scrollable-nav__item:nth-child(${activeSectionIndex}) a`).addClass('active')
        }

    })

    $a.on('click', function (e) {
        e.preventDefault()

        if (animated) return false

        $scrollableNav.removeClass('scrollable-nav_active')

        const scrollTop = $($(this).attr('href')).offset().top - 160

        animated = true

        $('html, body').animate({
            scrollTop: scrollTop
        }, 500, 'swing', function () {
            setTimeout(function () {
                animated = false
            }, 500)
        });

        if (!$(this).hasClass('active')) {
            $a.removeClass('active')
            $(this).addClass('active')
        }
    })

    function scrollableNavSticky() {
        if ($(window).scrollTop() >= $dealPageNav.offset().top - 68) {
            $scrollableNav.addClass('scrollable-nav_sticky')
        }
        else {
            $scrollableNav.removeClass('scrollable-nav_sticky')
        }
    }

    function sidebarContentPosition() {
        if ($(window).scrollTop() >= $dealPageSidebar.offset().top - 152) {
            $dealPageSidebarContent.addClass('deal-page__sidebar-content_sticky')
        }
        else {
            $dealPageSidebarContent.removeClass('deal-page__sidebar-content_sticky')
        }

        if ($(window).scrollTop() >= $dealPageMain.offset().top + $dealPageMain.height() - parseInt($dealPageMain.css('margin-bottom')) - $dealPageSidebarContent.height()) {
            $dealPageSidebar.addClass('deal-page__sidebar_bottom')
        }
        else {
            $dealPageSidebar.removeClass('deal-page__sidebar_bottom')
        }
    }

})



// scrollable-nav-2
$(function ($) {

    const $scrollableNav2 = $('.scrollable-nav-2')

    if (!$scrollableNav2.length) return false

    const $box = $('.scrollable-nav-2__box')
    const $toggle = $('.scrollable-nav-2__toggle')
    const $list = $('.scrollable-nav-2__list')
    const $btn = $('.scrollable-nav-2__btn')
    const btnsCount = $btn.length
    let offsetTop = $scrollableNav2.offset().top
    let headerHeight = $(window).width < 992 ? 60 : 68

    setActiveTab()
    sticky()

    $(window).on('scroll', function () {
        setActiveTab()
        sticky()
    })

    $(window).on('resize', function () {
        offsetTop = $scrollableNav2.offset().top
        headerHeight = $(window).width < 992 ? 60 : 68
    })

    $toggle.on('click', function () {
        $list.toggleClass('scrollable-nav-2__list_active')
    })

    $btn.on('click', function () {
        $list.removeClass('scrollable-nav-2__list_active')
    })

    function setActiveTab() {
        for (let i = btnsCount - 1; i >= 0; i--) {
            const btnSelector = $($btn[i]).data('scroll-to')

            if (window.scrollY > $(btnSelector).offset().top - 300) {
                $btn.removeClass('scrollable-nav-2__btn_active')
                $($btn[i]).addClass('scrollable-nav-2__btn_active')
                return false
            }
        }
    }

    function sticky() {
        if ($(window).scrollTop() >= offsetTop - headerHeight) {
            $box.addClass('scrollable-nav-2__box_sticky')
        }
        else {
            $box.removeClass('scrollable-nav-2__box_sticky')
        }
    }

})



// data-scroll-to
$(function ($) {

    const $scrollTo = $('[data-scroll-to]')

    if (!$scrollTo.length) return false

    $scrollTo.on('click', function () {
        const selector = $(this).data('scroll-to')
        const offset = +$(this).data('scroll-to-offset') ? +$(this).data('scroll-to-offset') : 0

        scrollToSection(selector, offset)
    })

})



// Deal-overview
$(function ($) {
    const $dealOverview = $('.deal-overview')
    if (!$dealOverview.length) return false
    const $moreBtn = $('.deal-overview__more-btn')
    const $lessBtn = $('.deal-overview__less-btn')
    $moreBtn.on('click', function () {
        $dealOverview.addClass('deal-overview_full')
    })
    $lessBtn.on('click', function () {
        $dealOverview.removeClass('deal-overview_full')
    })
})



// call time
$(function ($) {

    const $callTime = $('#call-time')

    if (!$callTime.length) return false

    if ($callTime.length) {
        const months = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"]
        const weekdays = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"]
        const shortWeekdays = ["Mon", "Tue", "Wed", "Thu", "Fr", "Sat", "Sun"]
        let today = new Date()
        let tomorrow = new Date(new Date().getTime() + 24 * 60 * 60 * 1000)
        let tomorrowAfter = new Date(new Date().getTime() + 48 * 60 * 60 * 1000)
        let todayText = `Today - ${shortWeekdays[today.getDay() - 1]} ${today.getDate()} ${months[today.getMonth()]}`
        let tomorrowText = `Tomorrow - ${shortWeekdays[tomorrow.getDay() - 1]} ${tomorrow.getDate()} ${months[tomorrow.getMonth()]}`
        let tomorrowAfterText = `${weekdays[tomorrowAfter.getDay() - 1]} - ${tomorrowAfter.getDate()} ${months[tomorrowAfter.getMonth()]}`
        let londonTimeHour = parseInt(new Date().toLocaleString('en-GB', { timeZone: 'Europe/London' }).slice(12, 14))

        $callTime.find('optgroup[data-index="1"]').attr('label', todayText)
        $callTime.find('optgroup[data-index="2"]').attr('label', tomorrowText)
        $callTime.find('optgroup[data-index="3"]').attr('label', tomorrowAfterText)

        if (londonTimeHour >= 23) {
            $callTime.find('optgroup[data-index="1"]').remove()
        }
        else if (londonTimeHour >= 18) {
            $callTime.find(`
				optgroup[data-index="1"] option:nth-child(1),
				optgroup[data-index="1"] option:nth-child(2),
				optgroup[data-index="1"] option:nth-child(3)
			`).remove()
        }
        else if (londonTimeHour >= 15) {
            $callTime.find(`
				optgroup[data-index="1"] option:nth-child(1),
				optgroup[data-index="1"] option:nth-child(2)
			`).remove()
        }
        else if (londonTimeHour >= 12) {
            $callTime.find(`
				optgroup[data-index="1"] option:nth-child(1)
			`).remove()
        }

        $.each($callTime.find('optgroup[data-index="1"] option'), function () {
            const value = $(this).attr('value')
            $(this).attr('value', `${weekdays[today.getDay() - 1]} ${today.getDate()} ${months[today.getMonth()]}, ${value}`)
        })
        $.each($callTime.find('optgroup[data-index="2"] option'), function () {
            const value = $(this).attr('value')
            $(this).attr('value', `${weekdays[tomorrow.getDay() - 1]} ${tomorrow.getDate()} ${months[tomorrow.getMonth()]}, ${value}`)
        })
        $.each($callTime.find('optgroup[data-index="3"] option'), function () {
            const value = $(this).attr('value')
            $(this).attr('value', `${weekdays[tomorrowAfter.getDay() - 1]} ${tomorrowAfter.getDate()} ${months[tomorrowAfter.getMonth()]}, ${value}`)
        })
    }

})



// a-z-list
$(function ($) {

    const $azList = $('.a-z-list')

    if (!$azList.length) return false

    const $title = $('.a-z-list__title')

    $title.on('click', function () {
        $(this).parent().toggleClass('a-z-list__item_active')
    })

})



// destinations search
$(function ($) {

    const $destinationsSearch = $('.destinations__search')

    if (!$destinationsSearch.length) return false

    const $search = $('.destinations__search')
    const $input = $destinationsSearch.find('.search__input')
    const $result = $destinationsSearch.find('.search__result')

    let countriesByRegions = []
    let allCountries = []

    countriesByRegionsModel.forEach(function (region) {
        let item = {
            region: region.name,
            href: `/destinations/${region.sefUrl}/countries`,
            countries: []
        }

        region.destinationPages.forEach(function (country) {
            item.countries.push({
                country: country.name,
                href: `/destinations/${region.sefUrl}/countries/${country.sefUrl}`
            })
        })

        countriesByRegions.push(item)
    })

    countriesByRegions.forEach(function (region) {
        region.countries.forEach(function (country) {
            allCountries.push({
                country: country.country,
                href: country.href
            })
        })
    })

    // sort by country name
    allCountries.sort(function (a, b) {
        if (a.country.toLowerCase() < b.country.toLowerCase()) return -1
        if (a.country.toLowerCase() > b.country.toLowerCase()) return 1
        return 0
    })

    let allCountriesHtml = '<ul class="search__result-items">'

    allCountries.forEach(function (country) {
        allCountriesHtml += `
			<li class="search__result-item">
				<a href="${country.href}" class="search__result-link">${country.country}</a>
			</li>
		`
    })

    allCountriesHtml += '</ul>'

    $destinationsSearch.on('click', function (event) {
        event.stopPropagation()

        $search.addClass('destinations__search_active search_active')

        if (!$input.val()) {
            $result.html(allCountriesHtml)
        }
    })

    $(document).on('click', function () {
        $search.removeClass('destinations__search_active search_active')
    })

    $input.on('input', function () {
        let searchString = $(this).val()

        if (!searchString) {
            $result.html(allCountriesHtml)
            return false
        }

        let html = ''

        countriesByRegions.forEach(function (region) {
            let countries = []

            region.countries.forEach(function (country) {
                if (startsWith(country.country.toLowerCase(), searchString.toLowerCase())) {
                    countries.push({
                        country: country.country,
                        href: country.href
                    })
                }
            })

            if (countries.length) {
                html += `
					<div class="search__result-group">
						<a href="${region.href}" class="search__result-title">${region.region}</a>
						<ul class="search__result-items">
				`

                countries.forEach(function (country) {
                    html += `
						<li class="search__result-item">
							<a href="${country.href}" class="search__result-link">${country.country}</a>
						</li>
					`
                })

                html += `
						</ul>
					</div>
				`
            }
        })

        if (html) {
            $result.html(html)
        }
        else {
            $result.html('<div class="search__not-found">not found</div>')
        }
    })

})



// HELPERS
function startsWith(str, word) {
    return str.lastIndexOf(word, 0) === 0
}



// destinations
$(function ($) {

    const $destinations = $('.destinations')

    if (!$destinations.length) return false

    const $overview = $('.destinations__overview')
    const $overviewDesc = $('.destinations__overview-desc')
    const $overviewText = $('.destinations__overview-text')
    const $overviewDescBtn = $('.destinations__overview-desc-btn')
    let overviewDescHeight = $overviewDesc.height()
    let overviewTextHeight = $overviewText.height()

    if (overviewTextHeight > overviewDescHeight) {
        $overviewDesc.addClass('destinations__overview-desc_overflow')
        $overviewDescBtn.removeClass('_hidden')
    }
    else {
        $overviewDesc.removeClass('destinations__overview-desc_overflow')
        $overviewDescBtn.addClass('_hidden')
    }

    $overviewDescBtn.on('click', function () {
        $overview.toggleClass('destinations__overview_active')
    })

    window.addEventListener('resize', function () {
        overviewDescHeight = $overviewDesc.height()
        overviewTextHeight = $overviewText.height()

        if (overviewTextHeight > overviewDescHeight) {
            $overviewDesc.addClass('destinations__overview-desc_overflow')
            $overviewDescBtn.removeClass('_hidden')
        }
        else {
            $overviewDesc.removeClass('destinations__overview-desc_overflow')
            $overviewDescBtn.addClass('_hidden')
        }
    }, false)

})



// countries-list
$(function ($) {

    const $countriesList = $('.countries-list')

    if (!$countriesList.length) return false

    const $toggle = $('.countries-list__toggle')

    $toggle.on('click', function () {
        $(this).toggleClass('countries-list__toggle_active')
    })

})




// gallery
$(function ($) {

    const $gallery = $('.gallery')

    if (!$gallery.length) return false

    new Swiper('.gallery', {
        navigation: {
            nextEl: '.gallery__next',
            prevEl: '.gallery__prev'
        }
    })

})




// nav-mob
$(function ($) {

    const $navMob = $('.nav-mob')

    if (!$navMob.length) return false

    const $nav = $('.nav-mob__nav')
    const $enquireBtn = $('.nav-mob__enquire-btn')
    const $destinationsBtn = $('#destinations-btn')
    const $destinations = $('.nav-mob__destinations')
    const $regionBtn = $destinations.find('[data-region-id]')
    const $destinationsRegion = $('.nav-mob__destinations-region')
    const $backBtn = $('.nav-mob__back-btn')

    $destinationsBtn.on('click', function () {
        hideMainNav()
        showDestinationsNav()
    })

    $backBtn.on('click', function () {
        const backTo = $(this).data('back-to')

        switch (backTo) {
            case 'main':
                hideDestinationsNav()
                showMainNav()
                break;

            case 'destinations':
                hideDestinationsRegionNav()
                showDestinationsNav()
                break;
        }
    })

    $regionBtn.on('click', function () {
        const regionId = $(this).data('region-id')

        hideDestinationsNav()
        $(`.nav-mob__destinations-region[data-region-id="${regionId}"]`).show()
    })

    function hideMainNav() {
        $nav.hide()
        $enquireBtn.hide()
    }

    function showMainNav() {
        $nav.show()
        $enquireBtn.show()
    }

    function hideDestinationsNav() {
        $destinations.hide()
    }

    function showDestinationsNav() {
        $destinations.show()
    }

    function hideDestinationsRegionNav() {
        $destinationsRegion.hide()
    }

})



// nav
$(function ($) {

    const $nav = $('.nav')

    if (!$nav.length) return false

    const $destinationsMenuLink = $('.nav__destinations-menu-link')
    const $destinationsBoxContent = $('.nav__destinations-box-content')
    const $destinationsPreview = $('.nav__destinations-preview')

    $destinationsMenuLink.hover(function () {
        const regionId = $(this).data('region-id')

        $destinationsMenuLink.removeClass('nav__destinations-menu-link_active')
        $destinationsBoxContent.removeClass('nav__destinations-box-content_active')

        if (regionId) {
            $(this).addClass('nav__destinations-menu-link_active')
            $(`.nav__destinations-box-content[data-region-id="${regionId}"]`).addClass('nav__destinations-box-content_active')
            $destinationsPreview.hide()
        }
        else {
            $destinationsPreview.show()
        }
    })

})



// regions-map
$(function ($) {

    const $regionsMap = $('.regions-map')

    if (!$regionsMap.length) return false

    const $region = $('.regions-map__region')

    $region.on('click', function () {
        const href = $(this).data('href')

        document.location.href = href
    })

})



// deals-demo-2
$(function ($) {

    const dealsDemo2_slider = document.querySelectorAll('.deals-demo-2_slider')

    if (!dealsDemo2_slider.length) return false

    const itemsContainer = document.querySelectorAll('.deals-demo-2_slider .deals-demo-2__items-container')
    const items = document.querySelectorAll('.deals-demo-2_slider .deals-demo-2__items')
    const item = document.querySelectorAll('.deals-demo-2_slider .deals-demo-2__item')
    let sliders = []

    if (window.innerWidth < 768) {
        initSlider()
    }
    else {
        destroySlider()
    }

    window.addEventListener('resize', function () {
        if (window.innerWidth < 768) {
            if (!sliders.length) {
                initSlider()
            }
        }
        else {
            if (sliders.length) {
                destroySlider()
            }
        }
    }, false)

    function initSlider() {
        addSwiperClasses()

        dealsDemo2_slider.forEach(item => {
            sliders.push(new Swiper(item.querySelector('.deals-demo-2__items-container'), {
                slidesPerView: 1.25,
                freeMode: true
            }))
        })
    }

    function destroySlider() {
        sliders.forEach(slider => {
            slider.destroy()
        })

        sliders = []

        removeSwiperClasses()
    }

    function addSwiperClasses() {
        itemsContainer.forEach(item => {
            item.classList.add('swiper-container')
        })
        items.forEach(item => {
            item.classList.add('swiper-wrapper')
        })
        item.forEach(item => {
            item.classList.add('swiper-slide')
        })
    }

    function removeSwiperClasses() {
        itemsContainer.forEach(item => {
            item.classList.remove('swiper-container')
        })
        items.forEach(item => {
            item.classList.remove('swiper-wrapper')
        })
        item.forEach(item => {
            item.classList.remove('swiper-slide')
        })
    }

})



// deals-demo-3
$(function ($) {

    const $dealsDemo3 = $('.deals-demo-3')

    if (!$dealsDemo3.length) return false

    let swiper = new Swiper('.deals-demo-3__items-container', {
        slidesPerView: 1.25,
        spaceBetween: 12,
        watchOverflow: true,

        breakpoints: {
            768: {
                slidesPerView: 2.25,
                spaceBetween: 16,
                navigation: {
                    prevEl: '.deals-demo-3__prev',
                    nextEl: '.deals-demo-3__next',
                }
            },
            850: {
                slidesPerView: 2,
                spaceBetween: 16,
                navigation: {
                    prevEl: '.deals-demo-3__prev',
                    nextEl: '.deals-demo-3__next',
                }
            },
            1110: {
                slidesPerView: 3,
                spaceBetween: 16,
                navigation: {
                    prevEl: '.deals-demo-3__prev',
                    nextEl: '.deals-demo-3__next',
                }
            },
            1350: {
                slidesPerView: 4,
                spaceBetween: 16,
                navigation: {
                    prevEl: '.deals-demo-3__prev',
                    nextEl: '.deals-demo-3__next',
                }
            },
            1650: {
                slidesPerView: 5,
                spaceBetween: 16,
                navigation: {
                    prevEl: '.deals-demo-3__prev',
                    nextEl: '.deals-demo-3__next',
                }
            }
        }
    })

})



// destinations countries show more
$(function ($) {

    const $destinationsCountries = $('.destinations__countries')

    if (!$destinationsCountries.length || typeof hiddenCountries == 'undefined') return false

    const $moreBtn = $destinationsCountries.find('.cards__more-btn')
    const $items = $destinationsCountries.find('.cards__items')

    $moreBtn.on('click', function () {
        if (!hiddenCountries.length) return false

        let newCountries = []
        let count = hiddenCountries.length >= 6 ? 6 : hiddenCountries.length
        let html = ''

        newCountries = hiddenCountries.splice(0, count)

        if (!hiddenCountries.length) {
            $moreBtn.hide()
        }

        $.each(newCountries, function () {
            html += `
				<a href="${this.href ? this.href : ''}" class="cards__item card">
					<div class="card__visual">
						<img src="${this.image ? this.image : ''}" alt="${this.name ? this.name : ''}" class="card__img">
					</div>
					<div class="card__content">
						<div class="card__title">${this.name ? this.name : ''}</div>
						<div class="card__desc">${this.descShort ? this.descShort : ''}</div>
						<div class="card__btn">Read more</div>
					</div>
				</a>
			`
        })

        $items.append(html)
    })

})



// things to do show more
$(function ($) {

    const $thingsToDo = $('.destinations__things-to-do')

    if (!$thingsToDo.length || typeof hiddenThingsToDo == 'undefined') {
        return false
    }

    const $moreBtn = $thingsToDo.find('.cards-demo__more-btn')
    const $items = $thingsToDo.find('.cards-demo__items')

    $moreBtn.on('click', function () {
        if (!hiddenThingsToDo.length) return false

        let newItems = []
        let count = hiddenThingsToDo.length >= 5 ? 5 : hiddenThingsToDo.length
        let itemsHtml = ''
        let modalsHtml = ''

        newItems = hiddenThingsToDo.splice(0, count)

        if (!hiddenThingsToDo.length) {
            $moreBtn.hide()
        }

        $.each(newItems, function () {
            itemsHtml += `
				<div class="cards-demo__item card card_theme_2" on="tap:'things-to-do-${this.id}'">
					<div class="card__visual">
						<img src="${this.image ? this.image : ''}" alt="${this.title ? this.title : ''}" class="card__img">
					</div>
					<div class="card__content">
						<div class="card__title">${this.title ? this.title : ''}</div>
						<div class="card__desc">
							${this.shortDesc ? this.shortDesc : ''}...
						</div>
						<div class="card__btn">Read more</div>
					</div>
				</div>
			`

            modalsHtml += `
				<amp-lightbox class="modal" id="things-to-do-${this.id}" layout="nodisplay">
					<div class="modal__inner" on="tap:'things-to-do-${this.id}'.close">
						<div class="modal__box" on="tap: 'things-to-do-${this.id}'">
							<div class="modal__header">
								<div class="modal__close" on="tap:'things-to-do-${this.id}'.close"></div>
								<div class="modal__heading">${this.title ? this.title : ''}</div>
							</div>
							<div class="modal__content scrollbar">
								<div class="info-demo-box">
									<amp-img class="info-demo-box__img"
										alt="${this.title ? this.title : ''}"
										src="${this.image ? this.image : ''}"
										width="580"
										height="270"
										layout="responsive">
									</amp-img>
									<div class="info-demo-box__content">
										<div class="info-demo-box__intro">
											${this.desc ? this.desc : ''}
										</div>
									</div>
								</div>
							</div>
						</div>
					</div>
				</amp-lightbox>
			`
        })

        $items.append(itemsHtml)
        $('body').append(modalsHtml)
    })
})

// Holiday Types show more
$(function ($) {

    const $destinationsDemo = $('.destinations-demo')

    if (!$destinationsDemo.length || typeof hiddenHolidayTypes == 'undefined') return false

    const $moreBtn = $destinationsDemo.find('.destinations-demo__more')
    const $items = $destinationsDemo.find('.destinations-demo__items')

    $moreBtn.on('click', function () {
        if (!hiddenHolidayTypes.length) return false

        let newHolidayTypes = []
        let count = hiddenHolidayTypes.length >= 6 ? 6 : hiddenHolidayTypes.length
        let html = ''

        newHolidayTypes = hiddenHolidayTypes.splice(0, count)

        if (!hiddenHolidayTypes.length) {
            $moreBtn.hide()
        }

        $.each(newHolidayTypes, function () {
            html += `
				<a class="destinations-demo__item destination-preview" href="${this.href ? this.href : ''}">
					<div class="destination-preview__visual">
						<img class="destination-preview__img" src="${this.image ? this.image : ''}" alt="">
					</div>
					<div class="destination-preview__name">${this.name ? this.name : ''}</div>
				</a>
			`
        })

        $items.append(html)
    })

})

// input-count
$(function ($) {

    $(document).on('click', '.input-count__control', function () {
        if ($(this).hasClass('input-count__control_disabled')) return false

        const $input = $(this).parent().parent().find('.input-count__input')
        const $minus = $(this).hasClass('input-count__control_minus') ? $(this) : $(this).parent().find('.input-count__control_minus')
        let count = +$input.val()
        let min = $input.attr('min')

        // plus
        if ($(this).hasClass('input-count__control_plus')) {
            count++
        }
        // minus
        else {
            count--
        }

        $input.val(count)

        if (count > min) {
            $minus.removeClass('input-count__control_disabled')
        }
        else {
            $minus.addClass('input-count__control_disabled')
        }
    })

    $(document).on('input', '.input-count__input', function () {
        const $minus = $(this).parent().parent().find('.input-count__control_minus')

        $(this).val(Math.round($(this).val()))

        if (+$(this).val()) {
            $minus.removeClass('input-count__control_disabled')
        }
        else {
            $minus.addClass('input-count__control_disabled')
        }
    })

})



// datepicker
$(function ($) {

    $('.input_datepicker').datepicker({
        language: 'en',
        autoClose: true,
        // inline: true,
        offset: 10,
        navTitles: {
            days: 'MM yyyy',
            // months: 'yyyy',
            // years: 'yyyy1 - yyyy2'
        }
    })

    $('.filter__date').datepicker({
        language: 'en',
        autoClose: true,
        offset: 10,
        navTitles: {
            days: 'MM yyyy'
        },
        range: true,
        minDate: new Date(),
    })

})



// utm_source
$(function ($) {

    /* 
    ***************************************************
 
    Travel Center UK utm_source Call Tracking
 
    Cookie Stores the original source of a visitor by reading the 'utm_source code' of the 'utm_source' URL 
    parameter of the incoming link (eg. www.travelcenteruk.co.uk?utm_source=utm_sourcePARAMETER). Phone 
    number is updated based on utm_source code.
 
    To track a new utm_source, add another case to the switch statement.
 
    ***************************************************
    */



    // Get the value for the parameter named utm_source
    let param = getParameterByName('utm_source')
    let phone = ''
    let phoneHref = ''
    let utm_sourceCode = null

    // Store the utm_source cookie if it dosnt exist yet (new visitors) 
    if (param && document.cookie.indexOf("utm_source") < 0) {
        setutm_source(param)
    }

    // Read the utm_source parameter 
    //utm_sourceCode = getutm_source()

    //switch (utm_sourceCode) {
    //	case '=google':
    //		phone = '0203 515 9032'
    //		phoneHref = 'tel:02035159032'
    //		break

    //	default:
    //		phone = '0203 023 7776'
    //		phoneHref = 'tel:02030237776'
    //}

    //// set phone number
    //$('.header__phone').html(phone)
    //$('.header__phone').attr('href', phoneHref)
    //$('.footer__contact-item_phone').html(phone)
    //$('.footer__contact-item_phone').attr('href', phoneHref)



    // Function to read URL parameters
    function getParameterByName(name) {
        name = name.replace(/[\[]/, "\\\[").replace(/[\]]/, "\\\]")
        let regex = new RegExp("[\\?&]" + name + "=([^&#]*)"),
            results = regex.exec(location.search)
        return results == null ? null : decodeURIComponent(results[1].replace(/\+/g, " "))
    }

    // Function to store utm_source parameter as cookie
    function setutm_source(param) {
        let d = new Date()
        d.setTime(d.getTime() + (15 * 60 * 1000))
        let expires = "expires=" + d.toGMTString()
        document.cookie = "utm_source=" + param + "; " + expires + "; path=/"
    }

    // Function to read the utm_source parameter from utm_source cookie
    function getutm_source() {
        let name = "utm_source"
        let ca = document.cookie.split(';')
        for (let i = 0; i < ca.length; i++) {
            var c = ca[i].trim()
            if (c.indexOf(name) == 0) return c.substring(name.length, c.length)
        }
        return c
    }

});

// demo-slider
(function () {

    const demoSlider = document.querySelectorAll('.demo-slider')

    if (!demoSlider.length) return false

    const itemsContainer = document.querySelectorAll('.demo-slider__items-container')
    const items = document.querySelectorAll('.demo-slider__items')
    const item = document.querySelectorAll('.demo-slider__item')
    const $moreBtn = $('.demo-slider__more-btn')
    const hiddenItem = document.querySelectorAll('.demo-slider__item_hidden')
    const hiddenItemsCount = hiddenItem.length
    let showItemsCount = 3
    let firstHiddenItemIndex = 0
    let sliders = []

    $moreBtn.on('click', function () {
        if (showItemsCount > hiddenItemsCount - firstHiddenItemIndex) {
            showItemsCount = hiddenItemsCount - firstHiddenItemIndex
        }

        for (let i = 0; i < showItemsCount; i++) {
            hiddenItem[firstHiddenItemIndex].classList.remove('demo-slider__item_hidden')
            firstHiddenItemIndex++
        }

        if (hiddenItemsCount <= firstHiddenItemIndex) {
            $moreBtn.hide()
            return false
        }
    })

    if (window.innerWidth >= 768) {
        init()
    }
    else {
        destroy()
    }

    window.addEventListener('resize', function () {
        if (window.innerWidth >= 768) {
            if (!sliders.length) {
                init()
            }
        }
        else {
            if (sliders.length) {
                destroy()
            }
        }
    }, false)

    function init() {
        addSwiperClasses()

        demoSlider.forEach(item => {
            sliders.push(new Swiper(item.querySelector('.demo-slider__items-container'), {
                slidesPerView: 2,
                spaceBetween: 20,
                navigation: {
                    nextEl: item.querySelector('.demo-slider__next'),
                    prevEl: item.querySelector('.demo-slider__prev')
                },
                watchOverflow: true,
                breakpoints: {
                    992: {
                        slidesPerView: 3,
                        spaceBetween: 20,
                    },
                    1200: {
                        slidesPerView: 3,
                        spaceBetween: 30,
                    },
                    1650: {
                        slidesPerView: 3,
                        spaceBetween: 46,
                    }
                },
                on: {
                    init: function () {
                        itemsContainer.forEach(function (item) {
                            item.classList.add('demo-slider__items-container_ready')
                        })
                    }
                }
            }))
        })
    }

    function destroy() {
        sliders.forEach(slider => {
            slider.destroy()
        })

        sliders = []

        removeSwiperClasses()
    }

    function addSwiperClasses() {
        itemsContainer.forEach(item => {
            item.classList.add('swiper-container')
        })
        items.forEach(item => {
            item.classList.add('swiper-wrapper')
        })
        item.forEach(item => {
            item.classList.add('swiper-slide')
        })
    }

    function removeSwiperClasses() {
        itemsContainer.forEach(item => {
            item.classList.remove('swiper-container')
        })
        items.forEach(item => {
            item.classList.remove('swiper-wrapper')
        })
        item.forEach(item => {
            item.classList.remove('swiper-slide')
        })
    }

}());



// filter
$(function ($) {

    const $filter = $('.filter')

    if (!$filter.length) return false

    const $header = $('.header')
    let ps = null

    if ($(window).width() < 1200) {
        initScrollbar()
    }

    $('.filter__title_toggle').on('click', function () {
        $(this).toggleClass('filter__title_active')
    })

    $('.filter-btn').on('click', function () {
        $filter.addClass('filter_active')
    })

    $(document).on('click', function (event) {
        const $target = $(event.target)

        if (
            $target.is('.filter') ||
            $target.is('.filter__btn') ||
            $target.is('.filter__action_submit')
        ) {
            $filter.removeClass('filter_active')
        }
    })

    $(window).on('scroll', function () {
        if ($header.hasClass('header_compact')) {
            $filter.removeClass('filter_down')
        }
        else {
            $filter.addClass('filter_down')
        }
    })

    $(window).on('resize', function () {
        if ($(window).width() < 1200) {
            if (!ps) {
                initScrollbar()
            }
        }
        else {
            if (ps) {
                destroyScrollbar()
            }
        }
    })

    function initScrollbar() {
        ps = new PerfectScrollbar('.filter__box', {
            wheelSpeed: 0.5,
            wheelPropagation: false,
            minScrollbarLength: 20
        })
    }

    function destroyScrollbar() {
        ps.destroy()
        ps = null
    }

})



// filter-search
$(function ($) {

    const $filterSearch = $('.filter-search')

    if (!$filterSearch.length) return false

    const $input = $('.filter-search__input')

    const ps = new PerfectScrollbar('.filter-search__list', {
        wheelSpeed: 0.5,
        wheelPropagation: false,
        minScrollbarLength: 20
    })

    $input.on('click', function () {
        $(this).parent().addClass('filter-search_active')
    })

    $input.on('input', function () {
        let searchString = $(this).val()

        const $item = $(this).parent().find('.filter-search__item')
        const $empty = $(this).parent().find('.filter-search__empty')
        let matches = 0

        if (!searchString) {
            $item.removeClass('filter-search__item_hidden')
            $empty.removeClass('filter-search__empty_active')
            $(this).removeClass('filter-search__input_filled')
            ps.update()
            return false
        }
        else {
            $(this).addClass('filter-search__input_filled')
        }

        $.each($item, function () {
            if (startsWith($(this).data('value').toLowerCase(), searchString.toLowerCase())) {
                $(this).removeClass('filter-search__item_hidden')
                matches++
            }
            else {
                $(this).addClass('filter-search__item_hidden')
            }
        })

        if (!matches) {
            $empty.addClass('filter-search__empty_active')
        }

        ps.update()
    })

    $(document).on('click', function (event) {
        const $target = $(event.target)

        if (
            !$target.is('.filter-search') &&
            !$target.parents().is('.filter-search')
        ) {
            $filterSearch.removeClass('filter-search_active')
        }
    })

})



// scrollToSection Function
function scrollToSection(selector, offset = 0) {
    const windowWidth = $(window).width()
    const el = document.querySelector(selector)
    const yOffset = -offset
    let offsetTop = windowWidth < 992 ? 60 : 68
    const y = el.getBoundingClientRect().top + window.pageYOffset - offsetTop + yOffset

    if (el) {
        window.scrollTo({ top: y, behavior: 'smooth' })
    }
}



// banner-slider
$(function ($) {

    const $bannerSlider = $('.banner-slider')

    if (!$bannerSlider.length) return false

    let slider = new Swiper('.banner-slider__container', {
        navigation: {
            nextEl: '.banner-slider__next',
            prevEl: '.banner-slider__prev'
        },
        pagination: {
            el: '.banner-slider__dots',
            clickable: true
        },
        autoplay: {
            delay: 7000,
        },
        watchOverflow: true,
    })

})




// deal-enquiry
$(function ($) {

    const $dealEnquiry = $('.deal-enquiry')

    if (!$dealEnquiry.length) return false

    const $radio = $dealEnquiry.find('input[type="radio"]')
    const $btn = $('.deal-enquiry__btn')
    const href = $btn.attr('href')
    let methodClass = $dealEnquiry.find('input[type="radio"]:checked').val()
    let param = '&economyClass=' + (methodClass === '1' ? 'true' : 'false')

    $btn.attr('href', href + param)

    $radio.change(function () {
        methodClass = this.value
        param = '&economyClass=' + (methodClass === '1' ? 'true' : 'false')
        $btn.attr('href', href + param)
    })

})


// FAQ-Section
$(function () {

    const accordionButtons = document.querySelectorAll(".accordion-item button");

    accordionButtons.forEach((button) => {
        button.addEventListener("click", () => {
            accordionButtons.forEach((otherButton) => {
                if (otherButton !== button) {
                    otherButton.setAttribute("aria-expanded", "false");
                    const otherContent = otherButton.nextElementSibling;
                    otherContent.style.display = "none";
                }
            });
            const isExpanded = button.getAttribute("aria-expanded") === "true";
            button.setAttribute("aria-expanded", !isExpanded);
            const content = button.nextElementSibling;
            content.style.display = isExpanded ? "none" : "block";
        });
    });
});
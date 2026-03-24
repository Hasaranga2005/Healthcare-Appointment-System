// ======================
// OHAS Application - Main JS
// ======================

$(function () {
    console.log('✅ OHAS Application Initialized');
        
    // ======================
    // FORM VALIDATION & ENHANCEMENT
    // ======================
    $('form').each(function () {
        $(this).find('input, select, textarea').on('blur', function () {
            validateField($(this));
        });
    });

    $('form').on('submit', function () {
        const form = $(this);
        const submitBtn = form.find('button[type="submit"]');
        submitBtn.prop('disabled', true)
            .html('<span class="spinner-border spinner-border-sm"></span> Loading...');

        // Prevent infinite loading
        setTimeout(() => {
            submitBtn.prop('disabled', false).html('Submit');
        }, 5000);
    });

    // ======================
    // NAVIGATION & UI ENHANCEMENTS
    // ======================
    $('a[href^="#"]').on('click', function (e) {
        e.preventDefault();
        const target = $(this.getAttribute('href'));
        if (target.length) {
            $('html, body').animate({ scrollTop: target.offset().top - 70 }, 1000, 'easeInOutExpo');
        }
    });

    const currentPage = window.location.pathname;
    $('.navbar-nav .nav-link').each(function () {
        if ($(this).attr('href') === currentPage) {
            $(this).addClass('active').closest('.nav-item').addClass('active');
        }
    });

    // ======================
    // NOTIFICATION SYSTEM
    // ======================
    $('.alert:not(.alert-permanent)').delay(5000).fadeOut(1000, function () {
        $(this).remove();
    });

    $('.alert .btn-close').on('click', function () {
        $(this).closest('.alert').fadeOut(300, function () {
            $(this).remove();
        });
    });

    // ======================
    // MODAL ENHANCEMENTS
    // ======================
    $('.modal').on('hidden.bs.modal', function () {
        $(this).find('form')[0]?.reset();
        $(this).find('.invalid-feedback').remove();
        $(this).find('.is-invalid').removeClass('is-invalid');
    });

    // ======================
    // TABLE ENHANCEMENTS
    // ======================
    $('table').addClass('table-responsive');

    $('table th.sortable').on('click', function () {
        const table = $(this).closest('table');
        const rows = table.find('tbody tr').toArray();
        const column = $(this).index();
        const direction = $(this).hasClass('asc') ? -1 : 1;
        $(this).toggleClass('asc desc');

        rows.sort((a, b) => {
            const aValue = $(a).find('td').eq(column).text().trim();
            const bValue = $(b).find('td').eq(column).text().trim();
            return aValue.localeCompare(bValue) * direction;
        });

        table.find('tbody').empty().append(rows);
    });

    // ======================
    // DASHBOARD COUNTERS
    // ======================
    $('.counter').each(function () {
        const $this = $(this);
        const target = parseInt($this.data('target'));
        const duration = parseInt($this.data('duration')) || 2000;

        $({ count: 0 }).animate({ count: target }, {
            duration: duration,
            easing: 'swing',
            step: function () { $this.text(Math.floor(this.count)); },
            complete: function () { $this.text(target); }
        });
    });

    // ======================
    // CALENDAR & BOOKING
    // ======================
    $('.calendar-day').on('click', function () {
        $('.calendar-day').removeClass('selected');
        $(this).addClass('selected');
        loadAppointmentsForDate($(this).data('date'));
    });

    $('.time-slot').on('click', function () {
        $('.time-slot').removeClass('selected');
        $(this).addClass('selected');
        $('#AppointmentTime').val($(this).data('time'));
    });

    // ======================
    // PASSWORD STRENGTH METER
    // ======================
    $('#password').on('input', function () {
        const strength = calculatePasswordStrength($(this).val());
        updatePasswordStrengthMeter(strength);
    });

    // ======================
    // SEARCH FUNCTIONALITY
    // ======================
    $('#searchInput').on('input', debounce(function () {
        const searchTerm = $(this).val().toLowerCase();
        $('.searchable-item').each(function () {
            $(this).toggle($(this).text().toLowerCase().includes(searchTerm));
        });
    }, 300));

    // ======================
    // RESPONSIVE MENU
    // ======================
    $('.navbar-toggler').on('click', function () {
        $('.navbar-collapse').toggleClass('show');
    });

    $(document).on('click', function (e) {
        if (!$(e.target).closest('.navbar').length) {
            $('.navbar-collapse').removeClass('show');
        }
    });
});

// ======================
// HELPER FUNCTIONS
// ======================
function validateField(field) {
    const value = field.val().trim();
    const name = field.attr('name');
    field.removeClass('is-invalid is-valid');
    field.next('.invalid-feedback').remove();

    if ((name === 'email' || field.attr('type') === 'email') && !isValidEmail(value)) {
        return showValidationError(field, 'Please enter a valid email');
    }
    if (name === 'password' && value.length < 8) {
        return showValidationError(field, 'Password must be at least 8 characters long');
    }
    if (field.prop('required') && !value) {
        return showValidationError(field, 'This field is required');
    }

    field.addClass('is-valid');
    return true;
}

function isValidEmail(email) {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);
}

function showValidationError(field, message) {
    field.addClass('is-invalid').after('<div class="invalid-feedback">' + message + '</div>');
}

function calculatePasswordStrength(password) {
    let strength = 0;
    if (password.length >= 8) strength++;
    if (/[A-Z]/.test(password)) strength++;
    if (/[0-9]/.test(password)) strength++;
    if (/[^A-Za-z0-9]/.test(password)) strength++;
    return Math.min(strength, 4);
}

function updatePasswordStrengthMeter(strength) {
    const meter = $('#passwordStrengthMeter');
    const text = $('#passwordStrengthText');
    meter.removeClass('bg-danger bg-warning bg-info bg-success').css('width', (strength * 25) + '%');

    const levels = ['Very Weak', 'Weak', 'Fair', 'Good', 'Strong'];
    const colors = ['bg-danger', 'bg-danger', 'bg-warning', 'bg-info', 'bg-success'];
    const texts = ['text-danger', 'text-danger', 'text-warning', 'text-info', 'text-success'];

    meter.addClass(colors[strength]);
    text.text(levels[strength]).removeClass().addClass(texts[strength]);
}

function debounce(func, wait) {
    let timeout;
    return function () {
        clearTimeout(timeout);
        timeout = setTimeout(() => func.apply(this, arguments), wait);
    };
}

// ======================
// APPOINTMENTS AJAX
// ======================
function loadAppointmentsForDate(date) {
    $.ajax({
        url: '/Appointment/GetAppointmentsByDate',
        type: 'GET',
        data: { date: date },
        beforeSend: () => $('#appointmentsContainer').html('<div class="text-center"><div class="spinner-border"></div></div>'),
        success: (data) => $('#appointmentsContainer').html(data),
        error: () => $('#appointmentsContainer').html('<div class="alert alert-danger">Error loading appointments</div>')
    });
}

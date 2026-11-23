/* ElectroScan AI — UI behaviour */
(function () {
  'use strict';

  const $ = (selector, root = document) => root.querySelector(selector);
  const $$ = (selector, root = document) => Array.from(root.querySelectorAll(selector));

  /* ---------------------------------------------------------------- navigation */
  const navToggle = $('[data-nav-toggle]');
  const mobileNav = $('.nav-mobile');
  if (navToggle && mobileNav) {
    navToggle.addEventListener('click', () => {
      mobileNav.classList.toggle('open');
      navToggle.setAttribute('aria-expanded', mobileNav.classList.contains('open') ? 'true' : 'false');
    });
  }

  const sidebar = $('.sidebar');
  const overlay = $('.sidebar-overlay');
  const closeSidebar = () => {
    sidebar && sidebar.classList.remove('open');
    overlay && overlay.classList.remove('show');
  };
  $$('[data-sidebar-toggle]').forEach((btn) => {
    btn.addEventListener('click', () => {
      sidebar && sidebar.classList.toggle('open');
      overlay && overlay.classList.toggle('show');
    });
  });
  overlay && overlay.addEventListener('click', closeSidebar);

  /* -------------------------------------------------------------------- reveals */
  const revealItems = $$('.reveal');
  if (revealItems.length) {
    if ('IntersectionObserver' in window) {
      const observer = new IntersectionObserver((entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            entry.target.classList.add('in');
            observer.unobserve(entry.target);
          }
        });
      }, { threshold: 0.12 });
      revealItems.forEach((item) => observer.observe(item));
    } else {
      revealItems.forEach((item) => item.classList.add('in'));
    }
  }

  /* ------------------------------------------------------------------- counters */
  const animateCount = (el) => {
    if (el.dataset.counted === 'true') return;
    el.dataset.counted = 'true';
    const target = parseFloat(el.dataset.count || '0');
    const decimals = parseInt(el.dataset.decimals || '0', 10);
    const prefix = el.dataset.prefix || '';
    const suffix = el.dataset.suffix || '';
    const duration = 1100;
    const start = performance.now();
    const step = (now) => {
      const progress = Math.min((now - start) / duration, 1);
      const eased = 1 - Math.pow(1 - progress, 3);
      const value = target * eased;
      el.textContent = prefix + value.toLocaleString('en-US', {
        minimumFractionDigits: decimals,
        maximumFractionDigits: decimals
      }) + suffix;
      if (progress < 1) requestAnimationFrame(step);
    };
    requestAnimationFrame(step);
  };

  const counters = $$('[data-count]');
  if (counters.length) {
    if ('IntersectionObserver' in window) {
      const counterObserver = new IntersectionObserver((entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            animateCount(entry.target);
            counterObserver.unobserve(entry.target);
          }
        });
      }, { threshold: 0.4 });
      counters.forEach((el) => counterObserver.observe(el));
    } else {
      counters.forEach(animateCount);
    }
  }

  /* -------------------------------------------------------------- password eye */
  $$('[data-reveal]').forEach((btn) => {
    btn.addEventListener('click', () => {
      const input = btn.parentElement && btn.parentElement.querySelector('input');
      if (!input) return;
      const showing = input.type === 'text';
      input.type = showing ? 'password' : 'text';
      btn.classList.toggle('on', !showing);
      btn.setAttribute('aria-label', showing ? 'Show password' : 'Hide password');
    });
  });

  /* -------------------------------------------------------------------- modals */
  const openModal = (id) => {
    const modal = document.getElementById(id);
    if (!modal) return;
    modal.classList.add('open');
    document.body.style.overflow = 'hidden';
    const focusable = modal.querySelector('input, select, textarea, button');
    focusable && focusable.focus({ preventScroll: true });
  };
  const closeModal = (modal) => {
    if (!modal) return;
    modal.classList.remove('open');
    document.body.style.overflow = '';
  };

  $$('[data-modal-open]').forEach((btn) => {
    btn.addEventListener('click', () => openModal(btn.dataset.modalOpen));
  });
  $$('[data-modal-close]').forEach((btn) => {
    btn.addEventListener('click', () => closeModal(btn.closest('.modal')));
  });
  $$('.modal').forEach((modal) => {
    modal.addEventListener('click', (event) => {
      if (event.target === modal || event.target.classList.contains('modal-backdrop')) closeModal(modal);
    });
  });
  document.addEventListener('keydown', (event) => {
    if (event.key === 'Escape') $$('.modal.open').forEach(closeModal);
  });

  /* -------------------------------------------------------------------- toasts */
  window.toast = (message, type = 'success', title = '') => {
    let stack = $('.toast-stack');
    if (!stack) {
      stack = document.createElement('div');
      stack.className = 'toast-stack';
      document.body.appendChild(stack);
    }
    const el = document.createElement('div');
    el.className = 'toast ' + type;
    el.innerHTML = '<svg><use href="#i-' + (type === 'error' ? 'alert' : 'check') + '"></use></svg>' +
      '<div>' + (title ? '<strong>' + title + '</strong>' : '') + '<span></span></div>' +
      '<button type="button" class="modal-close" aria-label="Dismiss">&times;</button>';
    el.querySelector('span').textContent = message;
    stack.appendChild(el);
    const dismiss = () => {
      el.classList.add('hide');
      setTimeout(() => el.remove(), 260);
    };
    el.querySelector('button').addEventListener('click', dismiss);
    setTimeout(dismiss, 5200);
  };

  $$('.toast').forEach((el) => {
    const dismiss = () => {
      el.classList.add('hide');
      setTimeout(() => el.remove(), 260);
    };
    const btn = el.querySelector('.modal-close');
    btn && btn.addEventListener('click', dismiss);
    setTimeout(dismiss, 6000);
  });

  /* ------------------------------------------------------------- table filtering */
  $$('[data-table-filter]').forEach((input) => {
    input.addEventListener('input', () => {
      const term = input.value.trim().toLowerCase();
      const table = document.querySelector(input.dataset.tableFilter);
      if (!table) return;
      table.querySelectorAll('tbody tr').forEach((row) => {
        row.style.display = row.textContent.toLowerCase().includes(term) ? '' : 'none';
      });
    });
  });

  /* ------------------------------------------------------------------ copy text */
  $$('[data-copy]').forEach((btn) => {
    btn.addEventListener('click', async () => {
      try {
        await navigator.clipboard.writeText(btn.dataset.copy);
        window.toast('Copied to clipboard.');
      } catch (error) {
        window.toast('Copy is not available in this browser.', 'error');
      }
    });
  });

  /* --------------------------------------------------------- form submit feedback */
  $$('form[data-loading]').forEach((form) => {
    form.addEventListener('submit', () => {
      const btn = form.querySelector('button[type="submit"]');
      if (!btn || btn.disabled) return;
      btn.dataset.label = btn.textContent;
      btn.textContent = form.dataset.loading || 'Working…';
      btn.classList.add('is-loading');
      setTimeout(() => {
        btn.disabled = true;
      }, 10);
    });
  });

  /* ------------------------------------------------------- admin user management */
  const userModal = document.getElementById('userModal');
  if (userModal) {
    const form = document.getElementById('userForm');
    const fields = {
      id: document.getElementById('userId'),
      name: document.getElementById('userFullName'),
      email: document.getElementById('userEmail'),
      role: document.getElementById('userRole'),
      status: document.getElementById('userStatus')
    };
    const title = document.getElementById('userModalTitle');

    $$('.js-edit-user').forEach((btn) => {
      btn.addEventListener('click', () => {
        fields.id.value = btn.dataset.id || '';
        fields.name.value = btn.dataset.name || '';
        fields.email.value = btn.dataset.email || '';
        fields.role.value = btn.dataset.role || 'Client';
        fields.status.value = btn.dataset.status || 'Active';
        if (title) title.textContent = 'Edit ' + (btn.dataset.name || 'user');
        openModal('userModal');
      });
    });

    const token = () => {
      const input = document.querySelector('input[name="__RequestVerificationToken"]');
      return input ? input.value : '';
    };

    form && form.addEventListener('submit', async (event) => {
      event.preventDefault();
      const submit = form.querySelector('button[type="submit"]');
      submit && (submit.disabled = true);

      try {
        const response = await fetch('/Dashboard/UpdateUser', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': token()
          },
          body: JSON.stringify({
            id: parseInt(fields.id.value, 10),
            fullName: fields.name.value,
            email: fields.email.value,
            role: fields.role.value,
            status: fields.status.value
          })
        });
        const data = await response.json();
        if (!data.success) throw new Error(data.message || 'Update failed.');
        window.toast(data.message || 'User updated.');
        closeModal(userModal);
        setTimeout(() => window.location.reload(), 500);
      } catch (error) {
        window.toast(error.message || 'Update failed.', 'error');
      } finally {
        submit && (submit.disabled = false);
      }
    });

    $$('.js-delete-user').forEach((btn) => {
      btn.addEventListener('click', async () => {
        const name = btn.dataset.name || 'this user';
        if (!window.confirm('Delete ' + name + '? This cannot be undone.')) return;

        try {
          const body = new URLSearchParams({ id: btn.dataset.id, __RequestVerificationToken: token() });
          const response = await fetch('/Dashboard/DeleteUser', {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: body.toString()
          });
          const data = await response.json();
          if (!data.success) throw new Error(data.message || 'Delete failed.');
          window.toast(data.message || 'User deleted.');
          setTimeout(() => window.location.reload(), 450);
        } catch (error) {
          window.toast(error.message || 'Delete failed.', 'error');
        }
      });
    });
  }

  /* ------------------------------------------------------- live calculator total */
  const calc = document.getElementById('wireCalculator');
  if (calc) {
    const load = calc.querySelector('[name="LoadWatts"]');
    const voltage = calc.querySelector('[name="Voltage"]');
    const phase = calc.querySelector('[name="Phase"]');
    const preview = document.getElementById('currentPreview');

    const update = () => {
      if (!load || !voltage || !preview) return;
      const watts = parseFloat(load.value) || 0;
      let volts = parseFloat(voltage.value) || 230;
      const three = phase && phase.value === 'Three';
      if (three && volts < 300) volts = 400;
      const current = three ? watts / (Math.sqrt(3) * volts) : watts / volts;
      preview.textContent = current > 0 ? current.toFixed(1) + ' A' : '—';
    };

    ['input', 'change'].forEach((evt) => {
      load && load.addEventListener(evt, update);
      voltage && voltage.addEventListener(evt, update);
      phase && phase.addEventListener(evt, update);
    });
    update();
  }

  /* ------------------------------------------------------------------ print page */
  $$('[data-print]').forEach((btn) => btn.addEventListener('click', () => window.print()));
})();

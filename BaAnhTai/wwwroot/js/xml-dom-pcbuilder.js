(function () {
  'use strict';

  /* =========================================================================
     1. HỆ THỐNG CHỦ ĐỀ MÀU SẮC 3D & BẢNG CÀI ĐẶT TỔNG HỢP
     ========================================================================= */
  var THEMES = [
    { id: 'cyber-cyan', label: 'Cyber Cyan', primary: 0x00e5ff, secondary: 0x38bdf8, grid: 0x0ea5e9 },
    { id: 'holo-violet', label: 'Holo Violet', primary: 0xc084fc, secondary: 0x38bdf8, grid: 0x9333ea },
    { id: 'emerald-tech', label: 'Emerald Tech', primary: 0x10b981, secondary: 0x84cc16, grid: 0x059669 }
  ];

  var currentThemeIdx = 0;
  var savedId = '';
  try { savedId = localStorage.getItem('ba_anh_tai_theme') || 'cyber-cyan'; } catch (e) {}
  if (savedId === 'emerald-matrix') savedId = 'emerald-tech';
  for (var ti = 0; ti < THEMES.length; ti++) {
    if (THEMES[ti].id === savedId) { currentThemeIdx = ti; break; }
  }

  function syncSettingsUi() {
    var activeId = THEMES[currentThemeIdx].id;
    var swatches = document.querySelectorAll('[data-set-theme]');
    for (var i = 0; i < swatches.length; i++) {
      swatches[i].classList.toggle('is-active', swatches[i].getAttribute('data-set-theme') === activeId);
    }

    var btnMotion = document.getElementById('toggle-3d-motion');
    if (btnMotion) btnMotion.classList.toggle('is-on', !window.__pause3DMotion);

    var btnSpray = document.getElementById('toggle-cursor-spray');
    if (btnSpray) btnSpray.classList.toggle('is-on', !window.__disableSpray);

    var btnFont = document.getElementById('toggle-font-lg');
    if (btnFont) btnFont.classList.toggle('is-on', document.documentElement.getAttribute('data-font-scale') === 'lg');
  }

  function applyThemeById(themeId, notify) {
    for (var i = 0; i < THEMES.length; i++) {
      if (THEMES[i].id === themeId) {
        currentThemeIdx = i;
        break;
      }
    }
    var th = THEMES[currentThemeIdx];
    document.documentElement.setAttribute('data-tech-theme', th.id);
    try { localStorage.setItem('ba_anh_tai_theme', th.id); } catch (e) {}

    if (window.__setAmbientTechColors) window.__setAmbientTechColors(th);
    syncSettingsUi();
    if (notify) showToast('Đã áp dụng tông màu 3D: ' + th.label);
  }

  function initUnifiedSettings() {
    var openBtn = document.getElementById('btn-open-settings');
    var closeBtn = document.getElementById('btn-close-settings');
    var pop = document.getElementById('global-settings-popover');
    if (!openBtn || !pop) return;

    syncSettingsUi();

    openBtn.addEventListener('click', function (e) {
      e.stopPropagation();
      pop.classList.toggle('is-open');
    });

    if (closeBtn) {
      closeBtn.addEventListener('click', function () {
        pop.classList.remove('is-open');
      });
    }

    document.addEventListener('click', function (e) {
      var sw = e.target.closest('[data-set-theme]');
      if (sw) {
        applyThemeById(sw.getAttribute('data-set-theme'), true);
        return;
      }
      if (pop.classList.contains('is-open') && !pop.contains(e.target) && e.target !== openBtn && !openBtn.contains(e.target)) {
        pop.classList.remove('is-open');
      }
    });

    var btnMotion = document.getElementById('toggle-3d-motion');
    if (btnMotion) {
      btnMotion.addEventListener('click', function () {
        window.__pause3DMotion = !window.__pause3DMotion;
        try { localStorage.setItem('ba_anh_tai_pause_3d', window.__pause3DMotion ? '1' : '0'); } catch (e) {}
        syncSettingsUi();
        showToast(window.__pause3DMotion ? 'Đã tạm dừng chuyển động nền 3D' : 'Đã bật chuyển động nền 3D');
      });
    }

    var btnSpray = document.getElementById('toggle-cursor-spray');
    if (btnSpray) {
      btnSpray.addEventListener('click', function () {
        window.__disableSpray = !window.__disableSpray;
        try { localStorage.setItem('ba_anh_tai_no_spray', window.__disableSpray ? '1' : '0'); } catch (e) {}
        syncSettingsUi();
        showToast(window.__disableSpray ? 'Đã tắt hạt sáng trỏ chuột' : 'Đã bật hạt sáng trỏ chuột');
      });
    }

    var btnFont = document.getElementById('toggle-font-lg');
    if (btnFont) {
      btnFont.addEventListener('click', function () {
        var isLg = document.documentElement.getAttribute('data-font-scale') === 'lg';
        if (isLg) {
          document.documentElement.removeAttribute('data-font-scale');
          try { localStorage.setItem('ba_anh_tai_font_lg', '0'); } catch (e) {}
          showToast('Đã chuyển về cỡ chữ tiêu chuẩn');
        } else {
          document.documentElement.setAttribute('data-font-scale', 'lg');
          try { localStorage.setItem('ba_anh_tai_font_lg', '1'); } catch (e) {}
          showToast('Đã bật chế độ cỡ chữ lớn dễ đọc');
        }
        syncSettingsUi();
      });
    }
  }

  /* =========================================================================
     2. NỀN ĐỘNG 3D CYBER CIRCUIT & PARTICLE XUYÊN SUỐT MỌI TRANG
     ========================================================================= */
  function initGlobal3DBackground() {
    var bgCanvas = document.getElementById('tech-bg-canvas');
    if (!bgCanvas || !window.THREE) return;
    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;

    var renderer = new THREE.WebGLRenderer({
      canvas: bgCanvas,
      alpha: true,
      antialias: false,
      powerPreference: 'high-performance'
    });
    renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 1.25));
    renderer.setSize(window.innerWidth, window.innerHeight, false);

    var scene = new THREE.Scene();
    var camera = new THREE.PerspectiveCamera(52, window.innerWidth / Math.max(window.innerHeight, 1), 1, 2000);
    camera.position.set(0, 55, 310);

    var th = THEMES[currentThemeIdx];
    var targetPrimary = new THREE.Color(th.primary);
    var targetGrid = new THREE.Color(th.grid);
    var livePrimary = targetPrimary.clone();
    var liveGrid = targetGrid.clone();

    window.__setAmbientTechColors = function (newTheme) {
      targetPrimary.setHex(newTheme.primary);
      targetGrid.setHex(newTheme.grid);
    };

    var gridGeo = new THREE.PlaneGeometry(1100, 680, 38, 24);
    gridGeo.rotateX(-Math.PI * 0.47);
    var baseGridPos = gridGeo.attributes.position.array.slice();

    var gridMat = new THREE.MeshBasicMaterial({
      color: liveGrid,
      wireframe: true,
      transparent: true,
      opacity: 0.13,
      depthWrite: false
    });
    var gridMesh = new THREE.Mesh(gridGeo, gridMat);
    gridMesh.position.set(0, -105, -80);
    scene.add(gridMesh);

    var PCOUNT = window.innerWidth < 800 ? 90 : 180;
    var pPos = new Float32Array(PCOUNT * 3);
    var pSeed = new Float32Array(PCOUNT * 3);
    for (var i = 0; i < PCOUNT; i++) {
      pPos[i * 3]     = (Math.random() - 0.5) * 860;
      pPos[i * 3 + 1] = (Math.random() - 0.5) * 480;
      pPos[i * 3 + 2] = (Math.random() - 0.5) * 460;
      pSeed[i * 3]     = Math.random() * Math.PI * 2;
      pSeed[i * 3 + 1] = 0.25 + Math.random() * 0.65;
      pSeed[i * 3 + 2] = 0.5 + Math.random();
    }
    var pGeo = new THREE.BufferGeometry();
    pGeo.setAttribute('position', new THREE.BufferAttribute(pPos, 3));

    var spCanvas = document.createElement('canvas');
    spCanvas.width = spCanvas.height = 32;
    var spCtx = spCanvas.getContext('2d');
    var grad = spCtx.createRadialGradient(16, 16, 0, 16, 16, 16);
    grad.addColorStop(0, 'rgba(255,255,255,1)');
    grad.addColorStop(0.38, 'rgba(255,255,255,0.48)');
    grad.addColorStop(1, 'rgba(255,255,255,0)');
    spCtx.fillStyle = grad;
    spCtx.fillRect(0, 0, 32, 32);
    var spTex = new THREE.CanvasTexture(spCanvas);

    var pMat = new THREE.PointsMaterial({
      color: livePrimary,
      size: 6.5,
      map: spTex,
      transparent: true,
      opacity: 0.65,
      blending: THREE.AdditiveBlending,
      depthWrite: false
    });
    var points = new THREE.Points(pGeo, pMat);
    scene.add(points);

    var ringGeo = new THREE.TorusGeometry(185, 0.7, 8, 72);
    var ringMat = new THREE.MeshBasicMaterial({
      color: livePrimary,
      transparent: true,
      opacity: 0.14,
      depthWrite: false
    });
    var ring1 = new THREE.Mesh(ringGeo, ringMat);
    ring1.position.set(220, 40, -180);
    ring1.rotation.set(0.7, 0.4, 0);
    scene.add(ring1);

    var ring2 = new THREE.Mesh(new THREE.TorusGeometry(135, 0.6, 8, 60), ringMat);
    ring2.position.set(-240, -20, -210);
    ring2.rotation.set(-0.5, 0.8, 0.3);
    scene.add(ring2);

    var mouseX = 0, mouseY = 0, smoothX = 0, smoothY = 0;
    window.addEventListener('pointermove', function (e) {
      if (e.pointerType === 'touch') return;
      mouseX = (e.clientX / Math.max(window.innerWidth, 1)) * 2 - 1;
      mouseY = (e.clientY / Math.max(window.innerHeight, 1)) * 2 - 1;
    }, { passive: true });

    window.addEventListener('resize', function () {
      var w = window.innerWidth, h = Math.max(window.innerHeight, 1);
      renderer.setSize(w, h, false);
      camera.aspect = w / h;
      camera.updateProjectionMatrix();
    });

    var clock = new THREE.Clock();
    var elapsed = 0;

    function animateBg() {
      requestAnimationFrame(animateBg);
      if (document.hidden) return;

      var dt = Math.min(clock.getDelta(), 0.05);
      livePrimary.lerp(targetPrimary, 1 - Math.exp(-dt * 6));
      liveGrid.lerp(targetGrid, 1 - Math.exp(-dt * 6));
      pMat.color.copy(livePrimary);
      ringMat.color.copy(livePrimary);
      gridMat.color.copy(liveGrid);

      if (!window.__pause3DMotion) {
        elapsed += dt;
        smoothX += (mouseX - smoothX) * 0.045;
        smoothY += (mouseY - smoothY) * 0.045;
        camera.position.x = smoothX * 26;
        camera.position.y = 55 - smoothY * 16;
        camera.lookAt(0, 0, -40);

        var arr = gridGeo.attributes.position.array;
        for (var v = 0; v < arr.length; v += 3) {
          var bx = baseGridPos[v], bz = baseGridPos[v + 2];
          arr[v + 1] = baseGridPos[v + 1] + Math.sin(bx * 0.012 + elapsed * 1.15) * 7.5 + Math.cos(bz * 0.016 + elapsed * 0.9) * 5.5;
        }
        gridGeo.attributes.position.needsUpdate = true;

        var pa = pGeo.attributes.position.array;
        for (var p = 0; p < PCOUNT; p++) {
          var o = p * 3;
          pa[o + 1] += dt * 11 * pSeed[o + 1];
          pa[o] += Math.sin(elapsed * 0.7 + pSeed[o]) * 0.14;
          if (pa[o + 1] > 240) pa[o + 1] = -240;
        }
        pGeo.attributes.position.needsUpdate = true;

        ring1.rotation.z += dt * 0.12;
        ring1.rotation.y += dt * 0.07;
        ring2.rotation.z -= dt * 0.10;
        ring2.rotation.x += dt * 0.06;
      }

      renderer.render(scene, camera);
    }

    animateBg();
  }

  /* =========================================================================
     3. TIỆN ÍCH CHUNG: TOAST, ĐĂNG NHẬP APP-STYLE, GIỎ HÀNG & SO SÁNH AJAX
     ========================================================================= */
  function formatVnd(amount) {
    return Number(amount || 0).toLocaleString('vi-VN') + ' ₫';
  }

  function showToast(msg, isError) {
    var box = document.getElementById('sylva-toast');
    if (!box) {
      box = document.createElement('div');
      box.id = 'sylva-toast';
      box.className = 'sylva-toast';
      document.body.appendChild(box);
    }
    box.textContent = msg;
    box.classList.toggle('is-error', !!isError);
    box.classList.add('is-visible');
    clearTimeout(box._timer);
    box._timer = setTimeout(function () {
      box.classList.remove('is-visible');
    }, 3400);
  }

  function openAuthModal(returnUrl, promptMsg) {
    var modal = document.getElementById('global-auth-modal');
    if (promptMsg) showToast(promptMsg);
    if (modal) {
      if (returnUrl) {
        var retInputs = modal.querySelectorAll('[data-auth-return-input]');
        for (var i = 0; i < retInputs.length; i++) retInputs[i].value = returnUrl;
      }
      modal.classList.add('is-open');
      return true;
    }
    window.location.href = '/Account/Login' + (returnUrl ? '?returnUrl=' + encodeURIComponent(returnUrl) : '');
    return false;
  }

  function closeAuthModal() {
    var modal = document.getElementById('global-auth-modal');
    if (modal) modal.classList.remove('is-open');
  }

  function initAuthRbacControls() {
    document.addEventListener('click', function (e) {
      var eyeBtn = e.target.closest('[data-toggle-password]');
      if (eyeBtn) {
        var inputId = eyeBtn.getAttribute('data-toggle-password');
        var inputEl = document.getElementById(inputId);
        if (inputEl) inputEl.type = inputEl.type === 'password' ? 'text' : 'password';
        return;
      }

      var tabBtn = e.target.closest('[data-auth-tab]');
      if (tabBtn) {
        var widget = tabBtn.closest('[data-auth-widget]');
        if (widget) {
          var targetTab = tabBtn.getAttribute('data-auth-tab');
          var topTabs = widget.querySelectorAll('.app-auth-tab[data-auth-tab]');
          var panes = widget.querySelectorAll('[data-auth-pane]');
          for (var i = 0; i < topTabs.length; i++) {
            var tName = topTabs[i].getAttribute('data-auth-tab');
            topTabs[i].classList.toggle('is-active', tName === targetTab || (targetTab === 'forgot' && tName === 'login'));
          }
          for (var j = 0; j < panes.length; j++) {
            panes[j].classList.toggle('is-active', panes[j].getAttribute('data-auth-pane') === targetTab);
          }
        }
        return;
      }

      var fillBtn = e.target.closest('[data-fill-account]');
      if (fillBtn) {
        var parts = (fillBtn.getAttribute('data-fill-account') || '').split('|');
        var form = fillBtn.closest('form');
        if (form && parts.length >= 3) {
          var uIn = form.querySelector('input[name="username"]');
          var pIn = form.querySelector('input[name="password"]');
          var rIn = form.querySelector('input[name="selectedRole"][value="' + parts[2] + '"]');
          if (uIn) uIn.value = parts[0];
          if (pIn) pIn.value = parts[1];
          if (rIn) rIn.checked = true;
          showToast('Đã điền tài khoản mẫu: ' + parts[0] + ' (' + parts[2] + ')');
        }
        return;
      }

      var openTrigger = e.target.closest('[data-open-auth-modal]');
      if (openTrigger && document.getElementById('global-auth-modal')) {
        e.preventDefault();
        openAuthModal(window.location.pathname + window.location.search);
        return;
      }

      if (e.target.closest('[data-close-auth-modal]') || (e.target && e.target.id === 'global-auth-modal')) {
        closeAuthModal();
        return;
      }

      var guardedLink = e.target.closest('a[data-require-login]');
      if (guardedLink && document.body.getAttribute('data-user-role') === 'GUEST') {
        e.preventDefault();
        var ret = guardedLink.getAttribute('data-require-login') || guardedLink.getAttribute('href') || '/';
        openAuthModal(ret, 'Vui lòng đăng nhập để sử dụng tính năng này!');
      }
    });

    document.addEventListener('keydown', function (e) {
      if (e.key === 'Escape') {
        closeAuthModal();
        var pop = document.getElementById('global-settings-popover');
        if (pop) pop.classList.remove('is-open');
      }
    });
  }

  function initAjaxActions() {
    document.addEventListener('submit', function (e) {
      var guardedForm = e.target.closest('form[data-require-login]');
      if (guardedForm && document.body.getAttribute('data-user-role') === 'GUEST') {
        e.preventDefault();
        var ret = guardedForm.getAttribute('data-require-login') || (window.location.pathname + window.location.search);
        openAuthModal(ret, 'Vui lòng đăng nhập để thêm sản phẩm vào giỏ hàng!');
        return;
      }

      var cartForm = e.target.closest('form[data-ajax-cart]');
      if (cartForm) {
        e.preventDefault();
        var fd = new FormData(cartForm);
        fetch(cartForm.action, {
          method: 'POST',
          headers: { 'X-Requested-With': 'XMLHttpRequest', 'Accept': 'application/json' },
          body: fd
        })
          .then(function (r) { return r.json(); })
          .then(function (data) {
            if (data && data.requireLogin) {
              openAuthModal(window.location.pathname + window.location.search, data.message);
            } else if (data && data.ok) {
              var badges = document.querySelectorAll('[data-cart-badge]');
              for (var i = 0; i < badges.length; i++) badges[i].textContent = data.cartCount;
              showToast(data.message);
            } else {
              showToast((data && data.message) || 'Không thể thêm vào giỏ.', true);
            }
          })
          .catch(function () {
            cartForm.removeAttribute('data-ajax-cart');
            cartForm.submit();
          });
        return;
      }

      var cmpForm = e.target.closest('form[data-ajax-compare]');
      if (cmpForm) {
        e.preventDefault();
        var cfd = new FormData(cmpForm);
        fetch(cmpForm.action, {
          method: 'POST',
          headers: { 'X-Requested-With': 'XMLHttpRequest', 'Accept': 'application/json' },
          body: cfd
        })
          .then(function (r) { return r.json(); })
          .then(function (data) {
            if (data && data.ok) {
              var cBadges = document.querySelectorAll('[data-compare-badge]');
              for (var j = 0; j < cBadges.length; j++) cBadges[j].textContent = data.compareCount;
              showToast(data.message, false);
            } else {
              showToast((data && data.message) || 'Chỉ được so sánh các linh kiện cùng loại!', true);
            }
          });
      }
    });

    document.addEventListener('click', function (e) {
      var copyBtn = e.target.closest('[data-copy-voucher]');
      if (copyBtn) {
        var code = copyBtn.getAttribute('data-copy-voucher');
        if (navigator.clipboard && code) navigator.clipboard.writeText(code);
        showToast('Đã sao chép mã: ' + code);
        return;
      }

      var thumbBtn = e.target.closest('[data-gallery-src]');
      if (thumbBtn) {
        var mainImg = document.getElementById('detail-main-photo');
        if (mainImg) {
          mainImg.src = thumbBtn.getAttribute('data-gallery-src');
          var siblings = thumbBtn.parentElement.querySelectorAll('[data-gallery-src]');
          for (var k = 0; k < siblings.length; k++) siblings[k].classList.remove('is-active');
          thumbBtn.classList.add('is-active');
        }
      }
    });
  }

  /* =========================================================================
     4. TÍCH & VUỐT CHỌN SỐ SAO ĐÁNH GIÁ SẢN PHẨM (TRANG CHI TIẾT)
     ========================================================================= */
  function initSwipeStarRating() {
    var track = document.getElementById('star-swipe-track');
    var hiddenIn = document.getElementById('review-star-input');
    var slider = document.getElementById('review-star-slider');
    var labelEl = document.getElementById('review-star-label');
    if (!track || !hiddenIn) return;

    var LABELS = {
      1: '✓ 1 sao — Không hài lòng',
      2: '✓ 2 sao — Cần cải thiện',
      3: '✓ 3 sao — Bình thường',
      4: '✓ 4 sao — Hài lòng',
      5: '✓ 5 sao — Rất hài lòng'
    };

    var starBtns = track.querySelectorAll('[data-star-val]');

    function setStars(val) {
      var n = Math.max(1, Math.min(5, parseInt(val, 10) || 5));
      hiddenIn.value = String(n);
      if (slider) slider.value = String(n);
      if (labelEl) labelEl.textContent = LABELS[n] || (n + ' sao');
      for (var i = 0; i < starBtns.length; i++) {
        var sVal = parseInt(starBtns[i].getAttribute('data-star-val'), 10);
        starBtns[i].classList.toggle('is-lit', sVal <= n);
      }
    }

    function pickFromPointerX(clientX) {
      var rect = track.getBoundingClientRect();
      if (!rect.width) return;
      var ratio = (clientX - rect.left) / rect.width;
      var computed = Math.ceil(ratio * 5);
      setStars(Math.max(1, Math.min(5, computed)));
    }

    var swiping = false;
    track.addEventListener('pointerdown', function (e) {
      swiping = true;
      try { track.setPointerCapture(e.pointerId); } catch (_) {}
      pickFromPointerX(e.clientX);
    });
    track.addEventListener('pointermove', function (e) {
      if (!swiping) return;
      pickFromPointerX(e.clientX);
    });
    track.addEventListener('pointerup', function (e) {
      swiping = false;
      try { track.releasePointerCapture(e.pointerId); } catch (_) {}
    });

    for (var i = 0; i < starBtns.length; i++) {
      starBtns[i].addEventListener('click', function () {
        setStars(this.getAttribute('data-star-val'));
      });
    }

    if (slider) {
      slider.addEventListener('input', function () {
        setStars(slider.value);
      });
    }
  }

  /* =========================================================================
     5. FLOATING DRAGGABLE AI CHATBOX (ROBOT LOGO MỚI + KÉO THẢ)
     ========================================================================= */
  function initDraggableAiChat() {
    var fab = document.getElementById('ai-chat-fab');
    var panel = document.getElementById('ai-chat-panel');
    var dragHeader = document.getElementById('ai-chat-drag-header');
    var closeBtn = document.getElementById('ai-chat-close');
    var chatForm = document.getElementById('ai-chat-form');
    var chatInput = document.getElementById('ai-chat-input');
    var chatMessages = document.getElementById('ai-chat-messages');
    if (!fab || !panel) return;

    function makeDraggable(handleEl, targetEl, onClickOnly) {
      var dragging = false, moved = false;
      var startX = 0, startY = 0, origLeft = 0, origTop = 0;

      handleEl.addEventListener('pointerdown', function (e) {
        if (e.button && e.button !== 0) return;
        if (e.target.closest('button') && handleEl !== targetEl) return;
        dragging = true;
        moved = false;
        var rect = targetEl.getBoundingClientRect();
        startX = e.clientX;
        startY = e.clientY;
        origLeft = rect.left;
        origTop = rect.top;
        handleEl.setPointerCapture(e.pointerId);
      });

      handleEl.addEventListener('pointermove', function (e) {
        if (!dragging) return;
        var dx = e.clientX - startX;
        var dy = e.clientY - startY;
        if (Math.abs(dx) > 5 || Math.abs(dy) > 5) moved = true;
        if (!moved) return;

        var maxL = window.innerWidth - targetEl.offsetWidth - 8;
        var maxT = window.innerHeight - targetEl.offsetHeight - 8;
        var nextL = Math.max(8, Math.min(maxL, origLeft + dx));
        var nextT = Math.max(8, Math.min(maxT, origTop + dy));
        targetEl.style.left = nextL + 'px';
        targetEl.style.top = nextT + 'px';
        targetEl.style.right = 'auto';
        targetEl.style.bottom = 'auto';
      });

      handleEl.addEventListener('pointerup', function (e) {
        if (!dragging) return;
        dragging = false;
        try { handleEl.releasePointerCapture(e.pointerId); } catch (_) {}
        if (!moved && onClickOnly) onClickOnly();
      });
    }

    var assistDock = document.getElementById('floating-assist-dock') || fab;

    makeDraggable(fab, assistDock, function () {
      var openNow = panel.classList.toggle('is-open');
      fab.classList.toggle('is-open', openNow);
      if (openNow && chatInput) chatInput.focus();
    });

    if (dragHeader) makeDraggable(dragHeader, panel, null);

    if (closeBtn) {
      closeBtn.addEventListener('click', function () {
        panel.classList.remove('is-open');
        fab.classList.remove('is-open');
      });
    }

    function appendMessage(text, isUser, suggestedCodes) {
      if (!chatMessages) return;
      var div = document.createElement('div');
      div.className = 'ai-msg ' + (isUser ? 'ai-msg--user' : 'ai-msg--bot');
      div.style.whiteSpace = 'pre-line';
      div.textContent = text;

      if (!isUser && suggestedCodes && suggestedCodes.length > 0) {
        var btnWrap = document.createElement('div');
        btnWrap.style.marginTop = '10px';
        var buildLink = document.createElement('a');
        buildLink.href = '/Builder?codes=' + encodeURIComponent(suggestedCodes.join(','));
        buildLink.className = 'btn-pill btn-pill--primary btn-pill--sm';
        buildLink.style.textDecoration = 'none';
        buildLink.textContent = 'Đưa cấu hình sang trang Build PC →';
        if (document.body.getAttribute('data-user-role') === 'GUEST') {
          buildLink.setAttribute('data-require-login', buildLink.href);
        }
        btnWrap.appendChild(buildLink);
        div.appendChild(btnWrap);
      }

      chatMessages.appendChild(div);
      chatMessages.scrollTop = chatMessages.scrollHeight;
    }

    function sendPrompt(promptText) {
      var msg = (promptText || '').trim();
      if (!msg) return;
      appendMessage(msg, true);
      if (chatInput) chatInput.value = '';

      var loadingEl = document.createElement('div');
      loadingEl.className = 'ai-msg ai-msg--bot';
      loadingEl.textContent = 'Đang kiểm tra kho linh kiện phù hợp...';
      chatMessages.appendChild(loadingEl);
      chatMessages.scrollTop = chatMessages.scrollHeight;

      fetch('/api/ai/chat', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', 'Accept': 'application/json' },
        body: JSON.stringify({ message: msg })
      })
        .then(function (r) { return r.json(); })
        .then(function (data) {
          if (loadingEl.parentNode) loadingEl.parentNode.removeChild(loadingEl);
          appendMessage((data && data.reply) || 'Hiện chưa thể kết nối trợ lý AI.', false, data && data.suggestedCodes);
        })
        .catch(function () {
          if (loadingEl.parentNode) loadingEl.parentNode.removeChild(loadingEl);
          appendMessage('Không thể kết nối máy chủ AI. Vui lòng thử lại!', false);
        });
    }

    if (chatForm) {
      chatForm.addEventListener('submit', function (e) {
        e.preventDefault();
        sendPrompt(chatInput ? chatInput.value : '');
      });
    }

    document.addEventListener('click', function (e) {
      var chip = e.target.closest('[data-ai-prompt]');
      if (chip) {
        panel.classList.add('is-open');
        sendPrompt(chip.getAttribute('data-ai-prompt'));
      }
    });
  }

  /* =========================================================================
     6. TRANG BUILD PC: MẶC ĐỊNH ĐỂ TRỐNG + ẨN LINH KIỆN KHÔNG TƯƠNG THÍCH
     ========================================================================= */
  function initPcBuilderPage() {
    var builderRoot = document.getElementById('xml-pc-builder-slots');
    if (!builderRoot) return;

    var partsByCode = {};
    var partsByCategory = {};
    var upgradeState = { active: false, existingSocket: '', existingPsuW: 0 };

    function getChildText(parentEl, tagName) {
      var nodes = parentEl.getElementsByTagName(tagName);
      return (nodes && nodes.length > 0 && nodes[0].textContent) ? nodes[0].textContent.trim() : '';
    }

    // Trích xuất thông số kỹ thuật để lọc ẩn/hiện tương thích tự động
    function parsePartHardwareMeta(item) {
      var s = item.thongSo || '';
      var sock = '';
      if (/LGA\s*1851/i.test(s)) sock = 'LGA1851';
      else if (/LGA\s*1700/i.test(s)) sock = 'LGA1700';
      else if (/Socket\s*AM5|\bAM5\b/i.test(s)) sock = 'AM5';
      else if (/Socket\s*AM4|\bAM4\b/i.test(s)) sock = 'AM4';

      var ramTypes = [];
      if (/DDR4\/DDR5/i.test(s)) ramTypes = ['DDR4', 'DDR5'];
      else {
        if (/DDR5/i.test(s)) ramTypes.push('DDR5');
        if (/DDR4/i.test(s)) ramTypes.push('DDR4');
      }
      if (ramTypes.length === 0) {
        if (sock === 'AM5' || sock === 'LGA1851') ramTypes = ['DDR5'];
        else if (sock === 'AM4') ramTypes = ['DDR4'];
      }

      var formFactor = /Micro-ATX/i.test(s) && !/ATX\s*\/\s*Micro-ATX/i.test(s) ? 'Micro-ATX' : 'ATX';
      var caseOnlyMicroAtx = /Chỉ hỗ trợ Micro-ATX/i.test(s);

      var mTdp = /TDP\s*(\d+)\s*W/i.exec(s);
      var tdp = mTdp ? parseInt(mTdp[1], 10) : 0;

      var mPsu = /Công suất\s*(\d+)\s*W/i.exec(s);
      var psuWatts = mPsu ? parseInt(mPsu[1], 10) : 0;

      var mRecPsu = /Nguồn đề xuất\s*(\d+)\s*W/i.exec(s);
      var recPsuWatts = mRecPsu ? parseInt(mRecPsu[1], 10) : 0;

      var mGpuLen = /Dài\s*(\d+)\s*mm/i.exec(s);
      var gpuLengthMm = mGpuLen ? parseInt(mGpuLen[1], 10) : 0;

      var mCaseGpu = /VGA tối đa\s*(\d+)\s*mm/i.exec(s);
      var caseMaxGpuMm = mCaseGpu ? parseInt(mCaseGpu[1], 10) : 999;

      var mRad = /Rad\s*(\d+)\s*mm/i.exec(s);
      var radMm = mRad ? parseInt(mRad[1], 10) : 0;

      var mCoolMax = /Giải nhiệt tối đa\s*(\d+)\s*W/i.exec(s);
      var coolerMaxTdp = mCoolMax ? parseInt(mCoolMax[1], 10) : 250;

      return {
        socket: sock,
        ramTypes: ramTypes,
        formFactor: formFactor,
        caseOnlyMicroAtx: caseOnlyMicroAtx,
        tdp: tdp,
        psuWatts: psuWatts,
        recPsuWatts: recPsuWatts,
        gpuLengthMm: gpuLengthMm,
        caseMaxGpuMm: caseMaxGpuMm,
        radMm: radMm,
        coolerMaxTdp: coolerMaxTdp
      };
    }

    function estimatePartWattage(item) {
      if (!item) return 0;
      if (item.meta && item.meta.tdp > 0) return item.meta.tdp;
      if (item.loai === 'CPU') return 120;
      if (item.loai === 'VGA') return item.gia > 28000000 ? 320 : 220;
      if (item.loai === 'Mainboard') return 50;
      if (item.loai === 'RAM') return 15;
      if (item.loai === 'SSD') return 10;
      if (item.loai === 'Cooler') return 15;
      if (item.loai === 'Case') return 18;
      return 0;
    }

    var categories = [
      { code: 'CPU', label: 'Bộ vi xử lý (CPU)' },
      { code: 'Mainboard', label: 'Bo mạch chủ (Mainboard)' },
      { code: 'VGA', label: 'Card màn hình (VGA)' },
      { code: 'RAM', label: 'Bộ nhớ trong (RAM)' },
      { code: 'SSD', label: 'Ổ cứng lưu trữ (SSD)' },
      { code: 'PSU', label: 'Nguồn máy tính (PSU)' },
      { code: 'Case', label: 'Vỏ thùng máy (Case)' },
      { code: 'Cooler', label: 'Tản nhiệt CPU (Cooler)' }
    ];

    function computeTradeInCredit() {
      var sel = document.getElementById('tradein-old-part');
      if (!sel) return 0;
      var base = parseFloat(sel.value) || 0;
      if (base <= 0) return 0;
      var mult = 1.0;
      var bBox = document.getElementById('tradein-box');
      var bWar = document.getElementById('tradein-warranty');
      var bMint = document.getElementById('tradein-mint');
      if (bBox && bBox.checked) mult += 0.10;
      if (bWar && bWar.checked) mult += 0.15;
      if (bMint && bMint.checked) mult += 0.10;
      return Math.round((base * mult) / 10000) * 10000;
    }

    function getCurrentSelectionMap() {
      var map = {};
      var selects = builderRoot.querySelectorAll('select[data-cat]');
      for (var i = 0; i < selects.length; i++) {
        var cat = selects[i].dataset.cat;
        var val = selects[i].value;
        map[cat] = (!selects[i].disabled && val && partsByCode[val]) ? partsByCode[val] : null;
      }
      return map;
    }

    // Kiểm tra một ứng viên `cand` có tương thích với các linh kiện đang chọn ở các ô KHÁC hay không
    function isCandidateCompatible(cand, selMap) {
      var cpu = selMap['CPU'];
      var main = selMap['Mainboard'];
      var ram = selMap['RAM'];
      var vga = selMap['VGA'];
      var psu = selMap['PSU'];
      var pcCase = selMap['Case'];
      var cooler = selMap['Cooler'];

      var lockedSock = (upgradeState.active && upgradeState.existingSocket) ? upgradeState.existingSocket : '';
      var lockedPsuW = (upgradeState.active && upgradeState.existingPsuW > 0) ? upgradeState.existingPsuW : 0;

      if (cand.loai === 'CPU') {
        if (lockedSock && cand.meta.socket !== lockedSock) return false;
        if (main && main.meta.socket && cand.meta.socket !== main.meta.socket) return false;
        if (ram && ram.meta.ramTypes.length > 0 && cand.meta.ramTypes.length > 0) {
          if (cand.meta.ramTypes.indexOf(ram.meta.ramTypes[0]) === -1) return false;
        }
        if (cooler && cand.meta.tdp > cooler.meta.coolerMaxTdp) return false;
      }

      if (cand.loai === 'Mainboard') {
        if (cpu && cpu.meta.socket && cand.meta.socket !== cpu.meta.socket) return false;
        if (ram && ram.meta.ramTypes.length > 0 && cand.meta.ramTypes.length > 0) {
          if (cand.meta.ramTypes.indexOf(ram.meta.ramTypes[0]) === -1) return false;
        }
        if (pcCase && pcCase.meta.caseOnlyMicroAtx && cand.meta.formFactor === 'ATX') return false;
      }

      if (cand.loai === 'RAM') {
        if (lockedSock === 'AM5' || lockedSock === 'LGA1851') {
          if (cand.meta.ramTypes.indexOf('DDR5') === -1) return false;
        }
        if (lockedSock === 'AM4') {
          if (cand.meta.ramTypes.indexOf('DDR4') === -1) return false;
        }
        if (main && main.meta.ramTypes.length > 0) {
          if (cand.meta.ramTypes.indexOf(main.meta.ramTypes[0]) === -1) return false;
        } else if (cpu && cpu.meta.ramTypes.length === 1) {
          if (cand.meta.ramTypes.indexOf(cpu.meta.ramTypes[0]) === -1) return false;
        }
      }

      if (cand.loai === 'VGA') {
        if (pcCase && cand.meta.gpuLengthMm > pcCase.meta.caseMaxGpuMm) return false;
        var activePsuLimit = lockedPsuW > 0 ? lockedPsuW : (psu ? psu.meta.psuWatts : 0);
        if (activePsuLimit > 0 && cand.meta.recPsuWatts > activePsuLimit) return false;
      }

      if (cand.loai === 'PSU') {
        var estLoad = 50 +
          (cpu ? estimatePartWattage(cpu) : 0) +
          (vga ? estimatePartWattage(vga) : 0) +
          (main ? 50 : 0) + (ram ? 15 : 0) + (cooler ? 15 : 0);
        var minReq = Math.max(vga ? vga.meta.recPsuWatts : 0, (cpu || vga) ? (estLoad + 100) : 0);
        if (minReq > 0 && cand.meta.psuWatts < minReq) return false;
      }

      if (cand.loai === 'Case') {
        if (main && main.meta.formFactor === 'ATX' && cand.meta.caseOnlyMicroAtx) return false;
        if (vga && vga.meta.gpuLengthMm > cand.meta.caseMaxGpuMm) return false;
        if (cooler && cooler.meta.radMm > 0 && cand.meta.radMm > 0 && cooler.meta.radMm > cand.meta.radMm) return false;
      }

      if (cand.loai === 'Cooler') {
        if (cpu && cpu.meta.tdp > cand.meta.coolerMaxTdp) return false;
        if (pcCase && pcCase.meta.radMm > 0 && cand.meta.radMm > pcCase.meta.radMm) return false;
      }

      return true;
    }

    // Dựng lại các <option> của từng ô: chỉ hiện linh kiện phù hợp, ẩn linh kiện xung đột!
    function refreshCompatibleDropdowns() {
      var selMap = getCurrentSelectionMap();

      categories.forEach(function (cat, idx) {
        var select = document.getElementById('slot-' + cat.code);
        var countSpan = document.getElementById('compat-count-' + cat.code);
        if (!select) return;

        var currentVal = select.value;
        var allOpts = partsByCategory[cat.code] || [];
        var compatList = allOpts.filter(function (item) {
          return isCandidateCompatible(item, selMap);
        });

        select.innerHTML = '';
        var emptyOpt = document.createElement('option');
        emptyOpt.value = '';
        emptyOpt.textContent = '-- Bấm chọn ' + cat.label + ' --';
        select.appendChild(emptyOpt);

        var stillValid = false;
        compatList.forEach(function (item) {
          var opt = document.createElement('option');
          opt.value = item.maLk;
          opt.textContent = item.tenLk + ' — ' + formatVnd(item.gia) + (item.soLuongTon <= 0 ? ' [Hết hàng]' : '');
          if (currentVal && item.maLk === currentVal) {
            opt.selected = true;
            stillValid = true;
          }
          select.appendChild(opt);
        });

        if (currentVal && !stillValid) {
          select.value = '';
          selMap[cat.code] = null;
        }

        if (countSpan) {
          countSpan.textContent = select.disabled
            ? 'Đang giữ đồ cũ'
            : (compatList.length + '/' + allOpts.length + ' món phù hợp');
        }
      });
    }

    function getSelectedCodes() {
      var codes = [];
      var selects = builderRoot.querySelectorAll('select[data-cat]');
      for (var i = 0; i < selects.length; i++) {
        if (selects[i].value && !selects[i].disabled) codes.push(selects[i].value);
      }
      return codes;
    }

    function clearAllSlots(notify) {
      upgradeState = { active: false, existingSocket: '', existingPsuW: 0 };
      var upgPanel = document.getElementById('pc-upgrade-panel');
      if (upgPanel) upgPanel.style.display = 'none';

      var tradeSel = document.getElementById('tradein-old-part');
      if (tradeSel) tradeSel.value = '0';

      var selects = builderRoot.querySelectorAll('select[data-cat]');
      for (var i = 0; i < selects.length; i++) {
        selects[i].disabled = false;
        selects[i].value = '';
      }
      recomputeBuild();
      if (notify) showToast('Đã xóa trống toàn bộ cấu hình để bạn chọn lại từ đầu!');
    }

    function applyCodesToSlots(codeList) {
      upgradeState = { active: false, existingSocket: '', existingPsuW: 0 };
      var selects = builderRoot.querySelectorAll('select[data-cat]');
      for (var s = 0; s < selects.length; s++) {
        selects[s].disabled = false;
        selects[s].value = '';
      }
      refreshCompatibleDropdowns();

      (codeList || []).forEach(function (c) {
        var item = partsByCode[(c || '').trim().toUpperCase()];
        if (!item) return;
        var sel = document.getElementById('slot-' + item.loai);
        if (sel) {
          refreshCompatibleDropdowns();
          sel.value = item.maLk;
        }
      });
      recomputeBuild();
    }

    function recomputeBuild() {
      refreshCompatibleDropdowns();

      var selects = builderRoot.querySelectorAll('select[data-cat]');
      var total = 0, count = 0, estWatts = 0;
      var cpuItem = null, mainItem = null, psuItem = null, vgaItem = null;
      var outOfStockNames = [];
      var summaryList = document.getElementById('builder-summary-items');
      if (summaryList) summaryList.innerHTML = '';

      for (var i = 0; i < selects.length; i++) {
        var sel = selects[i];
        var cat = sel.dataset.cat;
        var code = sel.value;
        var hintEl = document.getElementById('spec-' + cat);
        var imgEl = document.getElementById('bimg-' + cat);

        if (sel.disabled) {
          if (hintEl) hintEl.innerHTML = '<strong style="color:#4ade80;">✓ Giữ lại linh kiện đang có sẵn tại nhà (0 ₫)</strong>';
          if (imgEl) imgEl.style.opacity = '0.35';
          continue;
        }

        if (code && partsByCode[code]) {
          var p = partsByCode[code];
          total += p.gia;
          count++;
          estWatts += estimatePartWattage(p);
          if (cat === 'CPU') cpuItem = p;
          if (cat === 'Mainboard') mainItem = p;
          if (cat === 'PSU') psuItem = p;
          if (cat === 'VGA') vgaItem = p;
          if (p.soLuongTon <= 0) outOfStockNames.push(p.tenLk);

          if (hintEl) {
            hintEl.innerHTML = p.soLuongTon <= 0
              ? '<strong style="color:#f87171;">⚠ Vừa hết hàng trong kho</strong> · ' + p.thongSo
              : (p.hangSx + ' · ' + p.thongSo + ' · Sẵn kho: ' + p.soLuongTon);
          }
          if (imgEl) { imgEl.src = p.hinhAnh; imgEl.style.opacity = '1'; }

          if (summaryList) {
            var li = document.createElement('div');
            li.className = 'builder-mini-item';
            li.innerHTML = '<span><strong>' + p.loai + ':</strong> ' + p.tenLk + '</span><span style="white-space:nowrap;">' + formatVnd(p.gia) + '</span>';
            summaryList.appendChild(li);
          }
        } else {
          if (hintEl) hintEl.textContent = 'Đang để trống — bấm vào ô trên để chọn linh kiện phù hợp';
          if (imgEl) imgEl.style.opacity = '0.22';
        }
      }

      if (count > 0) estWatts += 45;

      var compatEl = document.getElementById('builder-compat-badge');
      if (compatEl) {
        if (outOfStockNames.length > 0) {
          compatEl.className = 'compat-badge is-warn';
          compatEl.textContent = 'Lưu ý: ' + outOfStockNames.join(', ') + ' hiện vừa hết hàng, bạn hãy đổi sang mã tương đương nhé!';
        } else if (count === 0) {
          compatEl.className = 'compat-badge';
          compatEl.textContent = 'Các ô đang để trống. Khi bạn chọn 1 linh kiện, hệ thống sẽ tự ẩn các món không khớp ở các ô còn lại!';
        } else {
          var activeSock = (cpuItem && cpuItem.meta.socket) || (mainItem && mainItem.meta.socket) || upgradeState.existingSocket || '';
          compatEl.className = 'compat-badge is-ok';
          compatEl.textContent = '✓ Đã lọc đồng bộ 100%: ' + count + ' linh kiện đang chọn lắp vừa khít' + (activeSock ? (' (Chuẩn ' + activeSock + ')') : '') + '!';
        }
      }

      var wattEl = document.getElementById('builder-wattage-text');
      var wattBar = document.getElementById('builder-wattage-bar');
      var psuCap = (upgradeState.active && upgradeState.existingPsuW > 0)
        ? upgradeState.existingPsuW
        : (psuItem ? psuItem.meta.psuWatts : Math.max(650, vgaItem ? vgaItem.meta.recPsuWatts : 650));

      if (wattEl) {
        if (count === 0) {
          wattEl.textContent = '0W';
        } else {
          wattEl.textContent = estWatts + 'W / ' + (
            psuItem ? ('Nguồn ' + psuItem.meta.psuWatts + 'W') :
            ((upgradeState.active && upgradeState.existingPsuW > 0) ? ('Nguồn cũ ' + upgradeState.existingPsuW + 'W') : ('Đề xuất nguồn >= ' + (Math.ceil((estWatts + 120) / 50) * 50) + 'W'))
          );
        }
      }
      if (wattBar) wattBar.style.width = count === 0 ? '0%' : (Math.min(100, Math.round((estWatts / Math.max(psuCap, 1)) * 100)) + '%');

      var credit = count > 0 ? computeTradeInCredit() : 0;
      var creditBadge = document.getElementById('tradein-credit-badge');
      if (creditBadge) creditBadge.textContent = '-' + formatVnd(credit);

      var finalPay = Math.max(0, total - credit);
      var rawEl = document.getElementById('builder-raw-price');
      var totalEl = document.getElementById('builder-total-price');
      var countEl = document.getElementById('builder-part-count');
      var checkoutBtn = document.getElementById('btn-builder-checkout');

      if (rawEl) rawEl.textContent = 'Tạm tính: ' + formatVnd(total);
      if (totalEl) totalEl.textContent = formatVnd(finalPay);
      if (countEl) countEl.textContent = count + ' / 8 linh kiện đã chọn';
      if (checkoutBtn) {
        checkoutBtn.disabled = count === 0;
        checkoutBtn.textContent = count === 0
          ? 'Chọn Linh Kiện Để Thêm Vào Giỏ'
          : ('Thêm ' + count + ' Linh Kiện Vào Giỏ & Đặt Mua');
      }
    }

    // Tải 37 linh kiện từ kho XML
    var xhr = new XMLHttpRequest();
    xhr.open('GET', '/xml/linh-kien.xml', true);
    xhr.onreadystatechange = function () {
      if (xhr.readyState !== 4 || xhr.status < 200 || xhr.status >= 300) return;

      var xmlDoc = new DOMParser().parseFromString(xhr.responseText, 'application/xml');
      var items = xmlDoc.getElementsByTagName('LinhKien');

      for (var i = 0; i < items.length; i++) {
        var el = items[i];
        var item = {
          maLk: (el.getAttribute('MaLK') || '').toUpperCase(),
          loai: el.getAttribute('Loai') || '',
          tenLk: getChildText(el, 'TenLK'),
          hangSx: getChildText(el, 'HangSX'),
          gia: parseFloat(getChildText(el, 'Gia')) || 0,
          soLuongTon: parseInt(getChildText(el, 'SoLuongTon'), 10) || 0,
          baoHanh: getChildText(el, 'BaoHanh'),
          thongSo: getChildText(el, 'ThongSo'),
          hinhAnh: getChildText(el, 'HinhAnh')
        };
        item.meta = parsePartHardwareMeta(item);
        partsByCode[item.maLk] = item;
        if (!partsByCategory[item.loai]) partsByCategory[item.loai] = [];
        partsByCategory[item.loai].push(item);
      }

      var params = new URLSearchParams(window.location.search);
      var preselectSingle = params.get('add');
      var preselectCodes = params.get('codes');

      builderRoot.innerHTML = '';
      categories.forEach(function (cat, idx) {
        var options = partsByCategory[cat.code] || [];
        var card = document.createElement('div');
        card.className = 'builder-row-card';

        var thumb = document.createElement('img');
        thumb.className = 'builder-row-card__img';
        thumb.id = 'bimg-' + cat.code;
        thumb.alt = cat.label;
        thumb.src = options.length > 0 ? options[0].hinhAnh : '/images/real-parts/cpu-intel.jpg';
        thumb.style.opacity = '0.22';

        var mid = document.createElement('div');
        mid.className = 'builder-row-card__content';

        var label = document.createElement('label');
        label.className = 'builder-slot__label';
        label.setAttribute('for', 'slot-' + cat.code);
        label.style.justifyContent = 'space-between';
        label.innerHTML =
          '<span style="display:inline-flex;align-items:center;gap:8px;"><span class="builder-slot__index">0' + (idx + 1) + '</span> ' + cat.label + '</span>' +
          '<span id="compat-count-' + cat.code + '" style="font-size:11.5px;color:var(--ink-faint);text-transform:none;font-weight:500;"></span>';

        var select = document.createElement('select');
        select.className = 'builder-slot__select';
        select.id = 'slot-' + cat.code;
        select.name = 'maLks';
        select.dataset.cat = cat.code;

        var specHint = document.createElement('div');
        specHint.className = 'builder-slot__spec';
        specHint.id = 'spec-' + cat.code;

        select.addEventListener('change', recomputeBuild);

        mid.appendChild(label);
        mid.appendChild(select);
        mid.appendChild(specHint);

        card.appendChild(thumb);
        card.appendChild(mid);
        builderRoot.appendChild(card);
      });

      // MẶC ĐỊNH ĐỂ TRỐNG 100% CÁC Ô (chỉ điền nếu chuyển sang từ nút AI / ?add=...)
      if (preselectCodes) {
        applyCodesToSlots(preselectCodes.split(','));
        showToast('Đã điền cấu hình gợi ý vào các ô tương ứng!');
      } else if (preselectSingle) {
        applyCodesToSlots([preselectSingle]);
      } else {
        clearAllSlots(false);
      }
    };
    xhr.send();

    // Nút Preset gợi ý nhanh & Nút Xóa tất cả
    document.addEventListener('click', function (e) {
      if (e.target.closest('[data-clear-all-slots]')) {
        clearAllSlots(true);
        return;
      }

      var presetBtn = e.target.closest('[data-preset-build]');
      if (!presetBtn) return;
      var pType = presetBtn.getAttribute('data-preset-build');
      if (pType === 'budget') {
        applyCodesToSlots(['LK016', 'LK021', 'LK025', 'LK028', 'LK030', 'LK033', 'LK035', 'LK037']);
        showToast('Đã điền gợi ý PC Phổ thông ~17 Triệu (i5-12400F + B760M DDR4 + RTX 4060)');
      } else if (pType === 'gaming') {
        applyCodesToSlots(['LK002', 'LK006', 'LK004', 'LK007', 'LK029', 'LK031', 'LK011', 'LK012']);
        showToast('Đã điền gợi ý PC Gaming 2K (Ryzen 7 9800X3D + B650 + RTX 4070 Ti SUPER)');
      } else {
        applyCodesToSlots(['LK013', 'LK005', 'LK023', 'LK008', 'LK009', 'LK010', 'LK034', 'LK036']);
        showToast('Đã điền gợi ý Đồ họa 4K Flagship (Core Ultra 9 285K + Z890 + RTX 4090)');
      }
    });

    ['tradein-old-part', 'tradein-box', 'tradein-warranty', 'tradein-mint'].forEach(function (id) {
      var el = document.getElementById(id);
      if (el) el.addEventListener('change', recomputeBuild);
    });

    var exportBtn = document.getElementById('btn-export-build-xml');
    if (exportBtn) {
      exportBtn.addEventListener('click', function () {
        var codes = getSelectedCodes();
        if (codes.length === 0) {
          showToast('Bạn hãy chọn ít nhất 1 linh kiện trước khi lưu cấu hình về máy nhé!', true);
          return;
        }
        var form = document.createElement('form');
        form.method = 'POST';
        form.action = '/Builder/ExportXml';
        var input = document.createElement('input');
        input.type = 'hidden';
        input.name = 'codes';
        input.value = codes.join(',');
        form.appendChild(input);
        document.body.appendChild(form);
        form.submit();
        document.body.removeChild(form);
        showToast('Đang lưu file cấu hình về máy của bạn!');
      });
    }

    var dropzone = document.getElementById('builder-xml-dropzone');
    var fileInput = document.getElementById('builder-xml-file');
    var statusBox = document.getElementById('builder-xml-status');

    function uploadBuildXmlFile(file) {
      if (!file) return;
      var fd = new FormData();
      fd.append('xmlFile', file);
      fetch('/Builder/ImportXml', { method: 'POST', body: fd })
        .then(function (r) { return r.json(); })
        .then(function (data) {
          if (!statusBox) return;
          statusBox.style.display = 'block';
          if (!data || !data.ok) {
            statusBox.className = 'alert-banner alert-banner--err';
            statusBox.textContent = 'Tệp cấu hình không đúng định dạng của cửa hàng. Vui lòng chọn đúng file cấu hình đã lưu!';
            showToast('Không thể đọc tệp cấu hình này!', true);
            return;
          }

          var codes = (data.items || []).map(function (x) { return x.maLk; });
          applyCodesToSlots(codes);

          var hasWarn = data.warnings && data.warnings.length > 0;
          statusBox.className = 'alert-banner ' + (hasWarn ? 'alert-banner--err' : 'alert-banner--ok');
          statusBox.innerHTML = '<strong>✓ Đã mở lại cấu hình (' + codes.length + ' linh kiện) theo giá mới nhất tại cửa hàng!</strong>' +
            (hasWarn ? ('<br/>' + data.warnings.join('<br/>')) : '');
          showToast('Đã nạp lại cấu hình đã lưu thành công!');
        })
        .catch(function () {
          showToast('Không thể đọc tệp cấu hình.', true);
        });
    }

    if (dropzone && fileInput) {
      dropzone.addEventListener('click', function () { fileInput.click(); });
      fileInput.addEventListener('change', function () {
        if (fileInput.files && fileInput.files[0]) uploadBuildXmlFile(fileInput.files[0]);
        fileInput.value = '';
      });
      dropzone.addEventListener('dragover', function (e) {
        e.preventDefault();
        dropzone.classList.add('is-dragover');
      });
      dropzone.addEventListener('dragleave', function () {
        dropzone.classList.remove('is-dragover');
      });
      dropzone.addEventListener('drop', function (e) {
        e.preventDefault();
        dropzone.classList.remove('is-dragover');
        if (e.dataTransfer && e.dataTransfer.files && e.dataTransfer.files[0]) {
          uploadBuildXmlFile(e.dataTransfer.files[0]);
        }
      });
    }

    // Chế độ Nâng cấp máy cũ
    var toggleUpgBtn = document.getElementById('btn-toggle-upgrade-mode');
    var clearUpgBtn = document.getElementById('btn-clear-upgrade-mode');
    var applyUpgBtn = document.getElementById('btn-apply-upgrade-advisor');
    var upgPanel = document.getElementById('pc-upgrade-panel');

    if (toggleUpgBtn && upgPanel) {
      toggleUpgBtn.addEventListener('click', function () {
        upgPanel.style.display = upgPanel.style.display === 'none' ? 'block' : 'none';
      });
    }

    if (clearUpgBtn) {
      clearUpgBtn.addEventListener('click', function () {
        clearAllSlots(true);
      });
    }

    if (applyUpgBtn) {
      applyUpgBtn.addEventListener('click', function () {
        var sock = document.getElementById('upg-existing-socket').value;
        var psuW = parseInt(document.getElementById('upg-existing-psu').value, 10) || 0;
        upgradeState = { active: true, existingSocket: sock, existingPsuW: psuW };

        var selects = builderRoot.querySelectorAll('select[data-cat]');
        for (var i = 0; i < selects.length; i++) {
          selects[i].disabled = false;
          selects[i].value = '';
        }

        var selMain = document.getElementById('slot-Mainboard');
        var selPsu = document.getElementById('slot-PSU');
        var selCase = document.getElementById('slot-Case');

        if (selCase) { selCase.value = ''; selCase.disabled = true; }
        if (sock && selMain) { selMain.value = ''; selMain.disabled = true; }
        if (psuW > 0 && selPsu) { selPsu.value = ''; selPsu.disabled = true; }

        recomputeBuild();

        var msgEl = document.getElementById('upg-advisor-msg');
        if (msgEl) {
          msgEl.textContent = '✓ Đã khóa đồ cũ ở nhà (0 ₫) và ẩn toàn bộ CPU / RAM / Card đồ họa không tương thích với máy cũ của bạn!';
        }
        showToast('Đã lọc danh sách linh kiện nâng cấp phù hợp với máy cũ!');
      });
    }

    var resetBtn = document.getElementById('btn-reset-builder');
    if (resetBtn) {
      resetBtn.addEventListener('click', function () {
        clearAllSlots(true);
      });
    }
  }

  /* =========================================================================
     7. TÌM KIẾM & TRA CỨU NHANH BẰNG TỪ NGỮ PHỔ THÔNG TRONG TRANG QUẢN TRỊ
     ========================================================================= */
  function initAdminXmlInspector() {
    var searchForm = document.getElementById('admin-plain-search-form');
    var searchInput = document.getElementById('admin-plain-input');
    var scopeSelect = document.getElementById('admin-plain-scope');
    var statusText = document.getElementById('admin-plain-status');
    var resultsWrap = document.getElementById('admin-plain-results');
    if (!searchForm || !resultsWrap) return;

    function renderPlainResults(data) {
      resultsWrap.innerHTML = '';
      var rows = (data && data.rows) || [];
      if (rows.length === 0) {
        resultsWrap.innerHTML = '<div style="padding:18px;text-align:center;color:var(--ink-faint);">Không có mục nào khớp với từ khóa bạn vừa tìm.</div>';
        return;
      }

      if (data.scope === 'orders') {
        var oHtml = '<table class="data-table"><thead><tr><th>Mã Đơn</th><th>Ngày Đặt</th><th>Khách Hàng</th><th>Trạng Thái</th><th>Tổng Thanh Toán</th><th>Chi Tiết</th></tr></thead><tbody>';
        rows.forEach(function (o) {
          oHtml += '<tr>' +
            '<td><strong>#' + o.maDh + '</strong></td>' +
            '<td>' + o.ngayLap + '</td>' +
            '<td>' + o.hoTen + ' (' + o.sdt + ')</td>' +
            '<td><span class="badge-cat">' + o.trangThai + '</span></td>' +
            '<td style="color:var(--accent);font-weight:700;white-space:nowrap;">' + formatVnd(o.tongTien) + '</td>' +
            '<td><a href="/Orders/Detail/' + o.maDh + '" class="btn-pill btn-pill--ghost btn-pill--sm">Xem đơn</a></td>' +
            '</tr>';
        });
        oHtml += '</tbody></table>';
        resultsWrap.innerHTML = oHtml;
        return;
      }

      if (data.scope === 'warranties') {
        var wHtml = '<table class="data-table"><thead><tr><th>Mã Serial</th><th>Sản Phẩm</th><th>Khách Hàng</th><th>Hạn Bảo Hành</th><th>Trạng Thái</th></tr></thead><tbody>';
        rows.forEach(function (w) {
          wHtml += '<tr>' +
            '<td><strong style="color:var(--accent);">' + w.serial + '</strong></td>' +
            '<td>' + w.tenSp + '</td>' +
            '<td>' + w.khachHang + '</td>' +
            '<td>' + w.hetHan + '</td>' +
            '<td><span class="badge-cat">' + w.trangThai + '</span></td>' +
            '</tr>';
        });
        wHtml += '</tbody></table>';
        resultsWrap.innerHTML = wHtml;
        return;
      }

      if (data.scope === 'vouchers') {
        var vHtml = '<table class="data-table"><thead><tr><th>Mã Ưu Đãi</th><th>Chương Trình</th><th>Đơn Tối Thiểu</th><th>Hạn Dùng</th></tr></thead><tbody>';
        rows.forEach(function (v) {
          vHtml += '<tr>' +
            '<td><strong style="color:var(--accent);">' + v.maCode + '</strong></td>' +
            '<td>' + v.tenKm + '</td>' +
            '<td>' + formatVnd(v.donToiThieu) + '</td>' +
            '<td>' + v.hanSuDung + '</td>' +
            '</tr>';
        });
        vHtml += '</tbody></table>';
        resultsWrap.innerHTML = vHtml;
        return;
      }

      var pHtml = '<table class="data-table"><thead><tr><th>Mã SP</th><th>Nhóm</th><th>Tên Sản Phẩm</th><th>Hãng</th><th>Giá Bán</th><th>Tồn Kho</th></tr></thead><tbody>';
      rows.forEach(function (p) {
        pHtml += '<tr>' +
          '<td><strong>' + p.maLk + '</strong></td>' +
          '<td><span class="badge-cat">' + p.loai + '</span></td>' +
          '<td><a href="/Products/Detail/' + p.maLk + '" style="color:#fff;font-weight:600;text-decoration:none;">' + p.tenLk + '</a></td>' +
          '<td>' + p.hangSx + '</td>' +
          '<td style="color:var(--accent);font-weight:700;white-space:nowrap;">' + formatVnd(p.gia) + '</td>' +
          '<td><strong style="color:' + (p.tonKho < 8 ? '#fbbf24' : '#4ade80') + ';">' + p.tonKho + ' SP</strong></td>' +
          '</tr>';
      });
      pHtml += '</tbody></table>';
      resultsWrap.innerHTML = pHtml;
    }

    function runPlainSearch() {
      var fd = new FormData();
      fd.append('scope', scopeSelect ? scopeSelect.value : 'products');
      fd.append('keyword', searchInput ? searchInput.value : '');

      fetch('/api/admin/quick-search', { method: 'POST', body: fd })
        .then(function (r) { return r.json(); })
        .then(function (data) {
          if (!data) return;
          if (statusText) {
            statusText.style.color = data.ok ? 'var(--accent)' : '#f87171';
            statusText.textContent = data.message || '';
          }
          if (data.ok) renderPlainResults(data);
        })
        .catch(function () {
          if (statusText) statusText.textContent = 'Không thể tải dữ liệu tìm kiếm.';
        });
    }

    searchForm.addEventListener('submit', function (e) {
      e.preventDefault();
      runPlainSearch();
    });

    if (scopeSelect) {
      scopeSelect.addEventListener('change', function () {
        if (searchInput) searchInput.value = '';
        runPlainSearch();
      });
    }

    document.addEventListener('click', function (e) {
      var quickBtn = e.target.closest('[data-plain-scope]');
      if (quickBtn) {
        var sc = quickBtn.getAttribute('data-plain-scope') || 'products';
        var qr = quickBtn.getAttribute('data-plain-query') || '';
        if (scopeSelect) scopeSelect.value = sc;
        if (searchInput) searchInput.value = qr;
        runPlainSearch();
      }
    });

    runPlainSearch();
  }

  /* =========================================================================
     8. TRANG KHÁCH HÀNG: LIÊN HỆ NHÂN VIÊN ZALO / SMS / MESSENGER (0853094839)
     ========================================================================= */
  function initCustomerStaffContact() {
    var smsBtn = document.getElementById('btn-contact-sms');
    var zaloBtn = document.getElementById('btn-contact-zalo');
    var msgBtn = document.getElementById('btn-contact-messenger');
    if (!smsBtn && !zaloBtn) return;

    var currentTopicText = 'Xin chào Ba Anh Tài Tech, tôi cần nhân viên hỗ trợ đơn hàng và tư vấn kỹ thuật PC.';
    var activeTopicBtn = document.querySelector('[data-contact-topic].is-active');
    if (activeTopicBtn) {
      currentTopicText = activeTopicBtn.getAttribute('data-contact-topic') || currentTopicText;
    }

    document.addEventListener('click', function (e) {
      var topicBtn = e.target.closest('[data-contact-topic]');
      if (topicBtn) {
        var allTopicBtns = document.querySelectorAll('[data-contact-topic]');
        for (var i = 0; i < allTopicBtns.length; i++) allTopicBtns[i].classList.remove('is-active');
        topicBtn.classList.add('is-active');

        currentTopicText = topicBtn.getAttribute('data-contact-topic') || currentTopicText;
        if (smsBtn) {
          smsBtn.setAttribute('href', 'sms:0853094839?body=' + encodeURIComponent(currentTopicText));
        }
        showToast('Đã chọn chủ đề — bấm Zalo hoặc SMS để chuyển thẳng tới 0853 094 839!');
      }
    });

    if (zaloBtn) {
      zaloBtn.addEventListener('click', function () {
        if (navigator.clipboard && currentTopicText) {
          try { navigator.clipboard.writeText(currentTopicText); } catch (_) {}
        }
        showToast('Đang mở Zalo 0853 094 839 (Đã sao chép sẵn nội dung hỗ trợ để bạn dán nhanh)!');
      });
    }

    if (msgBtn) {
      msgBtn.addEventListener('click', function () {
        if (navigator.clipboard && currentTopicText) {
          try { navigator.clipboard.writeText(currentTopicText); } catch (_) {}
        }
        showToast('Đang chuyển tới Messenger nhân viên hỗ trợ!');
      });
    }
  }

  /* =========================================================================
     9. ADMIN: THỐNG KÊ DOANH THU (CỘT & TRÒN) + TOP BÁN CHẠY (NGÀY / THÁNG / NĂM)
     ========================================================================= */
  function initAdminRevenueAnalytics() {
    var jsonNode = document.getElementById('admin-analytics-json');
    if (!jsonNode) return;

    var payload = null;
    try { payload = JSON.parse(jsonNode.textContent || '{}'); } catch (e) { return; }
    var allOrders = (payload && payload.orders) || [];
    var allProducts = (payload && payload.products) || [];
    var productMap = {};
    for (var pi = 0; pi < allProducts.length; pi++) {
      productMap[(allProducts[pi].maLk || '').toUpperCase()] = allProducts[pi];
    }

    var CAT_COLORS = {
      'VGA': '#00e5ff',
      'CPU': '#3b82f6',
      'Mainboard': '#a855f7',
      'RAM': '#10b981',
      'SSD': '#f59e0b',
      'PSU': '#f43f5e',
      'Case': '#14b8a6',
      'Cooler': '#eab308'
    };

    var state = {
      mode: 'day',          // 'day' | 'month' | 'year'
      year: '2026',         // '2026' | '2025' | '2024' | 'ALL'
      month: '12',          // '01'..'12' | 'ALL'
      dateFrom: '',
      dateTo: '',
      statusFilter: 'ALL',  // 'ALL' | 'DONE'
      drillBucketKey: '',   // Khi click vào 1 cột trên biểu đồ Cột
      drillBucketLabel: '',
      catFilter: 'ALL',
      sortBy: 'revenue',
      topLimit: 10
    };

    var yearSel = document.getElementById('stat-year-select');
    var monthSel = document.getElementById('stat-month-select');
    var fromIn = document.getElementById('stat-date-from');
    var toIn = document.getElementById('stat-date-to');
    var statusSel = document.getElementById('stat-status-select');
    var catSel = document.getElementById('bestseller-cat-filter');
    var sortSel = document.getElementById('bestseller-sort');
    var limitSel = document.getElementById('bestseller-limit');

    function formatShortMoney(val) {
      var n = Number(val || 0);
      if (n >= 1000000000) return (n / 1000000000).toFixed(2) + ' Tỷ';
      if (n >= 1000000) return (n / 1000000).toFixed(1) + ' Tr';
      if (n >= 1000) return Math.round(n / 1000) + 'K';
      return n + 'đ';
    }

    function parseOrderDateParts(raw) {
      // Định dạng chuẩn "YYYY-MM-DD HH:mm"
      var s = (raw || '').trim();
      var datePart = s.slice(0, 10);
      var yr = s.slice(0, 4);
      var mo = s.slice(5, 7);
      var dy = s.slice(8, 10);
      return { dateStr: datePart, year: yr, month: mo, day: dy };
    }

    function getFilteredBaseOrders() {
      return allOrders.filter(function (o) {
        if (state.statusFilter === 'DONE' && o.trangThai !== 'Đã hoàn thành') return false;
        var dp = parseOrderDateParts(o.ngayLap);

        if (state.dateFrom && dp.dateStr < state.dateFrom) return false;
        if (state.dateTo && dp.dateStr > state.dateTo) return false;

        if (!state.dateFrom && !state.dateTo) {
          if (state.mode !== 'year' && state.year !== 'ALL' && dp.year !== state.year) return false;
          if (state.mode === 'day' && state.month !== 'ALL' && dp.month !== state.month) return false;
        }
        return true;
      });
    }

    function buildBarBuckets(orders) {
      var map = {};
      var keys = [];

      if (state.mode === 'year') {
        ['2024', '2025', '2026'].forEach(function (y) {
          if (state.year === 'ALL' || state.year === y) {
            map[y] = { key: y, label: 'Năm ' + y, revenue: 0, count: 0 };
            keys.push(y);
          }
        });
        orders.forEach(function (o) {
          var dp = parseOrderDateParts(o.ngayLap);
          if (!map[dp.year]) {
            map[dp.year] = { key: dp.year, label: 'Năm ' + dp.year, revenue: 0, count: 0 };
            keys.push(dp.year);
          }
          map[dp.year].revenue += Number(o.tongTien || 0);
          map[dp.year].count += 1;
        });
        keys.sort();
      } else if (state.mode === 'month') {
        if (state.year !== 'ALL') {
          for (var m = 1; m <= 12; m++) {
            var mm = (m < 10 ? '0' : '') + m;
            var k = state.year + '-' + mm;
            map[k] = { key: k, label: 'T' + mm, revenue: 0, count: 0 };
            keys.push(k);
          }
        }
        orders.forEach(function (o) {
          var dp = parseOrderDateParts(o.ngayLap);
          var mk = dp.year + '-' + dp.month;
          if (!map[mk]) {
            map[mk] = { key: mk, label: dp.month + '/' + dp.year.slice(2), revenue: 0, count: 0 };
            keys.push(mk);
          }
          map[mk].revenue += Number(o.tongTien || 0);
          map[mk].count += 1;
        });
        keys.sort();
      } else {
        // Theo Ngày: gom tất cả ngày phát sinh đơn trong kỳ đang chọn
        orders.forEach(function (o) {
          var dp = parseOrderDateParts(o.ngayLap);
          var dk = dp.dateStr;
          if (!map[dk]) {
            map[dk] = { key: dk, label: dp.day + '/' + dp.month, revenue: 0, count: 0 };
            keys.push(dk);
          }
          map[dk].revenue += Number(o.tongTien || 0);
          map[dk].count += 1;
        });
        keys.sort();
      }

      return keys.map(function (k) { return map[k]; });
    }

    function matchesDrillBucket(order) {
      if (!state.drillBucketKey) return true;
      var dp = parseOrderDateParts(order.ngayLap);
      if (state.mode === 'year') return dp.year === state.drillBucketKey;
      if (state.mode === 'month') return (dp.year + '-' + dp.month) === state.drillBucketKey;
      return dp.dateStr === state.drillBucketKey;
    }

    var lastExportSnapshot = null;

    function renderAnalytics() {
      var baseOrders = getFilteredBaseOrders();
      var buckets = buildBarBuckets(baseOrders);
      var activeOrders = baseOrders.filter(matchesDrillBucket);

      // 1. Cập nhật tiêu đề & viên thuốc Drill-down
      var barHeading = document.getElementById('bar-chart-heading');
      var bestHeading = document.getElementById('bestseller-heading');
      var periodTitle = document.getElementById('stat-kpi-period-title');

      var periodDesc = state.drillBucketLabel
        ? ('Mốc đang chọn: ' + state.drillBucketLabel)
        : (state.dateFrom || state.dateTo)
          ? ('Khoảng ngày ' + (state.dateFrom || '...') + ' → ' + (state.dateTo || '...'))
          : (state.mode === 'year'
            ? 'Thống kê theo Năm'
            : (state.mode === 'month'
              ? ('12 Tháng ' + (state.year === 'ALL' ? 'các năm' : ('Năm ' + state.year)))
              : ('Theo Ngày · ' + (state.month === 'ALL' ? 'Cả năm ' : ('Tháng ' + state.month + '/')) + (state.year === 'ALL' ? '' : state.year))));

      if (barHeading) {
        barHeading.textContent = state.mode === 'year'
          ? 'Biểu Đồ Cột Doanh Thu Theo Năm'
          : (state.mode === 'month' ? 'Biểu Đồ Cột Doanh Thu Theo Tháng' : 'Biểu Đồ Cột Doanh Thu Theo Ngày');
      }
      if (bestHeading) bestHeading.textContent = 'Top Sản Phẩm Bán Chạy Nhất (' + periodDesc + ')';
      if (periodTitle) periodTitle.textContent = 'Doanh Thu (' + periodDesc + ')';

      var drillBox = document.getElementById('stat-active-drill-pill');
      if (drillBox) {
        if (state.drillBucketKey) {
          drillBox.style.display = 'block';
          drillBox.innerHTML = '<button type="button" class="cat-pill is-active" id="btn-clear-drill" style="cursor:pointer;font-size:12px;">Đang lọc mốc: ' + state.drillBucketLabel + ' &#10005;</button>';
        } else {
          drillBox.style.display = 'none';
          drillBox.innerHTML = '';
        }
      }

      // 2. Tính 4 KPI kỳ đang xem
      var totalRev = 0, doneCount = 0, totalUnits = 0;
      var catAgg = {};
      var prodAgg = {};

      activeOrders.forEach(function (o) {
        totalRev += Number(o.tongTien || 0);
        if (o.trangThai === 'Đã hoàn thành') doneCount++;

        (o.items || []).forEach(function (it) {
          var code = (it.maLk || '').toUpperCase();
          var catInfo = productMap[code];
          var cat = it.loai || (catInfo && catInfo.loai) || 'Khác';
          var qty = Number(it.soLuong || 0);
          var rev = Number(it.thanhTien || 0);
          totalUnits += qty;

          if (!catAgg[cat]) catAgg[cat] = { cat: cat, qty: 0, revenue: 0 };
          catAgg[cat].qty += qty;
          catAgg[cat].revenue += rev;

          if (!prodAgg[code]) {
            prodAgg[code] = {
              maLk: code,
              tenLk: (catInfo && catInfo.tenLk) || it.tenLk || code,
              loai: cat,
              hinhAnh: (catInfo && catInfo.hinhAnh) || '/images/real-parts/cpu-intel.jpg',
              tonKho: catInfo ? catInfo.tonKho : 10,
              qty: 0,
              revenue: 0,
              orderCount: 0
            };
          }
          prodAgg[code].qty += qty;
          prodAgg[code].revenue += rev;
          prodAgg[code].orderCount += 1;
        });
      });

      var peakBucket = null;
      buckets.forEach(function (b) {
        if (!peakBucket || b.revenue > peakBucket.revenue) peakBucket = b;
      });

      var catList = Object.keys(catAgg).map(function (k) { return catAgg[k]; })
        .sort(function (a, b) { return b.revenue - a.revenue; });

      var revEl = document.getElementById('stat-kpi-revenue');
      var peakEl = document.getElementById('stat-kpi-peak');
      var ordEl = document.getElementById('stat-kpi-orders');
      var doneEl = document.getElementById('stat-kpi-done-rate');
      var aovEl = document.getElementById('stat-kpi-aov');
      var unitEl = document.getElementById('stat-kpi-units');
      var topCatEl = document.getElementById('stat-kpi-top-cat');

      if (revEl) revEl.textContent = formatVnd(totalRev);
      if (peakEl) peakEl.textContent = (peakBucket && peakBucket.revenue > 0)
        ? ('Đỉnh cao nhất: ' + peakBucket.label + ' (' + formatShortMoney(peakBucket.revenue) + ')')
        : 'Chưa phát sinh doanh thu';
      if (ordEl) ordEl.textContent = activeOrders.length + ' đơn hàng';
      if (doneEl) doneEl.textContent = 'Hoàn tất: ' + doneCount + '/' + activeOrders.length + ' đơn (' + (activeOrders.length ? Math.round(doneCount * 100 / activeOrders.length) : 0) + '%)';
      if (aovEl) aovEl.textContent = formatVnd(activeOrders.length ? Math.round(totalRev / activeOrders.length) : 0);
      if (unitEl) unitEl.textContent = totalUnits + ' linh kiện';
      if (topCatEl) topCatEl.textContent = catList.length > 0
        ? ('Nhóm dẫn đầu: ' + catList[0].cat + ' (' + formatShortMoney(catList[0].revenue) + ')')
        : 'Nhóm chủ lực: —';

      // 3. Vẽ Biểu đồ Cột (Bar Chart)
      var barStage = document.getElementById('admin-bar-chart');
      if (barStage) {
        if (buckets.length === 0) {
          barStage.innerHTML = '<div style="width:100%;text-align:center;color:var(--ink-faint);padding:50px 12px;">Không có dữ liệu đơn hàng trong khoảng thời gian này.</div>';
        } else {
          var maxBarRev = 1;
          buckets.forEach(function (b) { if (b.revenue > maxBarRev) maxBarRev = b.revenue; });
          var bHtml = '';
          buckets.forEach(function (b) {
            var hPct = b.revenue > 0 ? Math.max(6, Math.round((b.revenue / maxBarRev) * 155)) : 4;
            var isSel = state.drillBucketKey === b.key;
            bHtml +=
              '<div class="bar-col ' + (isSel ? 'is-selected' : '') + '" data-bar-key="' + b.key + '" data-bar-label="' + b.label + '" title="' + b.label + ': ' + formatVnd(b.revenue) + ' (' + b.count + ' đơn)">' +
                '<div class="bar-col__track">' +
                  '<span class="bar-col__val">' + (b.revenue > 0 ? formatShortMoney(b.revenue) : '0') + '</span>' +
                  '<div class="bar-col__fill" style="height:' + hPct + 'px;' + (b.revenue === 0 ? 'opacity:.22;' : '') + '"></div>' +
                '</div>' +
                '<span class="bar-col__lbl">' + b.label + '</span>' +
              '</div>';
          });
          barStage.innerHTML = bHtml;
        }
      }

      // 4. Vẽ Biểu đồ Tròn (SVG Donut / Pie Chart)
      var pieWrap = document.getElementById('admin-pie-chart');
      var pieLegend = document.getElementById('admin-pie-legend');
      var sumCatRev = catList.reduce(function (acc, x) { return acc + x.revenue; }, 0);

      if (pieWrap && pieLegend) {
        if (sumCatRev <= 0) {
          pieWrap.innerHTML = '<div style="color:var(--ink-faint);font-size:13px;text-align:center;">Chưa có dữ liệu nhóm SP</div>';
          pieLegend.innerHTML = '';
        } else {
          var radius = 70;
          var circum = 2 * Math.PI * radius;
          var offsetAcc = 0;
          var circlesSvg = '<circle cx="95" cy="95" r="' + radius + '" fill="none" stroke="rgba(255,255,255,0.06)" stroke-width="26"></circle>';

          var legHtml = '';
          catList.forEach(function (c) {
            var ratio = c.revenue / sumCatRev;
            var segLen = ratio * circum;
            var color = CAT_COLORS[c.cat] || '#38bdf8';
            var pct = (ratio * 100).toFixed(1);

            circlesSvg +=
              '<circle cx="95" cy="95" r="' + radius + '" fill="none" stroke="' + color + '" stroke-width="26" ' +
              'stroke-dasharray="' + segLen.toFixed(2) + ' ' + circum.toFixed(2) + '" ' +
              'stroke-dashoffset="' + (-offsetAcc).toFixed(2) + '" transform="rotate(-90 95 95)"></circle>';

            offsetAcc += segLen;

            var isCatActive = state.catFilter === c.cat;
            legHtml +=
              '<div class="pie-legend-item ' + (isCatActive ? 'is-active' : '') + '" data-pie-cat="' + c.cat + '" title="Bấm để lọc riêng nhóm ' + c.cat + '">' +
                '<span style="display:inline-flex;align-items:center;gap:8px;">' +
                  '<span class="pie-dot" style="background:' + color + ';"></span>' +
                  '<strong style="color:#fff;">' + c.cat + '</strong>' +
                  '<span style="color:var(--ink-faint);font-size:11.5px;">(' + c.qty + ' SP)</span>' +
                '</span>' +
                '<span style="text-align:right;white-space:nowrap;">' +
                  '<strong style="color:' + color + ';">' + pct + '%</strong> · ' +
                  '<span style="color:#e2e8f0;font-size:12px;">' + formatShortMoney(c.revenue) + '</span>' +
                '</span>' +
              '</div>';
          });

          pieWrap.innerHTML =
            '<svg width="190" height="190" viewBox="0 0 190 190">' + circlesSvg + '</svg>' +
            '<div class="pie-center-label">' +
              '<span style="font-size:10.5px;color:var(--ink-faint);text-transform:uppercase;">Tổng linh kiện</span>' +
              '<strong style="font-size:15px;color:#fff;margin-top:2px;">' + formatShortMoney(sumCatRev) + '</strong>' +
              '<span style="font-size:11px;color:var(--accent);">' + catList.length + ' nhóm SP</span>' +
            '</div>';

          pieLegend.innerHTML = legHtml;
        }
      }

      // 5. Bảng Xếp Hạng Sản Phẩm Bán Chạy Nhất Trong Kỳ
      var bestWrap = document.getElementById('bestseller-table-wrap');
      var prodList = Object.keys(prodAgg).map(function (k) { return prodAgg[k]; });
      if (state.catFilter !== 'ALL') {
        prodList = prodList.filter(function (p) { return p.loai === state.catFilter; });
      }
      prodList.sort(function (a, b) {
        if (state.sortBy === 'qty') return (b.qty - a.qty) || (b.revenue - a.revenue);
        return (b.revenue - a.revenue) || (b.qty - a.qty);
      });

      var slicedProds = prodList.slice(0, state.topLimit);
      if (bestWrap) {
        if (slicedProds.length === 0) {
          bestWrap.innerHTML = '<div style="text-align:center;padding:28px;color:var(--ink-faint);">Chưa có sản phẩm bán ra khớp với bộ lọc hiện tại.</div>';
        } else {
          var tHtml = '<table class="data-table"><thead><tr>' +
            '<th>Hạng</th><th>Sản Phẩm Bán Chạy</th><th>Nhóm</th><th>Đã Bán</th><th>Doanh Thu Đóng Góp</th><th>Tỷ Trọng</th><th>Tồn Kho Hiện Tại</th>' +
            '</tr></thead><tbody>';

          slicedProds.forEach(function (p, idx) {
            var rank = idx + 1;
            var medalCls = rank <= 3 ? (' rank-medal--' + rank) : '';
            var sharePct = sumCatRev > 0 ? Math.min(100, (p.revenue * 100 / sumCatRev)) : 0;
            var lowStockWarn = p.tonKho < 8
              ? '<span style="display:inline-block;margin-left:6px;padding:2px 8px;border-radius:999px;background:rgba(245,158,11,.18);color:#fde68a;font-size:11px;font-weight:600;">Cần nhập thêm</span>'
              : '';

            tHtml += '<tr>' +
              '<td><span class="rank-medal' + medalCls + '">#' + rank + '</span></td>' +
              '<td>' +
                '<div style="display:flex;align-items:center;gap:12px;">' +
                  '<a class="thumb-contain-box" href="/Products/Detail/' + p.maLk + '"><img src="' + p.hinhAnh + '" alt="' + p.tenLk + '" /></a>' +
                  '<div>' +
                    '<a href="/Products/Detail/' + p.maLk + '" style="color:#fff;font-weight:600;text-decoration:none;">' + p.tenLk + '</a>' +
                    '<div style="font-size:12px;color:var(--ink-faint);">Mã: ' + p.maLk + ' · Xuất hiện trong ' + p.orderCount + ' đơn</div>' +
                  '</div>' +
                '</div>' +
              '</td>' +
              '<td><span class="badge-cat">' + p.loai + '</span></td>' +
              '<td style="white-space:nowrap;"><strong style="font-size:15px;color:#fff;">' + p.qty + '</strong> cái</td>' +
              '<td style="font-weight:700;color:var(--accent);white-space:nowrap;font-variant-numeric:tabular-nums;">' + formatVnd(p.revenue) + '</td>' +
              '<td>' +
                '<div style="font-size:12.5px;font-weight:600;color:#e2e8f0;">' + sharePct.toFixed(1) + '%</div>' +
                '<div class="contrib-bar-track"><div class="contrib-bar-fill" style="width:' + Math.max(4, sharePct).toFixed(1) + '%;"></div></div>' +
              '</td>' +
              '<td style="white-space:nowrap;">' +
                '<strong style="color:' + (p.tonKho < 8 ? '#fbbf24' : '#4ade80') + ';">' + p.tonKho + ' SP</strong>' + lowStockWarn +
              '</td>' +
            '</tr>';
          });

          tHtml += '</tbody></table>';
          bestWrap.innerHTML = tHtml;
        }
      }

      lastExportSnapshot = {
        periodDesc: periodDesc,
        totalRev: totalRev,
        orderCount: activeOrders.length,
        totalUnits: totalUnits,
        buckets: buckets,
        categories: catList,
        products: prodList
      };
    }

    // Gắn sự kiện tương tác cho toàn bộ bảng thống kê
    document.addEventListener('click', function (e) {
      var modeBtn = e.target.closest('[data-stat-mode]');
      if (modeBtn) {
        state.mode = modeBtn.getAttribute('data-stat-mode') || 'day';
        state.drillBucketKey = '';
        state.drillBucketLabel = '';
        var mBtns = document.querySelectorAll('[data-stat-mode]');
        for (var i = 0; i < mBtns.length; i++) mBtns[i].classList.toggle('is-active', mBtns[i] === modeBtn);
        if (monthSel) monthSel.style.display = state.mode === 'day' ? '' : 'none';
        renderAnalytics();
        return;
      }

      var barCol = e.target.closest('[data-bar-key]');
      if (barCol) {
        var bKey = barCol.getAttribute('data-bar-key');
        var bLbl = barCol.getAttribute('data-bar-label');
        if (state.drillBucketKey === bKey) {
          state.drillBucketKey = '';
          state.drillBucketLabel = '';
        } else {
          state.drillBucketKey = bKey;
          state.drillBucketLabel = bLbl;
        }
        renderAnalytics();
        return;
      }

      if (e.target.closest('#btn-clear-drill')) {
        state.drillBucketKey = '';
        state.drillBucketLabel = '';
        renderAnalytics();
        return;
      }

      var pieItem = e.target.closest('[data-pie-cat]');
      if (pieItem) {
        var clickedCat = pieItem.getAttribute('data-pie-cat');
        state.catFilter = state.catFilter === clickedCat ? 'ALL' : clickedCat;
        if (catSel) catSel.value = state.catFilter;
        renderAnalytics();
        return;
      }

      var qBtn = e.target.closest('[data-quick-range]');
      if (qBtn) {
        var q = qBtn.getAttribute('data-quick-range');
        var qAll = document.querySelectorAll('[data-quick-range]');
        for (var k = 0; k < qAll.length; k++) qAll[k].classList.toggle('is-active', qAll[k] === qBtn);

        state.drillBucketKey = '';
        state.drillBucketLabel = '';
        state.dateFrom = '';
        state.dateTo = '';
        if (fromIn) fromIn.value = '';
        if (toIn) toIn.value = '';

        var now = new Date();
        var yyyy = String(now.getFullYear());
        var mm = String(now.getMonth() + 1).padStart(2, '0');
        var dd = String(now.getDate()).padStart(2, '0');
        var todayIso = yyyy + '-' + mm + '-' + dd;

        if (q === 'today') {
          state.mode = 'day';
          state.dateFrom = todayIso;
          state.dateTo = todayIso;
          if (fromIn) fromIn.value = todayIso;
          if (toIn) toIn.value = todayIso;
        } else if (q === '7d') {
          state.mode = 'day';
          var d7 = new Date(now.getTime() - 6 * 86400000);
          var f7 = d7.getFullYear() + '-' + String(d7.getMonth() + 1).padStart(2, '0') + '-' + String(d7.getDate()).padStart(2, '0');
          state.dateFrom = f7;
          state.dateTo = todayIso;
          if (fromIn) fromIn.value = f7;
          if (toIn) toIn.value = todayIso;
        } else if (q === 'this-month') {
          state.mode = 'day';
          state.year = '2026';
          state.month = '12';
          if (yearSel) yearSel.value = '2026';
          if (monthSel) monthSel.value = '12';
        } else if (q === 'this-year') {
          state.mode = 'month';
          state.year = '2026';
          if (yearSel) yearSel.value = '2026';
        } else if (q === 'all-years') {
          state.mode = 'year';
          state.year = 'ALL';
          if (yearSel) yearSel.value = 'ALL';
        }

        var modeBtns = document.querySelectorAll('[data-stat-mode]');
        for (var mi = 0; mi < modeBtns.length; mi++) {
          modeBtns[mi].classList.toggle('is-active', modeBtns[mi].getAttribute('data-stat-mode') === state.mode);
        }
        if (monthSel) monthSel.style.display = state.mode === 'day' ? '' : 'none';
        renderAnalytics();
      }
    });

    if (yearSel) yearSel.addEventListener('change', function () { state.year = yearSel.value; state.drillBucketKey = ''; renderAnalytics(); });
    if (monthSel) monthSel.addEventListener('change', function () { state.month = monthSel.value; state.drillBucketKey = ''; renderAnalytics(); });
    if (fromIn) fromIn.addEventListener('change', function () { state.dateFrom = fromIn.value; state.drillBucketKey = ''; renderAnalytics(); });
    if (toIn) toIn.addEventListener('change', function () { state.dateTo = toIn.value; state.drillBucketKey = ''; renderAnalytics(); });
    if (statusSel) statusSel.addEventListener('change', function () { state.statusFilter = statusSel.value; renderAnalytics(); });
    if (catSel) catSel.addEventListener('change', function () { state.catFilter = catSel.value; renderAnalytics(); });
    if (sortSel) sortSel.addEventListener('change', function () { state.sortBy = sortSel.value; renderAnalytics(); });
    if (limitSel) limitSel.addEventListener('change', function () { state.topLimit = parseInt(limitSel.value, 10) || 10; renderAnalytics(); });

    var resetBtn = document.getElementById('btn-reset-stat-filter');
    if (resetBtn) {
      resetBtn.addEventListener('click', function () {
        state = {
          mode: 'day', year: '2026', month: '12', dateFrom: '', dateTo: '',
          statusFilter: 'ALL', drillBucketKey: '', drillBucketLabel: '',
          catFilter: 'ALL', sortBy: 'revenue', topLimit: 10
        };
        if (yearSel) yearSel.value = '2026';
        if (monthSel) { monthSel.value = '12'; monthSel.style.display = ''; }
        if (fromIn) fromIn.value = '';
        if (toIn) toIn.value = '';
        if (statusSel) statusSel.value = 'ALL';
        if (catSel) catSel.value = 'ALL';
        if (sortSel) sortSel.value = 'revenue';
        if (limitSel) limitSel.value = '10';
        var mBtns = document.querySelectorAll('[data-stat-mode]');
        for (var i = 0; i < mBtns.length; i++) mBtns[i].classList.toggle('is-active', mBtns[i].getAttribute('data-stat-mode') === 'day');
        renderAnalytics();
        showToast('Đã đặt lại bộ lọc thống kê!');
      });
    }

    var exportCsvBtn = document.getElementById('btn-export-analytics-csv');
    if (exportCsvBtn) {
      exportCsvBtn.addEventListener('click', function () {
        if (!lastExportSnapshot) return;
        var s = lastExportSnapshot;
        var lines = [];
        lines.push('BAO CAO THONG KE DOANH THU & SAN PHAM BAN CHAY - BA ANH TAI TECH');
        lines.push('"Ky thong ke:","' + s.periodDesc.replace(/"/g, '""') + '"');
        lines.push('"Tong doanh thu:","' + s.totalRev + ' VND"');
        lines.push('"Tong so don hang:","' + s.orderCount + '"');
        lines.push('"Tong linh kien ban ra:","' + s.totalUnits + '"');
        lines.push('');
        lines.push('1. DOANH THU THEO MOC THOI GIAN (BIEU DO COT)');
        lines.push('Moc thoi gian,So don hang,Doanh thu (VND)');
        s.buckets.forEach(function (b) {
          lines.push('"' + b.label + '",' + b.count + ',' + b.revenue);
        });
        lines.push('');
        lines.push('2. CO CAU DOANH THU THEO NHOM LINH KIEN (BIEU DO TRON)');
        lines.push('Nhom linh kien,So luong ban,Doanh thu (VND)');
        s.categories.forEach(function (c) {
          lines.push('"' + c.cat + '",' + c.qty + ',' + c.revenue);
        });
        lines.push('');
        lines.push('3. BANG XEP HANG SAN PHAM BAN CHAY TRONG KY');
        lines.push('Hang,Ma SP,Ten san pham,Nhom,So luong da ban,Doanh thu (VND),Ton kho con lai');
        s.products.forEach(function (p, idx) {
          lines.push((idx + 1) + ',"' + p.maLk + '","' + p.tenLk.replace(/"/g, '""') + '","' + p.loai + '",' + p.qty + ',' + p.revenue + ',' + p.tonKho);
        });

        var csvContent = '\uFEFF' + lines.join('\r\n');
        var blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
        var url = URL.createObjectURL(blob);
        var a = document.createElement('a');
        a.href = url;
        a.download = 'BaoCao_DoanhThu_BaAnhTaiTech.csv';
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
        showToast('Đã xuất tệp Báo cáo Thống kê Excel (.CSV) thành công!');
      });
    }

    var printBtn = document.getElementById('btn-print-analytics');
    if (printBtn) {
      printBtn.addEventListener('click', function () {
        window.print();
      });
    }

    renderAnalytics();
  }

  /* =========================================================================
     10. ĐIỀU HƯỚNG HERO 3D TRANG CHỦ
     ========================================================================= */
  function initHeroNavigation() {
    var exploreBtn = document.getElementById('hero-explore-btn');
    if (exploreBtn) exploreBtn.addEventListener('click', function () { window.location.href = '/Products'; });

    var playBtn = document.getElementById('hero-play-btn');
    if (playBtn) {
      playBtn.addEventListener('click', function () {
        if (document.body.getAttribute('data-user-role') === 'GUEST') {
          openAuthModal('/Builder', 'Vui lòng đăng nhập để sử dụng Trình Tự Build PC!');
          return;
        }
        window.location.href = '/Builder';
      });
    }

    var knobAbout = document.getElementById('hero-knob-about');
    if (knobAbout) {
      knobAbout.addEventListener('click', function () {
        if (document.body.getAttribute('data-user-role') === 'GUEST') {
          openAuthModal('/Builder', 'Vui lòng đăng nhập để sử dụng Trình Tự Build PC!');
          return;
        }
        window.location.href = '/Builder';
      });
    }

    var knobFeatured = document.getElementById('hero-knob-featured');
    if (knobFeatured) knobFeatured.addEventListener('click', function () { window.location.href = '/Deals'; });
  }

  document.addEventListener('DOMContentLoaded', function () {
    applyThemeById(THEMES[currentThemeIdx].id, false);
    initUnifiedSettings();
    initGlobal3DBackground();
    initAuthRbacControls();
    initSwipeStarRating();
    initDraggableAiChat();
    initHeroNavigation();
    initPcBuilderPage();
    initCustomerStaffContact();
    initAdminRevenueAnalytics();
    initAdminXmlInspector();
    initAjaxActions();
  });
})();

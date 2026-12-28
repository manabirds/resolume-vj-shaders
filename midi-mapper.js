/*!
 * Kiwami VJ — Shared WebMIDI Mapping & Learn Module (Deck / Stage)
 */
(function (global) {
  'use strict';

  function formatMidiKey(key) {
    if (!key) return '';
    const parts = String(key).split(':');
    if (parts.length !== 3) return key;
    const [kind, chStr, numStr] = parts;
    const ch = parseInt(chStr, 10) + 1;
    return `${kind === 'cc' ? 'CC' : 'NOTE'} #${numStr} (CH${ch})`;
  }

  function createMapper(opts) {
    const storageKey = opts.storageKey || 'kiwami_vj_midi_map_v1';
    const targets = Array.isArray(opts.targets) ? opts.targets : [];
    const targetById = new Map();
    targets.forEach((t) => targetById.set(t.id, t));

    let bindings = {}; // { "cc:0:1": "mix", ... }
    let learnMode = false;
    let armedTargetId = null;
    let lastSignal = null;
    let panelRoot = null;
    let captureBound = false;

    function load() {
      try {
        const raw = JSON.parse(localStorage.getItem(storageKey) || 'null');
        if (raw && typeof raw === 'object' && raw.bindings && typeof raw.bindings === 'object') {
          bindings = {};
          for (const [k, v] of Object.entries(raw.bindings)) {
            if (typeof k === 'string' && typeof v === 'string' && targetById.has(v)) {
              bindings[k] = v;
            }
          }
        }
      } catch (_) {
        bindings = {};
      }
    }

    function save() {
      try {
        localStorage.setItem(storageKey, JSON.stringify({ version: 1, bindings }));
      } catch (_) {}
    }

    function getKeyForTarget(targetId) {
      for (const [k, v] of Object.entries(bindings)) {
        if (v === targetId) return k;
      }
      return null;
    }

    function setBinding(midiKey, targetId) {
      if (!midiKey || !targetById.has(targetId)) return;
      for (const [k, v] of Object.entries(bindings)) {
        if (v === targetId) delete bindings[k];
      }
      bindings[midiKey] = targetId;
      save();
      renderPanel();
    }

    function removeBinding(midiKey) {
      if (bindings[midiKey]) {
        delete bindings[midiKey];
        save();
        renderPanel();
      }
    }

    function clearAll() {
      bindings = {};
      save();
      renderPanel();
    }

    function exportJson() {
      const payload = JSON.stringify({ version: 1, storageKey, exportedAt: new Date().toISOString(), bindings }, null, 2);
      const blob = new Blob([payload], { type: 'application/json' });
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `${storageKey.replace(/_v1$/, '')}.json`;
      document.body.appendChild(a);
      a.click();
      a.remove();
      setTimeout(() => URL.revokeObjectURL(url), 1000);
    }

    function importJsonText(text) {
      const parsed = JSON.parse(text);
      const src = (parsed && parsed.bindings && typeof parsed.bindings === 'object') ? parsed.bindings : parsed;
      if (!src || typeof src !== 'object') throw new Error('Invalid MIDI mapping JSON');
      const next = {};
      for (const [k, v] of Object.entries(src)) {
        if (/^(cc|note):\d+:\d+$/.test(k) && typeof v === 'string' && targetById.has(v)) {
          next[k] = v;
        }
      }
      bindings = next;
      save();
      renderPanel();
      return Object.keys(bindings).length;
    }

    function findTargetIdFromElement(el) {
      if (!el || !(el instanceof Element)) return null;
      if (panelRoot && panelRoot.contains(el)) return null;
      const marked = el.closest('[data-midi-target]');
      if (marked && targetById.has(marked.getAttribute('data-midi-target'))) {
        return marked.getAttribute('data-midi-target');
      }
      for (const t of targets) {
        if (typeof t.matchElement === 'function' && t.matchElement(el)) return t.id;
        const tel = typeof t.element === 'function' ? t.element() : null;
        if (!tel) continue;
        if (tel === el || tel.contains(el)) return t.id;
        const row = el.closest('.text-param-row, .vj-knob-wrap');
        if (row && row.contains(tel)) return t.id;
      }
      return null;
    }

    function onDocumentPointerCapture(e) {
      if (!learnMode) return;
      const targetId = findTargetIdFromElement(e.target);
      if (!targetId) return;
      e.preventDefault();
      e.stopPropagation();
      e.stopImmediatePropagation();
      armedTargetId = targetId;
      renderPanel();
    }

    function setLearnMode(on, initialTargetId) {
      learnMode = Boolean(on);
      if (!learnMode) armedTargetId = null;
      else if (initialTargetId && targetById.has(initialTargetId)) armedTargetId = initialTargetId;

      if (!captureBound) {
        document.addEventListener('click', onDocumentPointerCapture, true);
        captureBound = true;
      }
      document.documentElement.classList.toggle('vj-midi-learn-active', learnMode);
      renderPanel();
    }

    function armTarget(targetId) {
      if (!targetById.has(targetId)) return;
      if (!learnMode) setLearnMode(true, targetId);
      else {
        armedTargetId = targetId;
        renderPanel();
      }
    }

    function handleMidiMessage(ev) {
      const data = ev && ev.data;
      if (!data || data.length < 2) return false;
      const st = data[0];
      const cmd = st & 0xf0;
      const ch = st & 0x0f;
      const d1 = data[1];
      const d2 = data.length > 2 ? data[2] : 0;

      let midiKey = null;
      let kind = null;
      if (cmd === 0xb0) {
        kind = 'CC';
        midiKey = `cc:${ch}:${d1}`;
      } else if (cmd === 0x90 && d2 > 0) {
        kind = 'NOTE';
        midiKey = `note:${ch}:${d1}`;
      } else {
        return false;
      }

      lastSignal = { kind, ch: ch + 1, num: d1, val: d2, key: midiKey, ts: Date.now() };
      updateMonitorEl();

      if (learnMode && armedTargetId) {
        const assignedId = armedTargetId;
        setBinding(midiKey, assignedId);
        armedTargetId = null;
        renderPanel();
        if (typeof opts.onLearnAssigned === 'function') {
          opts.onLearnAssigned(assignedId, midiKey);
        }
        return true;
      }

      const targetId = bindings[midiKey];
      if (!targetId) return false;
      const target = targetById.get(targetId);
      if (!target) return false;

      if (kind === 'CC' && typeof target.onCC === 'function') {
        target.onCC(d2 / 127, d2, ev);
        return true;
      }
      if (kind === 'NOTE' && typeof target.onNote === 'function') {
        target.onNote(d2, ev);
        return true;
      }
      if (typeof target.onTrigger === 'function') {
        if (kind === 'NOTE' || d2 >= 64) target.onTrigger(d2 / 127, ev);
        return true;
      }
      return false;
    }

    function updateMonitorEl() {
      if (!panelRoot) return;
      const mon = panelRoot.querySelector('.vj-midi-monitor');
      if (!mon) return;
      if (!lastSignal) {
        mon.textContent = '信号待機中...';
        return;
      }
      mon.textContent = `受信: CH${lastSignal.ch} ${lastSignal.kind}#${lastSignal.num} = ${lastSignal.val}`;
    }

    function renderPanel() {
      if (!panelRoot) return;
      const learnBtn = panelRoot.querySelector('.vj-midi-learn-btn');
      const armedBadge = panelRoot.querySelector('.vj-midi-armed-badge');
      const listEl = panelRoot.querySelector('.vj-midi-map-list');
      if (learnBtn) {
        learnBtn.textContent = learnMode ? '🎯 MIDI Learn: ON' : '🎯 MIDI Learn: OFF';
        learnBtn.classList.toggle('is-active', learnMode);
        learnBtn.setAttribute('aria-pressed', String(learnMode));
      }
      if (armedBadge) {
        if (learnMode && armedTargetId) {
          const t = targetById.get(armedTargetId);
          armedBadge.textContent = `操作待ち: [${t ? t.label : armedTargetId}] → コントローラーを動かしてください`;
          armedBadge.className = 'vj-midi-armed-badge is-armed';
        } else if (learnMode) {
          armedBadge.textContent = '画面上の操作対象をクリックするか、下から選んでLearnしてください';
          armedBadge.className = 'vj-midi-armed-badge is-waiting';
        } else {
          armedBadge.textContent = 'Learn OFF (割り当て済みマッピングで操作可能)';
          armedBadge.className = 'vj-midi-armed-badge';
        }
      }
      updateMonitorEl();

      if (listEl) {
        listEl.innerHTML = '';
        const entries = Object.entries(bindings);
        if (!entries.length) {
          const empty = document.createElement('div');
          empty.className = 'vj-midi-empty';
          empty.textContent = 'マッピング未登録（MIDI Learn ONで割り当て）';
          listEl.appendChild(empty);
        } else {
          for (const [mKey, tId] of entries) {
            const t = targetById.get(tId);
            const row = document.createElement('div');
            row.className = 'vj-midi-map-row';
            const lbl = document.createElement('span');
            lbl.className = 'vj-midi-map-label';
            lbl.textContent = `${t ? t.label : tId} ← ${formatMidiKey(mKey)}`;
            const delBtn = document.createElement('button');
            delBtn.type = 'button';
            delBtn.className = 'vj-midi-del-btn';
            delBtn.textContent = '解除';
            delBtn.onclick = () => removeBinding(mKey);
            row.appendChild(lbl);
            row.appendChild(delBtn);
            listEl.appendChild(row);
          }
        }
      }
    }

    function mountPanel(containerEl) {
      if (!containerEl) return;
      panelRoot = containerEl;
      panelRoot.innerHTML = `
        <div class="vj-midi-panel">
          <div class="vj-midi-toolbar">
            <button type="button" class="vj-midi-learn-btn" aria-pressed="false">🎯 MIDI Learn: OFF</button>
            <span class="vj-midi-monitor">信号待機中...</span>
          </div>
          <div class="vj-midi-armed-badge">Learn OFF</div>
          <div class="vj-midi-target-pick">
            <select class="vj-midi-target-sel" aria-label="MIDI割り当て対象"></select>
            <button type="button" class="vj-midi-arm-btn">対象をLearn</button>
          </div>
          <div class="vj-midi-map-list"></div>
          <div class="vj-midi-actions">
            <button type="button" class="vj-midi-clear-btn">全解除</button>
            <button type="button" class="vj-midi-export-btn">JSON書出</button>
            <button type="button" class="vj-midi-import-btn">JSON読込</button>
            <input type="file" class="vj-midi-import-file" accept=".json,application/json" style="display:none;">
          </div>
        </div>
      `;

      const sel = panelRoot.querySelector('.vj-midi-target-sel');
      targets.forEach((t) => {
        const opt = document.createElement('option');
        opt.value = t.id;
        opt.textContent = t.label;
        sel.appendChild(opt);
      });

      panelRoot.querySelector('.vj-midi-learn-btn').onclick = () => setLearnMode(!learnMode);
      panelRoot.querySelector('.vj-midi-arm-btn').onclick = () => armTarget(sel.value);
      panelRoot.querySelector('.vj-midi-clear-btn').onclick = () => clearAll();
      panelRoot.querySelector('.vj-midi-export-btn').onclick = () => exportJson();
      const fileInp = panelRoot.querySelector('.vj-midi-import-file');
      panelRoot.querySelector('.vj-midi-import-btn').onclick = () => fileInp.click();
      fileInp.onchange = () => {
        const f = fileInp.files && fileInp.files[0];
        if (!f) return;
        f.text().then((txt) => {
          try {
            const count = importJsonText(txt);
            if (typeof opts.onImportDone === 'function') opts.onImportDone(count);
          } catch (err) {
            if (typeof opts.onImportError === 'function') opts.onImportError(err);
          }
          fileInp.value = '';
        });
      };

      renderPanel();
    }

    load();
    return {
      handleMidiMessage,
      mountPanel,
      setLearnMode,
      armTarget,
      setBinding,
      removeBinding,
      clearAll,
      exportJson,
      importJsonText,
      getBindings: () => ({ ...bindings }),
      getKeyForTarget,
      isLearnMode: () => learnMode,
    };
  }

  global.VJMidiMapper = { createMapper, formatMidiKey };
})(window);

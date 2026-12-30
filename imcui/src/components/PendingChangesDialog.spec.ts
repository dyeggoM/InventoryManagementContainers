import { defineComponent, h } from 'vue';
import { describe, expect, it, vi } from 'vitest';
import { mount, type VueWrapper } from '@vue/test-utils';
import PendingChangesDialog from './PendingChangesDialog.vue';
import type { OutboxIntent } from '../offline';

vi.mock('quasar', () => ({
  useQuasar: () => ({ screen: { lt: { sm: false } } }),
}));

const passthrough = (name: string) =>
  defineComponent({
    name,
    setup(_props, { slots }) {
      return () => h('div', { class: `${name}-stub` }, slots.default?.());
    },
  });

const QDialog = defineComponent({
  name: 'QDialog',
  props: { modelValue: { type: Boolean, default: false } },
  emits: ['update:modelValue'],
  setup(props, { slots }) {
    return () =>
      props.modelValue ? h('div', { class: 'q-dialog-stub' }, slots.default?.()) : null;
  },
});

const QBtn = defineComponent({
  name: 'QBtn',
  props: {
    label: { type: String, default: '' },
    icon: { type: String, default: '' },
    ariaLabel: { type: String, default: undefined },
  },
  emits: ['click'],
  setup(props, { attrs, emit }) {
    return () =>
      h(
        'button',
        {
          type: 'button',
          'data-icon': props.icon,
          'aria-label': props.ariaLabel,
          ...attrs,
          onClick: () => emit('click'),
        },
        props.label,
      );
  },
});

const stubs = {
  QDialog,
  QCard: passthrough('QCard'),
  QCardSection: passthrough('QCardSection'),
  QToolbar: passthrough('QToolbar'),
  QToolbarTitle: passthrough('QToolbarTitle'),
  QBanner: passthrough('QBanner'),
  QSpace: passthrough('QSpace'),
  QBtn,
};

function itemPayload(label: string, attributes: string) {
  return {
    id: 5,
    label,
    icon: '',
    children: [],
    parentId: null,
    attributes,
  };
}

function updateIntent(overrides: Partial<OutboxIntent> = {}): OutboxIntent {
  return {
    id: 'intent-1',
    orgId: '7',
    userId: 'u-1',
    createdAt: '2026-12-29T12:00:00.000Z',
    kind: 'item.update',
    payload: { id: 5, item: itemPayload('Mine', '{"Brand":"DW"}') },
    expectedUpdatedAt: '2026-12-29T11:00:00.000Z',
    status: 'pending',
    ...overrides,
  };
}

function mountDialog(intents: OutboxIntent[], extra: Record<string, unknown> = {}) {
  return mount(PendingChangesDialog, {
    props: { modelValue: true, intents, ...extra },
    global: { stubs },
  });
}

function button(wrapper: VueWrapper, label: string) {
  const found = wrapper.findAll('button').find((candidate) => candidate.text().trim() === label);
  if (!found) throw new Error(`no button labelled ${label}`);
  return found;
}

describe('PendingChangesDialog', () => {
  it('lists each intention with its item, action and state', () => {
    const intents = [
      updateIntent(),
      updateIntent({
        id: 'intent-2',
        kind: 'item.delete',
        payload: { id: 5 },
        status: 'failed',
        error: 'No se puede eliminar',
      }),
      updateIntent({
        id: 'intent-3',
        status: 'conflict',
        error: 'Stale version',
        current: {
          id: 5,
          label: 'Theirs',
          icon: '',
          children: [],
          attributes: '{"Brand":"Pearl"}',
          updatedAt: '2026-12-29T13:00:00.000Z',
        },
      }),
    ];
    const wrapper = mountDialog(intents);
    const text = wrapper.text();

    expect(text).toContain('Cambios pendientes');
    expect(text).toContain('(3)');
    expect(text).toContain('Mine');
    expect(text).toContain('Editar ítem');
    expect(text).toContain('Pendiente');
    expect(text).toContain('Eliminar ítem');
    expect(text).toContain('Error');
    expect(text).toContain('No se puede eliminar');
    expect(text).toContain('Conflicto');
    expect(text).toContain('Reintentar');
    expect(text).toContain('Descartar');
    expect(text).toContain('Sobrescribir con mis cambios');
    expect(text).toContain('Quedarme con la versión del servidor');
    expect(text).toContain('Ver diferencias');
  });

  it('emits retry and discard for a pending or failed intention', async () => {
    const wrapper = mountDialog([updateIntent({ id: 'intent-9' })]);

    await button(wrapper, 'Reintentar').trigger('click');
    await button(wrapper, 'Descartar').trigger('click');

    expect(wrapper.emitted('retry')).toEqual([['intent-9']]);
    expect(wrapper.emitted('discard')).toEqual([['intent-9']]);
  });

  it('emits both conflict resolutions and reveals the differences', async () => {
    const wrapper = mountDialog([
      updateIntent({
        id: 'intent-c',
        status: 'conflict',
        current: {
          id: 5,
          label: 'Theirs',
          icon: '',
          children: [],
          attributes: '{"Brand":"Pearl"}',
          updatedAt: '2026-12-29T13:00:00.000Z',
        },
      }),
    ]);

    await button(wrapper, 'Sobrescribir con mis cambios').trigger('click');
    await button(wrapper, 'Quedarme con la versión del servidor').trigger('click');
    await button(wrapper, 'Ver diferencias').trigger('click');

    expect(wrapper.emitted('resolve')).toEqual([
      ['intent-c', 'mine'],
      ['intent-c', 'theirs'],
    ]);
    const text = wrapper.text();
    expect(text).toContain('Mis cambios');
    expect(text).toContain('Versión del servidor');
    expect(text).toContain('Nombre: Mine');
    expect(text).toContain('Nombre: Theirs');
    expect(text).toContain('Brand: DW');
    expect(text).toContain('Brand: Pearl');
  });

  it('shows the empty state and the paused login message', () => {
    const wrapper = mountDialog([], { pausedEmail: 'alice@imc.test' });

    expect(wrapper.text()).toContain('No hay cambios pendientes.');
    expect(wrapper.text()).toContain('Volvé a iniciar sesión como alice@imc.test');
  });

  it('emits clear, sync and close', async () => {
    const wrapper = mountDialog([updateIntent()]);

    await button(wrapper, 'Vaciar cola').trigger('click');
    await button(wrapper, 'Sincronizar').trigger('click');
    await wrapper.find('button[aria-label="Cerrar"]').trigger('click');

    expect(wrapper.emitted('clear')).toHaveLength(1);
    expect(wrapper.emitted('sync')).toHaveLength(1);
    expect(wrapper.emitted('update:modelValue')).toEqual([[false]]);
  });
});

import { defineComponent, h } from 'vue';
import { describe, expect, it } from 'vitest';
import { mount } from '@vue/test-utils';
import ConnectionIndicator from './ConnectionIndicator.vue';
import { formatTimestamp } from '../services/utilities';

const QIcon = defineComponent({
  name: 'QIcon',
  props: { name: { type: String, default: '' } },
  setup(props) {
    return () => h('i', { class: 'q-icon-stub', 'data-icon': props.name });
  },
});

function mountIndicator(props: {
  online: boolean;
  snapshotAt?: string | null;
  pendingCount?: number;
  pausedEmail?: string | null;
}) {
  return mount(ConnectionIndicator, {
    props,
    global: { stubs: { QIcon } },
  });
}

describe('ConnectionIndicator', () => {
  it('shows online when connected with nothing pending', () => {
    const wrapper = mountIndicator({ online: true });

    expect(wrapper.text()).toContain('En línea');
    expect(wrapper.attributes('data-state')).toBe('online');
  });

  it('shows the snapshot date when offline', () => {
    const snapshot = '2026-12-29T12:34:56.000Z';
    const wrapper = mountIndicator({ online: false, snapshotAt: snapshot });

    expect(wrapper.text()).toContain(`Sin conexión · datos del ${formatTimestamp(snapshot)}`);
    expect(wrapper.attributes('data-state')).toBe('offline');
  });

  it('asks to connect once when offline without a snapshot', () => {
    const wrapper = mountIndicator({ online: false, snapshotAt: null });

    expect(wrapper.text()).toContain('Sin conexión · sin datos cargados');
  });

  it('shows the pending count with Spanish pluralization', () => {
    const plural = mountIndicator({ online: true, pendingCount: 3 });
    expect(plural.text()).toContain('3 cambios pendientes');
    expect(plural.attributes('data-state')).toBe('pending');
    expect(plural.attributes('aria-label')).toContain('3 cambios pendientes');

    const single = mountIndicator({ online: true, pendingCount: 1 });
    expect(single.text()).toContain('1 cambio pendiente');
  });

  it('shows the paused login message', () => {
    const wrapper = mountIndicator({
      online: true,
      pausedEmail: 'alice@imc.test',
      pendingCount: 2,
    });

    expect(wrapper.text()).toContain('Volvé a iniciar sesión como alice@imc.test');
    expect(wrapper.attributes('data-state')).toBe('paused');
  });

  it('opens the pending dialog when clicked', async () => {
    const wrapper = mountIndicator({ online: true, pendingCount: 1 });

    await wrapper.find('button').trigger('click');

    expect(wrapper.emitted('open-pending')).toHaveLength(1);
  });
});

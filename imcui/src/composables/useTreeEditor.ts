import { computed, nextTick, ref, type Ref } from 'vue';
import { useQuasar } from 'quasar';
import { useFeedback } from './useFeedback';

export interface TreeEntry {
  id: number;
  label: string;
  icon?: string;
  children: TreeEntry[];
  parentId?: number | null | undefined;
  attachmentCount?: number | undefined;
  attributes?: string | null | undefined;
  match?: { code: string; value: string } | null;
  hit?: boolean;
  updatedAt?: string | null | undefined;
  pending?: boolean | undefined;
}

export interface FlatEntry {
  id: number;
  label: string;
  hierarchicalLabel: string;
  depth: number;
}

export interface TreeService<T extends TreeEntry> {
  getAll(): Promise<{ tree: T[]; panels: T[] }>;
  create(item: T): Promise<unknown>;
  update(id: number, item: T): Promise<unknown>;
  delete(id: number): Promise<unknown>;
}

export interface TreeEditorOptions<T extends TreeEntry> {
  service: TreeService<T>;
  addNew: () => T;
  blank: () => T;
  flatten: (nodes: T[]) => FlatEntry[];
  emptyMessage: string;
  deleteHint: string;
  splitter?: number;
  onSelect?: (entry: T) => void | Promise<void>;
  onDuplicate?: (source: T) => void;
  onReset?: () => void;
  beforeSave?: (entry: T) => void;
  afterSave?: (id: number) => void | Promise<void>;
  validate?: (entry: T) => string | null;
  dirtySnapshot?: (entry: T) => string;
}

export function useTreeEditor<T extends TreeEntry>(options: TreeEditorOptions<T>) {
  const feedback = useFeedback();
  const $q = useQuasar();

  const tree = ref([]) as Ref<T[]>;
  const panels = ref([]) as Ref<T[]>;
  const treeItem = ref(options.blank()) as Ref<T>;
  const splitterModel = ref(options.splitter ?? 40);
  const selected = ref(-1);
  const expanded = ref<number[]>([]);
  const loading = ref(false);
  const saving = ref(false);
  const treeVersion = ref(0);
  const showMobileDialog = ref(false);

  const currentSnapshot = computed(() =>
    options.dirtySnapshot ? options.dirtySnapshot(treeItem.value) : JSON.stringify(treeItem.value),
  );
  const cleanSnapshot = ref<string | null>(null);
  const isDirty = computed(
    () => cleanSnapshot.value !== null && currentSnapshot.value !== cleanSnapshot.value,
  );

  function markClean() {
    cleanSnapshot.value = currentSnapshot.value;
    void nextTick(() => {
      cleanSnapshot.value = currentSnapshot.value;
    });
  }

  function collectExpandable(nodes: TreeEntry[], acc: number[] = []): number[] {
    for (const node of nodes) {
      const children = node.children ?? [];
      if (children.length > 0) {
        acc.push(node.id);
        collectExpandable(children, acc);
      }
    }
    return acc;
  }

  function findById(nodes: TreeEntry[], id: number): TreeEntry | undefined {
    for (const node of nodes) {
      if (node.id === id) return node;
      const found = findById(node.children ?? [], id);
      if (found) return found;
    }
    return undefined;
  }

  async function loadData() {
    loading.value = true;
    try {
      const response = await options.service.getAll();
      tree.value = response?.tree ?? [];
      panels.value = [...(response?.panels ?? []), options.addNew()];
    } catch (error) {
      feedback.error(error, 'No se pudieron cargar los datos');
    } finally {
      loading.value = false;
      expanded.value = collectExpandable(tree.value);
      treeVersion.value += 1;
    }
  }

  async function selectData(id: number) {
    const node = findById(tree.value, id);
    if (node) {
      treeItem.value = Object.assign(options.blank(), node);
      await options.onSelect?.(treeItem.value);
      markClean();
    }
    if ($q.screen.lt.md) {
      showMobileDialog.value = true;
    }
  }

  function resetTreeItem() {
    treeItem.value = options.blank();
    selected.value = 0;
    options.onReset?.();
    markClean();
  }

  function createEntry() {
    resetTreeItem();
    if ($q.screen.lt.md) {
      showMobileDialog.value = true;
    }
  }

  function createChildEntry() {
    const parentId = treeItem.value.id;
    if (parentId === 0) return;
    createEntry();
    treeItem.value.parentId = parentId;
    markClean();
  }

  function duplicateEntry() {
    const source = treeItem.value;
    if (source.id === 0) return;
    createEntry();
    treeItem.value.parentId = source.parentId ?? null;
    treeItem.value.label = `${source.label} (copy)`;
    treeItem.value.icon = source.icon ?? '';
    options.onDuplicate?.(source);
  }

  async function sendTreeItem(): Promise<boolean> {
    const id = treeItem.value.id;
    const problem = options.validate?.(treeItem.value) ?? null;
    if (problem) {
      feedback.error(problem);
      return false;
    }
    saving.value = true;
    try {
      options.beforeSave?.(treeItem.value);
      let savedId = id;
      if (id !== 0) {
        await options.service.update(id, treeItem.value);
        feedback.success('Registro actualizado');
      } else {
        const created = (await options.service.create(treeItem.value)) as
          { id?: number } | undefined;
        savedId = typeof created?.id === 'number' ? created.id : 0;
        feedback.success('Registro creado');
      }
      await options.afterSave?.(savedId);
      resetTreeItem();
      await loadData();
      return true;
    } catch (error) {
      feedback.error(error, 'No se pudieron guardar los cambios');
      return false;
    } finally {
      saving.value = false;
    }
  }

  async function submitDialog(): Promise<boolean> {
    if (await sendTreeItem()) {
      showMobileDialog.value = false;
      return true;
    }
    return false;
  }

  async function deleteTreeItem() {
    const id = treeItem.value.id;
    if (id === 0) return;
    const confirmed = await feedback.confirmDelete(
      `¿Eliminar «${treeItem.value.label || id}»? ${options.deleteHint}`,
    );
    if (!confirmed) return;
    try {
      await options.service.delete(id);
      feedback.success('Registro eliminado');
      resetTreeItem();
      await loadData();
    } catch (error) {
      feedback.error(error, 'No se pudo eliminar el registro');
    }
  }

  function parentOptions(): {
    value: number | null;
    label: string;
    displayLabel: string;
    depth: number;
  }[] {
    return options
      .flatten(tree.value)
      .filter((entry) => entry.id != treeItem.value.id || treeItem.value.id === 0)
      .map((entry) => ({
        value: entry.id === 0 ? null : entry.id,
        label: entry.id === 0 ? 'Sin padre' : entry.hierarchicalLabel,
        displayLabel: `${'  '.repeat(entry.depth)}${entry.label}`,
        depth: entry.depth,
      }));
  }

  const labelRule = (value: string) =>
    (value && value.trim().length > 0) || 'El nombre es obligatorio';

  return {
    tree,
    panels,
    treeItem,
    splitterModel,
    selected,
    expanded,
    loading,
    saving,
    treeVersion,
    showMobileDialog,
    isDirty,
    markClean,
    emptyMessage: options.emptyMessage,
    labelRule,
    loadData,
    selectData,
    resetTreeItem,
    createEntry,
    createChildEntry,
    duplicateEntry,
    sendTreeItem,
    submitDialog,
    deleteTreeItem,
    parentOptions,
  };
}

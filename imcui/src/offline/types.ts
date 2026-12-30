import type { Attachment } from '../services/attachment';
import type { Constants } from '../services/constants';
import type { Item } from '../services/items';

export interface CachedItem {
  id: number;
  orgId: string;
  label: string;
  icon: string;
  parentId: number | null;
  attributes?: string | null | undefined;
  attachments?: Attachment[] | undefined;
  attachmentCount?: number | undefined;
  updatedAt?: string | null | undefined;
  pending?: boolean | undefined;
  order?: number | undefined;
}

export interface CachedConstant {
  id: number;
  orgId: string;
  code?: string | null | undefined;
  label: string;
  icon: string;
  group?: string | undefined;
  sortOrder: number;
  parentId: number | null;
  description?: string | undefined;
  dataType?: string | null | undefined;
  updatedAt?: string | null | undefined;
  pending?: boolean | undefined;
  order?: number | undefined;
}

export interface SyncLease {
  owner: string;
  expiresAt: number;
}

export interface MetaRecord {
  id: 'current';
  orgId?: string | undefined;
  userId?: string | undefined;
  role?: string | undefined;
  email?: string | undefined;
  snapshotAt?: string | null | undefined;
  tempCounter?: number | undefined;
  pausedEmail?: string | null | undefined;
  syncLease?: SyncLease | undefined;
}

export type IntentKind =
  | 'item.create'
  | 'item.update'
  | 'item.delete'
  | 'item.moveChildren'
  | 'item.detachChild'
  | 'item.activate'
  | 'constant.create';

export type IntentStatus = 'pending' | 'failed' | 'conflict';

export interface ItemCreatePayload {
  item: Item;
}

export interface ItemUpdatePayload {
  id: number;
  item: Item;
}

export interface ItemIdPayload {
  id: number;
}

export interface MoveChildrenPayload {
  parentId: number;
  ids: number[];
}

export interface DetachChildPayload {
  parentId: number;
  childId: number;
}

export interface ConstantCreatePayload {
  constant: Constants;
}

export type IntentPayload =
  | ItemCreatePayload
  | ItemUpdatePayload
  | ItemIdPayload
  | MoveChildrenPayload
  | DetachChildPayload
  | ConstantCreatePayload;

export interface OutboxIntent {
  id: string;
  seq?: number | undefined;
  orgId: string;
  userId: string;
  createdAt: string;
  kind: IntentKind;
  payload: IntentPayload;
  expectedUpdatedAt?: string | undefined;
  tempId?: number | undefined;
  status: IntentStatus;
  error?: string | undefined;
  current?: Item | undefined;
  previous?: unknown;
}

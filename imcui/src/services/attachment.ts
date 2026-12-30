import { api, isNetworkError } from './api';
import {
  OfflineDataError,
  isBrowserOnline,
  markServerReachable,
  markServerUnreachable,
  readCachedAttachments,
  updateCachedItemAttachments,
} from '../offline';

export interface Attachment {
  id: number;
  itemId: number;
  type?: string | null;
  fileName?: string | null;
  filePath?: string | null;
  thumbnailBase64?: string | null;
  uploadBase64?: string | null;
  attributes?: string | null;
}

async function readAttachmentsFromCache(itemId: number): Promise<Attachment[]> {
  const cached = await readCachedAttachments(itemId);
  if (cached === undefined) {
    throw new OfflineDataError('Sin conexión y sin datos cargados para los adjuntos de este ítem.');
  }
  return cached;
}

export const attachmentsService = {
  getAll(): Promise<Attachment[]> {
    return api.get<Attachment[]>('/attachment');
  },

  getById(id: number): Promise<Attachment> {
    return api.get<Attachment>(`/attachment/${id}`);
  },

  async getAllByItemId(id: number): Promise<Attachment[]> {
    if (id < 0) return readAttachmentsFromCache(id);
    if (!isBrowserOnline()) {
      markServerUnreachable();
      return readAttachmentsFromCache(id);
    }
    try {
      const rows = await api.get<Attachment[]>(`/attachment/item/${id}`);
      markServerReachable();
      if (Array.isArray(rows)) {
        try {
          await updateCachedItemAttachments(id, rows);
        } catch {
          return rows;
        }
      }
      return rows;
    } catch (error) {
      if (isNetworkError(error)) {
        markServerUnreachable();
        return readAttachmentsFromCache(id);
      }
      throw error;
    }
  },

  create(attachment: Attachment): Promise<Attachment> {
    return api.post<Attachment>('/attachment', attachment);
  },

  upload(itemId: number, file: File, type?: string | null): Promise<Attachment> {
    const form = new FormData();
    form.append('itemId', String(itemId));
    if (type) form.append('type', type);
    form.append('fileName', file.name);
    form.append('file', file, file.name);
    return api.postForm<Attachment>('/attachment/upload', form);
  },

  delete(id: number): Promise<void> {
    return api.delete<void>(`/attachment/${id}`);
  },

  fetchFile(id: number): Promise<Blob> {
    return api.getBlob(`/attachment/${id}/file`);
  },
};

import { api } from './api';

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

export const attachmentsService = {
  getAll(): Promise<Attachment[]> {
    return api.get<Attachment[]>('/attachment');
  },

  getById(id: number): Promise<Attachment> {
    return api.get<Attachment>(`/attachment/${id}`);
  },

  getAllByItemId(id: number): Promise<Attachment[]> {
    return api.get<Attachment[]>(`/attachment/item/${id}`);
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

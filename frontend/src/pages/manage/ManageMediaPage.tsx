import { useRef } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import {
  useGetManageMediaQuery,
  useUploadManageMediaMutation,
  useDeleteManageMediaMutation,
  useSetManageCoverMediaMutation,
} from '../../features/manage/manageApi';

export default function ManageMediaPage() {
  const { venueId = '' } = useParams<{ venueId: string }>();
  const { t } = useTranslation();
  const { data: media, isLoading } = useGetManageMediaQuery(venueId);
  const [upload, { isLoading: isUploading }] = useUploadManageMediaMutation();
  const [deleteMedia] = useDeleteManageMediaMutation();
  const [setCover] = useSetManageCoverMediaMutation();
  const fileInput = useRef<HTMLInputElement>(null);

  const onFileSelected = async (file: File | undefined) => {
    if (!file) return;
    await upload({ id: venueId, file }).unwrap();
    if (fileInput.current) fileInput.current.value = '';
  };

  if (isLoading) return <div>{t('common.loading')}</div>;

  return (
    <div>
      <input
        ref={fileInput}
        type="file"
        accept="image/*,video/*"
        disabled={isUploading}
        onChange={(e) => onFileSelected(e.target.files?.[0])}
        className="mb-4 block text-sm"
      />
      <div className="grid grid-cols-3 gap-2 sm:grid-cols-4">
        {media?.map((m) => (
          <div key={m.id} className="relative">
            {m.type === 'video' ? (
              <video src={m.url} className="h-24 w-full rounded object-cover" muted />
            ) : (
              <img src={m.url} alt="" loading="lazy" className="h-24 w-full rounded object-cover" />
            )}
            {m.isCover && <span className="absolute left-1 top-1 rounded bg-purple-600 px-1 text-xs text-white">{t('manage.media.cover')}</span>}
            <div className="mt-1 flex justify-between text-xs">
              {!m.isCover && (
                <button onClick={() => setCover({ id: venueId, mediaId: m.id })} className="text-purple-600">
                  {t('manage.media.setCover')}
                </button>
              )}
              <button onClick={() => deleteMedia({ id: venueId, mediaId: m.id })} className="text-red-600">
                {t('manage.media.delete')}
              </button>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

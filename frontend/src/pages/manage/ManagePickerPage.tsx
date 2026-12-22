import { useTranslation } from 'react-i18next';
import { Link } from 'react-router-dom';
import { useGetMyManagedVenuesQuery } from '../../features/manage/manageApi';

export default function ManagePickerPage() {
  const { t } = useTranslation();
  const { data: venues, isLoading } = useGetMyManagedVenuesQuery();

  if (isLoading) return <div className="p-6">{t('common.loading')}</div>;

  return (
    <div className="mx-auto max-w-md p-6">
      <h1 className="mb-4 text-xl font-semibold">{t('manage.pickerTitle')}</h1>
      {!venues || venues.length === 0 ? (
        <p className="text-sm text-gray-500">{t('manage.noVenues')}</p>
      ) : (
        <ul className="space-y-2">
          {venues.map((v) => (
            <li key={v.id}>
              <Link to={`/manage/${v.id}`} className="flex items-center justify-between rounded border p-3 hover:bg-gray-50">
                <span>{v.name}</span>
                <span className="text-xs text-gray-500">{v.status}</span>
              </Link>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}

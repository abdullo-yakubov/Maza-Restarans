import { useState } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import {
  useGetManageSubscriptionQuery,
  useGetManageCampaignsQuery,
  useCreateManageCampaignMutation,
  useCancelManageCampaignMutation,
  useGetManagePromotionsQuery,
  useCreateManagePromotionMutation,
  useDeleteManagePromotionMutation,
  type CreateCampaignPayload,
  type UpsertPromotionPayload,
} from '../../features/manage/manageApi';

const EMPTY: CreateCampaignPayload = { type: 'top_listing', budget: 0, startsAt: new Date().toISOString().slice(0, 16), endsAt: '' };

const EMPTY_PROMOTION: UpsertPromotionPayload = {
  titleRu: '', titleTj: '', titleEn: '', description: null, discountPercent: null,
  startsAt: new Date().toISOString().slice(0, 16), endsAt: null, isActive: true,
};

export default function ManagePromotionPage() {
  const { venueId = '' } = useParams<{ venueId: string }>();
  const { t } = useTranslation();
  const { data: subscription } = useGetManageSubscriptionQuery(venueId);
  const { data: campaigns } = useGetManageCampaignsQuery(venueId);
  const [createCampaign, { isLoading: isCreating }] = useCreateManageCampaignMutation();
  const [cancelCampaign] = useCancelManageCampaignMutation();
  const [form, setForm] = useState<CreateCampaignPayload>(EMPTY);

  const { data: promotions } = useGetManagePromotionsQuery(venueId);
  const [createPromotion, { isLoading: isCreatingPromotion }] = useCreateManagePromotionMutation();
  const [deletePromotion] = useDeleteManagePromotionMutation();
  const [promotionForm, setPromotionForm] = useState<UpsertPromotionPayload>(EMPTY_PROMOTION);

  const submitPromotion = async () => {
    await createPromotion({
      id: venueId,
      body: { ...promotionForm, startsAt: new Date(promotionForm.startsAt).toISOString(), endsAt: promotionForm.endsAt ? new Date(promotionForm.endsAt).toISOString() : null },
    }).unwrap();
    setPromotionForm(EMPTY_PROMOTION);
  };

  const submit = async () => {
    await createCampaign({
      id: venueId,
      body: { ...form, endsAt: form.endsAt ? new Date(form.endsAt).toISOString() : null, startsAt: new Date(form.startsAt).toISOString() },
    }).unwrap();
    setForm(EMPTY);
  };

  return (
    <div className="space-y-4">
      {subscription && (
        <div className="rounded border p-3 text-sm">
          <span className="font-medium">{t('manage.promotion.plan')}: </span>
          {subscription.plan} · {subscription.status}
        </div>
      )}

      <div className="space-y-2 rounded border p-3">
        <select
          className="w-full rounded border px-2 py-1 text-sm"
          value={form.type}
          onChange={(e) => setForm({ ...form, type: e.target.value })}
        >
          <option value="top_listing">{t('manage.promotion.requestTopListing')}</option>
          <option value="banner">{t('manage.promotion.requestBanner')}</option>
        </select>
        <input
          type="number"
          className="w-full rounded border px-2 py-1 text-sm"
          placeholder={t('manage.promotion.budget')}
          value={form.budget}
          onChange={(e) => setForm({ ...form, budget: Number(e.target.value) })}
        />
        <input
          type="datetime-local"
          className="w-full rounded border px-2 py-1 text-sm"
          value={form.startsAt}
          onChange={(e) => setForm({ ...form, startsAt: e.target.value })}
        />
        <input
          type="datetime-local"
          className="w-full rounded border px-2 py-1 text-sm"
          value={form.endsAt ?? ''}
          onChange={(e) => setForm({ ...form, endsAt: e.target.value })}
        />
        <button className="rounded bg-purple-600 px-3 py-1.5 text-sm text-white disabled:opacity-50" disabled={isCreating} onClick={submit}>
          {t('manage.promotion.create')}
        </button>
      </div>

      <ul className="space-y-2">
        {campaigns?.map((c) => (
          <li key={c.id} className="rounded border p-2 text-sm">
            <div className="flex items-center justify-between">
              <span>
                {c.type} · {c.status} · {c.budget}
              </span>
              {c.status === 'pending' && (
                <button className="text-xs text-red-600" onClick={() => cancelCampaign({ id: venueId, campaignId: c.id })}>
                  {t('manage.promotion.cancel')}
                </button>
              )}
            </div>
            <div className="text-xs text-gray-500">
              {t('manage.promotion.impressions')}: {c.impressions} · {t('manage.promotion.clicks')}: {c.clicks}
            </div>
          </li>
        ))}
        {(!campaigns || campaigns.length === 0) && <p className="text-sm text-gray-500">{t('manage.promotion.empty')}</p>}
      </ul>

      <h3 className="font-medium">{t('manage.promotion.venuePromotions')}</h3>
      <div className="space-y-2 rounded border p-3">
        <input
          className="w-full rounded border px-2 py-1 text-sm"
          placeholder={t('manage.promotion.titleRu')}
          value={promotionForm.titleRu}
          onChange={(e) => setPromotionForm({ ...promotionForm, titleRu: e.target.value })}
        />
        <input
          className="w-full rounded border px-2 py-1 text-sm"
          placeholder={t('manage.promotion.titleTj')}
          value={promotionForm.titleTj}
          onChange={(e) => setPromotionForm({ ...promotionForm, titleTj: e.target.value })}
        />
        <input
          className="w-full rounded border px-2 py-1 text-sm"
          placeholder={t('manage.promotion.titleEn')}
          value={promotionForm.titleEn}
          onChange={(e) => setPromotionForm({ ...promotionForm, titleEn: e.target.value })}
        />
        <input
          className="w-full rounded border px-2 py-1 text-sm"
          placeholder={t('manage.promotion.description')}
          value={promotionForm.description ?? ''}
          onChange={(e) => setPromotionForm({ ...promotionForm, description: e.target.value || null })}
        />
        <input
          type="number"
          className="w-full rounded border px-2 py-1 text-sm"
          placeholder={t('manage.promotion.discountPercent')}
          value={promotionForm.discountPercent ?? ''}
          onChange={(e) => setPromotionForm({ ...promotionForm, discountPercent: e.target.value ? Number(e.target.value) : null })}
        />
        <input
          type="datetime-local"
          className="w-full rounded border px-2 py-1 text-sm"
          value={promotionForm.startsAt}
          onChange={(e) => setPromotionForm({ ...promotionForm, startsAt: e.target.value })}
        />
        <input
          type="datetime-local"
          className="w-full rounded border px-2 py-1 text-sm"
          value={promotionForm.endsAt ?? ''}
          onChange={(e) => setPromotionForm({ ...promotionForm, endsAt: e.target.value || null })}
        />
        <button className="rounded bg-purple-600 px-3 py-1.5 text-sm text-white disabled:opacity-50" disabled={isCreatingPromotion} onClick={submitPromotion}>
          {t('manage.promotion.createPromotion')}
        </button>
      </div>

      <ul className="space-y-2">
        {promotions?.map((p) => (
          <li key={p.id} className="rounded border p-2 text-sm">
            <div className="flex items-center justify-between">
              <span>
                {p.titleRu} {p.discountPercent ? `· -${p.discountPercent}%` : ''} · {p.isActive ? t('manage.promotion.active') : t('manage.promotion.inactive')}
              </span>
              <button className="text-xs text-red-600" onClick={() => deletePromotion({ id: venueId, promotionId: p.id })}>
                {t('manage.promotion.delete')}
              </button>
            </div>
          </li>
        ))}
        {(!promotions || promotions.length === 0) && <p className="text-sm text-gray-500">{t('manage.promotion.noPromotions')}</p>}
      </ul>
    </div>
  );
}

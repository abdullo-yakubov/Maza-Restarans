import { useTranslation } from 'react-i18next';
import {
  useGetAdminSubscriptionsQuery,
  useUpdateAdminSubscriptionMutation,
  useGetAdminCampaignsQuery,
  useUpdateAdminCampaignStatusMutation,
} from '../../features/admin/adminApi';

const PLANS = ['basic', 'pro', 'premium'];
const SUB_STATUSES = ['active', 'expired', 'cancelled'];
const CAMPAIGN_STATUSES = ['pending', 'approved', 'rejected', 'cancelled'];

export default function AdminBillingPage() {
  const { t } = useTranslation();
  const { data: subscriptions, isLoading: loadingSubs } = useGetAdminSubscriptionsQuery({});
  const [updateSubscription] = useUpdateAdminSubscriptionMutation();
  const { data: campaigns, isLoading: loadingCampaigns } = useGetAdminCampaignsQuery({});
  const [updateCampaignStatus] = useUpdateAdminCampaignStatusMutation();

  return (
    <div className="space-y-6">
      <section>
        <h2 className="mb-2 text-sm font-semibold">{t('admin.billing.subscriptions')}</h2>
        {loadingSubs ? (
          <div>{t('common.loading')}</div>
        ) : (
          <ul className="space-y-2">
            {subscriptions?.items.map((s) => (
              <li key={s.id} className="flex items-center justify-between rounded border p-2 text-sm">
                <span>
                  {s.venueName} · {s.plan} · {s.status}
                </span>
                <div className="flex gap-1">
                  <select
                    className="rounded border px-1 py-0.5 text-xs"
                    value={s.plan}
                    onChange={(e) => updateSubscription({ id: s.id, plan: e.target.value, status: s.status, expiresAt: s.expiresAt })}
                  >
                    {PLANS.map((p) => (
                      <option key={p} value={p}>{p}</option>
                    ))}
                  </select>
                  <select
                    className="rounded border px-1 py-0.5 text-xs"
                    value={s.status}
                    onChange={(e) => updateSubscription({ id: s.id, plan: s.plan, status: e.target.value, expiresAt: s.expiresAt })}
                  >
                    {SUB_STATUSES.map((st) => (
                      <option key={st} value={st}>{st}</option>
                    ))}
                  </select>
                </div>
              </li>
            ))}
            {(!subscriptions || subscriptions.items.length === 0) && <p className="text-sm text-gray-500">{t('admin.billing.empty')}</p>}
          </ul>
        )}
      </section>

      <section>
        <h2 className="mb-2 text-sm font-semibold">{t('admin.billing.campaigns')}</h2>
        {loadingCampaigns ? (
          <div>{t('common.loading')}</div>
        ) : (
          <ul className="space-y-2">
            {campaigns?.items.map((c) => (
              <li key={c.id} className="flex items-center justify-between rounded border p-2 text-sm">
                <span>
                  {c.venueName} · {c.type} · {c.status} · {c.budget} · {t('manage.promotion.impressions')}: {c.impressions} · {t('manage.promotion.clicks')}: {c.clicks}
                </span>
                <select
                  className="rounded border px-1 py-0.5 text-xs"
                  value={c.status}
                  onChange={(e) => updateCampaignStatus({ id: c.id, status: e.target.value })}
                >
                  {CAMPAIGN_STATUSES.map((st) => (
                    <option key={st} value={st}>{st}</option>
                  ))}
                </select>
              </li>
            ))}
            {(!campaigns || campaigns.items.length === 0) && <p className="text-sm text-gray-500">{t('admin.billing.empty')}</p>}
          </ul>
        )}
      </section>
    </div>
  );
}

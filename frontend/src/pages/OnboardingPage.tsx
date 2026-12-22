import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useNavigate } from 'react-router-dom';
import { useUpdatePreferencesMutation, useUpdateMeMutation } from '../features/auth/authApi';
import { useGetCitiesQuery } from '../features/catalog/geoApi';

const CUISINES = [
  { id: 1, code: 'tajik' },
  { id: 2, code: 'uzbek' },
  { id: 3, code: 'european' },
  { id: 4, code: 'asian' },
  { id: 5, code: 'fastfood' },
  { id: 6, code: 'coffee' },
];

const INTRO_SLIDES = ['intro1', 'intro2', 'intro3'] as const;

export default function OnboardingPage() {
  const { t, i18n } = useTranslation();
  const navigate = useNavigate();
  const [screen, setScreen] = useState(0);
  const [cuisineIds, setCuisineIds] = useState<number[]>([]);
  const [spicy, setSpicy] = useState(false);
  const [budget, setBudget] = useState<[number, number]>([30, 150]);
  const [allergies, setAllergies] = useState('');
  const [cityId, setCityId] = useState<number | null>(null);

  const { data: cities } = useGetCitiesQuery();
  const [updatePreferences, { isLoading }] = useUpdatePreferencesMutation();
  const [updateMe] = useUpdateMeMutation();

  const cityName = (c: { nameRu: string; nameTj: string; nameEn: string }) => {
    if (i18n.language === 'tj') return c.nameTj;
    if (i18n.language === 'en') return c.nameEn;
    return c.nameRu;
  };

  const toggleCuisine = (id: number) =>
    setCuisineIds((prev) => (prev.includes(id) ? prev.filter((c) => c !== id) : [...prev, id]));

  const isIntro = screen < INTRO_SLIDES.length;

  const finish = async () => {
    await updatePreferences({
      cuisineIds,
      spicyLevel: spicy ? 4 : 1,
      budgetMin: budget[0],
      budgetMax: budget[1],
      allergies: allergies ? allergies.split(',').map((a) => a.trim()).filter(Boolean) : [],
    }).unwrap();
    if (cityId) {
      await updateMe({ defaultCityId: cityId }).unwrap().catch(() => undefined);
    }
    navigate('/', { replace: true });
  };

  if (isIntro) {
    const key = INTRO_SLIDES[screen];
    return (
      <div className="flex min-h-screen flex-col items-center justify-center bg-gray-50 p-6 text-center">
        <h2 className="mb-4 text-2xl font-semibold">{t(`onboarding.${key}.title`)}</h2>
        <p className="mb-8 max-w-md text-gray-600">{t(`onboarding.${key}.text`)}</p>
        <button className="rounded bg-purple-600 px-6 py-2 text-white" onClick={() => setScreen(screen + 1)}>
          {screen === INTRO_SLIDES.length - 1 ? t('onboarding.start') : t('onboarding.next')}
        </button>
      </div>
    );
  }

  return (
    <div className="mx-auto min-h-screen max-w-md p-6">
      <h2 className="mb-4 text-xl font-semibold">{t('onboarding.preferences.title')}</h2>

      <p className="mb-2 text-sm text-gray-600">{t('onboarding.preferences.cuisines')}</p>
      <div className="mb-4 flex flex-wrap gap-2">
        {CUISINES.map((c) => (
          <button
            key={c.id}
            onClick={() => toggleCuisine(c.id)}
            className={`rounded-full border px-3 py-1 text-sm ${cuisineIds.includes(c.id) ? 'bg-purple-600 text-white' : 'text-gray-700'}`}
          >
            {t(`cuisines.${c.code}`)}
          </button>
        ))}
      </div>

      <label className="mb-4 flex items-center gap-2 text-sm">
        <input type="checkbox" checked={spicy} onChange={(e) => setSpicy(e.target.checked)} />
        {t('onboarding.preferences.spicy')}
      </label>

      <p className="mb-1 text-sm text-gray-600">{t('onboarding.preferences.budget')}</p>
      <div className="mb-4 flex items-center gap-2">
        <input
          type="number"
          className="w-20 rounded border px-2 py-1"
          value={budget[0]}
          onChange={(e) => setBudget([Number(e.target.value), budget[1]])}
        />
        <span>—</span>
        <input
          type="number"
          className="w-20 rounded border px-2 py-1"
          value={budget[1]}
          onChange={(e) => setBudget([budget[0], Number(e.target.value)])}
        />
      </div>

      <label className="mb-1 block text-sm text-gray-600">{t('onboarding.preferences.allergies')}</label>
      <input
        className="mb-4 w-full rounded border px-3 py-2"
        value={allergies}
        onChange={(e) => setAllergies(e.target.value)}
        placeholder={t('onboarding.preferences.allergiesPlaceholder')}
      />

      {cities && cities.length > 0 && (
        <>
          <label className="mb-1 block text-sm text-gray-600">{t('onboarding.preferences.city')}</label>
          <select
            className="mb-6 w-full rounded border px-3 py-2"
            value={cityId ?? ''}
            onChange={(e) => setCityId(e.target.value ? Number(e.target.value) : null)}
          >
            <option value="">{t('search.anyOption')}</option>
            {cities.map((c) => (
              <option key={c.id} value={c.id}>
                {cityName(c)}
              </option>
            ))}
          </select>
        </>
      )}

      <button className="w-full rounded bg-purple-600 py-2 text-white disabled:opacity-50" disabled={isLoading} onClick={finish}>
        {t('onboarding.finish')}
      </button>
    </div>
  );
}

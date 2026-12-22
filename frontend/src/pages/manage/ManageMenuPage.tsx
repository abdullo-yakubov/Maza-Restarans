import { useState } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useGetVenueMenuQuery } from '../../features/catalog/venuesApi';
import { useUpdateManageMenuMutation, type MenuCategoryUpsert } from '../../features/manage/manageApi';

export default function ManageMenuPage() {
  const { venueId = '' } = useParams<{ venueId: string }>();
  const { t } = useTranslation();
  const { data: menu, isLoading } = useGetVenueMenuQuery(venueId);
  const [updateMenu, { isLoading: isSaving, isSuccess }] = useUpdateManageMenuMutation();
  const [categories, setCategories] = useState<MenuCategoryUpsert[]>([]);
  const [syncedMenu, setSyncedMenu] = useState(menu);

  // Seed editable categories once `menu` first resolves (or changes identity), without a
  // render+effect+render round trip — see https://react.dev/learn/you-might-not-need-an-effect
  if (menu !== syncedMenu) {
    setSyncedMenu(menu);
    if (menu) {
      setCategories(
        menu.map((c) => ({
          id: c.categoryId,
          nameRu: c.nameRu,
          nameTj: c.nameTj,
          nameEn: c.nameEn,
          sortOrder: 0,
          items: c.items.map((i) => ({ id: i.id, name: i.name, description: i.description, price: i.price, isAvailable: true, isHalal: i.isHalal })),
        })),
      );
    }
  }

  if (isLoading) return <div>{t('common.loading')}</div>;

  const addCategory = () => setCategories((prev) => [...prev, { nameRu: 'Новая категория', nameTj: '', nameEn: '', sortOrder: prev.length, items: [] }]);
  const addItem = (catIndex: number) =>
    setCategories((prev) =>
      prev.map((c, i) => (i === catIndex ? { ...c, items: [...c.items, { name: '', price: 0, isAvailable: true, isHalal: true }] } : c)),
    );
  const removeItem = (catIndex: number, itemIndex: number) =>
    setCategories((prev) => prev.map((c, i) => (i === catIndex ? { ...c, items: c.items.filter((_, j) => j !== itemIndex) } : c)));

  const save = () => updateMenu({ id: venueId, categories });

  return (
    <div className="space-y-4">
      {categories.map((cat, ci) => (
        <div key={ci} className="rounded border p-3">
          <input
            className="mb-2 w-full rounded border px-2 py-1 text-sm font-medium"
            value={cat.nameRu}
            onChange={(e) => setCategories((prev) => prev.map((c, i) => (i === ci ? { ...c, nameRu: e.target.value } : c)))}
          />
          <ul className="space-y-1">
            {cat.items.map((item, ii) => (
              <li key={ii} className="flex items-center gap-2 text-sm">
                <input
                  className="flex-1 rounded border px-2 py-1"
                  placeholder={t('manage.menu.itemName')}
                  value={item.name}
                  onChange={(e) =>
                    setCategories((prev) =>
                      prev.map((c, i) => (i === ci ? { ...c, items: c.items.map((it, j) => (j === ii ? { ...it, name: e.target.value } : it)) } : c)),
                    )
                  }
                />
                <input
                  type="number"
                  className="w-24 rounded border px-2 py-1"
                  value={item.price}
                  onChange={(e) =>
                    setCategories((prev) =>
                      prev.map((c, i) =>
                        i === ci ? { ...c, items: c.items.map((it, j) => (j === ii ? { ...it, price: Number(e.target.value) } : it)) } : c,
                      ),
                    )
                  }
                />
                <label className="flex items-center gap-1 whitespace-nowrap text-xs">
                  <input
                    type="checkbox"
                    checked={item.isHalal}
                    onChange={(e) =>
                      setCategories((prev) =>
                        prev.map((c, i) =>
                          i === ci ? { ...c, items: c.items.map((it, j) => (j === ii ? { ...it, isHalal: e.target.checked } : it)) } : c,
                        ),
                      )
                    }
                  />
                  {t('venue.menuHalalFilter')}
                </label>
                <button className="text-red-600" onClick={() => removeItem(ci, ii)}>
                  ✕
                </button>
              </li>
            ))}
          </ul>
          <button className="mt-2 text-xs text-purple-600" onClick={() => addItem(ci)}>
            {t('manage.menu.addItem')}
          </button>
        </div>
      ))}
      <button className="text-sm text-purple-600" onClick={addCategory}>
        {t('manage.menu.addCategory')}
      </button>
      <div>
        <button className="rounded bg-purple-600 px-4 py-2 text-white disabled:opacity-50" disabled={isSaving} onClick={save}>
          {t('profile.save')}
        </button>
        {isSuccess && <span className="ml-2 text-sm text-green-600">{t('manage.saved')}</span>}
      </div>
    </div>
  );
}

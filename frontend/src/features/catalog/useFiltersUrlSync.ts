import { useEffect, useRef } from 'react';
import { useSearchParams } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import type { RootState } from '../../app/store';
import { filtersReplaced } from './filtersSlice';
import { filtersToSearchParams, searchParamsToFilters } from './filtersUrl';

export function useFiltersUrlSync() {
  const [searchParams, setSearchParams] = useSearchParams();
  const dispatch = useDispatch();
  const filters = useSelector((s: RootState) => s.filters);
  const hydrated = useRef(false);

  useEffect(() => {
    dispatch(filtersReplaced(searchParamsToFilters(searchParams)));
    hydrated.current = true;
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  useEffect(() => {
    if (!hydrated.current) return;
    setSearchParams(filtersToSearchParams(filters), { replace: true });
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [filters]);

  return filters;
}

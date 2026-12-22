import { type ReactNode } from 'react';
import { Navigate, useLocation } from 'react-router-dom';
import { useSelector } from 'react-redux';
import type { RootState } from '../../app/store';
import { hasAnyRole } from './jwt';

export default function RequireRole({
  roles,
  children,
  fallback = '/',
}: {
  roles: string[];
  children: ReactNode;
  fallback?: string;
}) {
  const status = useSelector((s: RootState) => s.auth.status);
  const isAuthenticated = useSelector((s: RootState) => s.auth.isAuthenticated);
  const accessToken = useSelector((s: RootState) => s.auth.accessToken);
  const location = useLocation();

  if (status === 'idle') {
    return null;
  }

  if (!isAuthenticated) {
    return <Navigate to="/auth" state={{ from: location }} replace />;
  }

  if (!hasAnyRole(accessToken, roles)) {
    return <Navigate to={fallback} replace />;
  }

  return <>{children}</>;
}

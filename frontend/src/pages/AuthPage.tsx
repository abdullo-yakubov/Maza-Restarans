import { useState, useEffect, useRef } from 'react';
import { useTranslation } from 'react-i18next';
import { useDispatch } from 'react-redux';
import { useNavigate, useLocation } from 'react-router-dom';
import {
  useRequestOtpMutation,
  useVerifyOtpMutation,
  useOauthLoginMutation,
  useLoginWithTelegramMutation,
  type TelegramAuthPayload,
} from '../features/auth/authApi';
import { credentialsReceived } from '../features/auth/authSlice';

type Step = 'phone' | 'code';

// Global callback name the Telegram widget script invokes via `data-onauth`. Must be a plain
// window-level function (the widget is a third-party <script> injected via iframe, not a React
// component), so the actual handler is assigned imperatively in the effect below and the page
// re-reads `window.mazaTelegramAuthCallback` each render to capture the latest closures.
declare global {
  interface Window {
    mazaTelegramAuthCallback?: (user: TelegramAuthPayload) => void;
  }
}

export default function AuthPage() {
  const { t } = useTranslation();
  const dispatch = useDispatch();
  const navigate = useNavigate();
  const location = useLocation() as { state?: { from?: { pathname: string } } };

  const [step, setStep] = useState<Step>('phone');
  const [phone, setPhone] = useState('+992');
  const [code, setCode] = useState('');
  const [cooldown, setCooldown] = useState(0);
  const [error, setError] = useState<string | null>(null);

  const [requestOtp, { isLoading: isRequesting }] = useRequestOtpMutation();
  const [verifyOtp, { isLoading: isVerifying }] = useVerifyOtpMutation();
  const [oauthLogin, { isLoading: isOauthLoading }] = useOauthLoginMutation();
  const [loginWithTelegram, { isLoading: isTelegramLoading }] = useLoginWithTelegramMutation();
  const telegramWidgetContainerRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (cooldown <= 0) return;
    const id = setInterval(() => setCooldown((c) => Math.max(0, c - 1)), 1000);
    return () => clearInterval(id);
  }, [cooldown]);

  const phoneValid = /^\+992\d{9}$/.test(phone);

  const handleRequestOtp = async () => {
    setError(null);
    try {
      const res = await requestOtp({ phone }).unwrap();
      setStep('code');
      setCooldown(60);
      void res;
    } catch {
      setError(t('auth.errors.otpRequestFailed'));
    }
  };

  const handleVerifyOtp = async () => {
    setError(null);
    try {
      const res = await verifyOtp({ phone, code }).unwrap();
      dispatch(credentialsReceived({ accessToken: res.accessToken, user: res.user }));
      if (res.user.isNew) {
        navigate('/onboarding', { replace: true });
      } else {
        navigate(location.state?.from?.pathname ?? '/', { replace: true });
      }
    } catch {
      setError(t('auth.errors.otpVerifyFailed'));
    }
  };

  const handleOAuth = async (provider: 'google' | 'apple') => {
    setError(null);
    try {
      const mockToken = `mock_${provider}_${Math.random().toString(36).substring(7)}`;
      const res = await oauthLogin({ provider, idToken: mockToken }).unwrap();
      dispatch(credentialsReceived({ accessToken: res.accessToken, user: res.user }));
      if (res.user.isNew) {
        navigate('/onboarding', { replace: true });
      } else {
        navigate(location.state?.from?.pathname ?? '/', { replace: true });
      }
    } catch {
      setError(t('auth.errors.oauthFailed') || 'OAuth authentication failed');
    }
  };

  const handleTelegramAuth = async (telegramUser: TelegramAuthPayload) => {
    setError(null);
    try {
      const res = await loginWithTelegram(telegramUser).unwrap();
      dispatch(credentialsReceived({ accessToken: res.accessToken, user: res.user }));
      if (res.user.isNew) {
        navigate('/onboarding', { replace: true });
      } else {
        navigate(location.state?.from?.pathname ?? '/', { replace: true });
      }
    } catch {
      // TODO: i18n key needed: auth.errors.telegramFailed
      setError(t('auth.errors.telegramFailed') || 'Telegram authentication failed');
    }
  };

  // Loads the official Telegram Login Widget script and registers the window-level callback it
  // invokes (data-onauth="mazaTelegramAuthCallback") once the bot username is configured via
  // VITE_TELEGRAM_BOT_USERNAME. The widget renders its own button inside the container div below.
  useEffect(() => {
    const botUsername = import.meta.env.VITE_TELEGRAM_BOT_USERNAME as string | undefined;
    const container = telegramWidgetContainerRef.current;
    if (!botUsername || !container) return;

    window.mazaTelegramAuthCallback = (telegramUser: TelegramAuthPayload) => {
      void handleTelegramAuth(telegramUser);
    };

    const script = document.createElement('script');
    script.src = 'https://telegram.org/js/telegram-widget.js?22';
    script.async = true;
    script.setAttribute('data-telegram-login', botUsername);
    script.setAttribute('data-size', 'large');
    script.setAttribute('data-onauth', 'mazaTelegramAuthCallback(user)');
    script.setAttribute('data-request-access', 'write');
    container.innerHTML = '';
    container.appendChild(script);

    return () => {
      container.innerHTML = '';
      delete window.mazaTelegramAuthCallback;
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  return (
    <div className="flex min-h-screen items-center justify-center bg-gray-50">
      <div className="w-full max-w-sm rounded-xl bg-white p-6 shadow">
        <h1 className="mb-6 text-xl font-semibold">{t('auth.title')}</h1>

        {step === 'phone' && (
          <>
            <label className="mb-1 block text-sm text-gray-600">{t('auth.phoneLabel')}</label>
            <input
              className="mb-4 w-full rounded border px-3 py-2"
              value={phone}
              onChange={(e) => setPhone(e.target.value)}
              placeholder="+992XXXXXXXXX"
              inputMode="tel"
            />
            <button
              className="mb-3 w-full rounded bg-purple-600 py-2 text-white disabled:opacity-50"
              disabled={!phoneValid || isRequesting || isOauthLoading || isTelegramLoading}
              onClick={handleRequestOtp}
            >
              {t('auth.getCode')}
            </button>
            <div className="flex gap-2">
              <button
                className="w-full rounded border py-2 text-gray-700 hover:bg-gray-50 cursor-pointer disabled:opacity-50"
                disabled={isOauthLoading || isRequesting || isTelegramLoading}
                onClick={() => handleOAuth('google')}
              >
                Google
              </button>
              <button
                className="w-full rounded border py-2 text-gray-700 hover:bg-gray-50 cursor-pointer disabled:opacity-50"
                disabled={isOauthLoading || isRequesting || isTelegramLoading}
                onClick={() => handleOAuth('apple')}
              >
                Apple
              </button>
            </div>
            {/* TODO: i18n key needed: auth.continueWithTelegram (label not currently rendered as
                text since the Telegram widget renders its own button image/label). */}
            <div className="mt-3 flex justify-center" ref={telegramWidgetContainerRef} aria-busy={isTelegramLoading} />
          </>
        )}

        {step === 'code' && (
          <>
            <label className="mb-1 block text-sm text-gray-600">{t('auth.codeLabel')}</label>
            <input
              className="mb-4 w-full rounded border px-3 py-2"
              value={code}
              onChange={(e) => setCode(e.target.value)}
              placeholder="123456"
              inputMode="numeric"
            />
            <button
              className="mb-3 w-full rounded bg-purple-600 py-2 text-white disabled:opacity-50"
              disabled={code.length < 4 || isVerifying}
              onClick={handleVerifyOtp}
            >
              {t('auth.confirm')}
            </button>
            <button
              className="w-full text-sm text-purple-600 disabled:text-gray-400"
              disabled={cooldown > 0 || isRequesting}
              onClick={handleRequestOtp}
            >
              {cooldown > 0 ? t('auth.resendIn', { seconds: cooldown }) : t('auth.resend')}
            </button>
          </>
        )}

        {error && <p className="mt-3 text-sm text-red-600">{error}</p>}
      </div>
    </div>
  );
}

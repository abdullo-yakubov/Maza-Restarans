import { Component, type ErrorInfo, type ReactNode } from 'react';
import { withTranslation, type WithTranslation } from 'react-i18next';

interface Props extends WithTranslation {
  children: ReactNode;
}

interface State {
  hasError: boolean;
}

class ErrorBoundaryBase extends Component<Props, State> {
  state: State = { hasError: false };

  static getDerivedStateFromError(): State {
    return { hasError: true };
  }

  componentDidCatch(error: Error, info: ErrorInfo) {
    console.error('Unhandled UI error', error, info);
  }

  render() {
    if (this.state.hasError) {
      const { t } = this.props;
      return (
        <div className="flex min-h-screen flex-col items-center justify-center gap-4 bg-[var(--color-bg)] p-6 text-center text-[var(--color-text)]">
          <h1 className="text-xl font-semibold">{t('errors.boundaryTitle')}</h1>
          <p className="text-sm text-[var(--color-text-muted)]">{t('errors.boundaryText')}</p>
          <button
            className="rounded bg-purple-600 px-4 py-2 text-white"
            onClick={() => {
              this.setState({ hasError: false });
              window.location.assign('/');
            }}
          >
            {t('errors.boundaryReload')}
          </button>
        </div>
      );
    }

    return this.props.children;
  }
}

export default withTranslation()(ErrorBoundaryBase);

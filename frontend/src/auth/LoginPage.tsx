import { useState } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';
import { ApiError } from '../api/client';
import { useAuth } from './AuthContext';
import { AlertIcon, ArrowIcon, EyeIcon, PillIcon, UserIcon } from '../components/Icons';

export function LoginPage() {
  const { user, ready, signIn } = useAuth();
  const navigate = useNavigate();

  const [userName, setUserName] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);
  const [attempted, setAttempted] = useState(false);

  if (ready && user) {
    return <Navigate to="/dashboard" replace />;
  }

  async function onSubmit(event: React.FormEvent) {
    event.preventDefault();
    setError(null);
    setAttempted(true);

    if (!userName.trim() || !password) {
      setError('أدخل اسم المستخدم وكلمة المرور للمتابعة.');
      return;
    }

    setSubmitting(true);

    try {
      await signIn(userName.trim(), password);
      navigate('/dashboard', { replace: true });
    } catch (exception) {
      setError(
        exception instanceof ApiError
          ? exception.message
          : 'تعذر الاتصال بالخادم. تحقق من الشبكة ثم حاول مرة أخرى.'
      );
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div className="login-page">
      <div className="login-card">
        <div className="login-visual">
          <div className="login-visual__brand">
            <PillIcon size={26} />
            <span>صيدليتك</span>
          </div>
          <div>
            <div className="login-visual__tagline">صحتك تهمنا</div>
            <p style={{ color: '#b9cbe2', marginTop: 12, fontSize: 15, lineHeight: 1.9 }}>
              نظام واحد لإدارة المخزون والمبيعات ومتابعة المرضى، مصمم ليقف بجانب الصيدلي لا أن يحل محله.
            </p>
          </div>
          <div className="login-visual__shelves" aria-hidden="true">
            {Array.from({ length: 18 }).map((_, index) => (
              <span key={index} />
            ))}
          </div>
        </div>

        <form className="login-panel" onSubmit={onSubmit} noValidate>
          <div className="login-panel__logo">
            <PillIcon size={64} />
          </div>
          <h1>نظام إدارة الصيدلية</h1>
          <div className="login-panel__subtitle">تسجيل الدخول للمتابعة</div>

          <div className="field">
            <input
              type="text"
              value={userName}
              onChange={(event) => setUserName(event.target.value)}
              placeholder="اسم المستخدم"
              autoComplete="username"
              aria-label="اسم المستخدم"
            />
            <span className="field__icon">
              <UserIcon />
            </span>
          </div>

          <div className="field">
            <input
              type={showPassword ? 'text' : 'password'}
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              placeholder="كلمة المرور"
              autoComplete="current-password"
              aria-label="كلمة المرور"
            />
            <button
              type="button"
              className="field__icon"
              onClick={() => setShowPassword((value) => !value)}
              aria-label={showPassword ? 'إخفاء كلمة المرور' : 'إظهار كلمة المرور'}
            >
              <EyeIcon open={showPassword} />
            </button>
          </div>

          {error && (
            <div className="alert alert--error" role="alert">
              <AlertIcon />
              <div>
                <strong>تعذر تسجيل الدخول بالنظام</strong>
                <div style={{ marginTop: 2 }}>{error}</div>
              </div>
            </div>
          )}

          <button className="btn btn--primary btn--block" type="submit" disabled={submitting}>
            {submitting ? <span className="spinner" /> : <ArrowIcon />}
            {attempted && error ? 'إعادة المحاولة' : 'تسجيل الدخول'}
          </button>

          <p className="muted" style={{ fontSize: 12, textAlign: 'center', margin: 0 }}>
            الدخول متاح للمستخدمين المصرح لهم فقط، وكل العمليات تُسجَّل في سجل النشاط.
          </p>
        </form>
      </div>
    </div>
  );
}

import { useShift } from './ShiftContext';

/** Small status pill in the top bar: whether the cashier has a shift open right now. */
export function ShiftIndicator() {
  const { shift, ready } = useShift();

  if (!ready) {
    return null;
  }

  return shift ? (
    <span className="badge badge--success">
      وردية مفتوحة — من{' '}
      {new Date(shift.openedAt).toLocaleTimeString('ar-EG', { hour: '2-digit', minute: '2-digit' })}
    </span>
  ) : (
    <span className="badge badge--warning">لا توجد وردية مفتوحة</span>
  );
}

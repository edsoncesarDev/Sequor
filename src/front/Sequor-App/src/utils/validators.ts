const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

type ValidationRule<T> = (value: T) => string | null;

const validate = <T>(value: T, ...rules: ValidationRule<T>[]): string | null => {
  for (const rule of rules) {
    const error = rule(value);
    if (error) return error;
  }
  return null;
};

const required =
  (message: string): ValidationRule<string> =>
  (value) =>
    value === '' ? message : null;

const emailFormat =
  (message: string): ValidationRule<string> =>
  (value) =>
    !EMAIL_REGEX.test(value.trim()) ? message : null;

const greaterThanZero =
  (message: string): ValidationRule<string> =>
  (value) =>
    Number(value) <= 0 ? message : null;

const maxValue =
  (max: number | undefined, message: string): ValidationRule<string> =>
  (value) =>
    max !== undefined && Number(value) > max ? message : null;

export const isValidEmail = (email: string): boolean =>
  EMAIL_REGEX.test(email.trim());

export const getEmailError = (email: string): string | null =>
  validate(
    email,
    required('O campo e-mail é obrigatório.'),
    emailFormat('Informe um e-mail válido.'),
  );

export const getDateError = (date: string): string | null =>
  validate(date, required('O campo data de apontamento é obrigatório.'));

export const getTimeError = (time: string): string | null =>
  validate(time, required('O campo hora de apontamento é obrigatório.'));

export const getMaterialError = (
  materialCode: string,
  hasOrder: boolean,
): string | null =>
  hasOrder
    ? validate(materialCode, required('O campo material é obrigatório.'))
    : null;

export const getQuantityError = (
  quantityInput: string,
  orderQuantity?: number,
): string | null =>
  validate(
    quantityInput,
    required('O campo quantidade é obrigatório.'),
    greaterThanZero('O campo quantidade deve ser maior que zero.'),
    maxValue(orderQuantity, 'O campo quantidade deve ser menor ou igual à quantidade da ordem.'),
  );

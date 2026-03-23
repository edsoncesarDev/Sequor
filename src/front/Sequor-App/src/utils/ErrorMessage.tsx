const ErrorMessage = ({ message }: { message: string }) => (
  <p className="text-red-400 text-xs" style={{ marginTop: '5px' }}>{message}</p>
);

export default ErrorMessage;

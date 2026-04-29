export interface SecurityConfig {
  secretKey?: string;
  allowedHeaders?: string[];
}

const defaultConfig: Required<SecurityConfig> = {
  secretKey: "default-secret",
  allowedHeaders: ["accept", "authorization", "user-agent"],
};

let currentConfig: Required<SecurityConfig> = { ...defaultConfig };

export const configureSecurity = (userConfig: SecurityConfig): void => {
  currentConfig = {
    ...currentConfig,
    ...userConfig,
  };
};

export const resetSecurityConfig = (): void => {
  currentConfig = { ...defaultConfig };
};

export const getSecurityConfig = (): Readonly<Required<SecurityConfig>> => {
  return { ...currentConfig };
};

export interface BuildSecurityOptions {
  method: string;
  url: string;
  headers?: Record<string, string | string[]>;
  body?: unknown;
  params?: Record<string, unknown>;
}

export const createSHA256Signature = async (
  payload: string,
  secret: string = currentConfig.secretKey,
): Promise<string> => {
  const encoder = new TextEncoder();

  const cryptoKey = await crypto.subtle.importKey(
    "raw",
    encoder.encode(secret),
    { name: "HMAC", hash: "SHA-256" },
    false,
    ["sign"],
  );

  const signatureBuffer = await crypto.subtle.sign(
    "HMAC",
    cryptoKey,
    encoder.encode(payload),
  );

  return Array.from(new Uint8Array(signatureBuffer))
    .map((b) => b.toString(16).padStart(2, "0"))
    .join("");
};

const buildRawPayload = (
  options: BuildSecurityOptions,
  timestamp: string,
): string => {
  const { method, url, headers = {}, body, params } = options;

  const filteredHeaders = Object.entries(headers)
    .filter(([key]) => currentConfig.allowedHeaders.includes(key.toLowerCase()))
    .sort(([a], [b]) => a.toLowerCase().localeCompare(b.toLowerCase()));

  const sortedHeaders = filteredHeaders
    .map(([key, value]) => {
      const headerValue = Array.isArray(value)
        ? value.join(", ")
        : String(value);
      return `${key.toLowerCase()}=${headerValue}`;
    })
    .join("&");

  const serializedBody =
    body !== undefined && body !== null ? JSON.stringify(body) : "";

  const sortedParams =
    params && Object.keys(params).length > 0
      ? Object.entries(params)
          .sort(([a], [b]) => a.localeCompare(b))
          .map(([key, value]) => {
            const encodedValue = encodeURIComponent(String(value));
            return `${key}=${encodedValue}`;
          })
          .join("&")
      : "";

  const rawPayload = [
    method.toUpperCase(),
    url,
    timestamp,
    sortedHeaders,
    serializedBody,
    sortedParams,
  ].join("|");

  return rawPayload;
};

export const buildSecurityHeaders = async (
  options: BuildSecurityOptions,
): Promise<Record<string, string>> => {
  const timestamp = Date.now().toString();
  const rawPayload = buildRawPayload(options, timestamp);
  const signature = await createSHA256Signature(rawPayload);

  return {
    "X-Signature": signature,
    "X-Timestamp": timestamp,
  };
};
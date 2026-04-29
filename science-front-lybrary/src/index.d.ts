export interface BuildSecurityOptions {
  method: string;
  url: string;
  headers?: Record<string, string | string[]>;
  body?: unknown;
  params?: Record<string, unknown>;
}

export interface SecurityConfig {
  secretKey?: string;
  allowedHeaders?: string[];
}

export declare function createSHA256Signature(
  payload: string,
  secret?: string
): Promise<string>;

export declare function encodeBase64(value: string): string;

export declare function buildSecurityHeaders(
  options: BuildSecurityOptions
): Promise<Record<string, string>>;

export declare function configureSecurity(
  userConfig: SecurityConfig
): void;

export declare function resetSecurityConfig(): void;

export declare function getSecurityConfig(): Readonly<Required<SecurityConfig>>;
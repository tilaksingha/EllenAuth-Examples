// Type declarations for the vendored EllenAuth.js SDK (copy of ../../../../sdk/javascript/EllenAuth.js).
// Keep in sync with the SDK's public surface when it changes.

export declare class EllenAuthError extends Error {
    constructor(message: string);
}

export interface EllenAuthResponse {
    success: boolean;
    message: string;
    detail?: string;
    code?: string;
    status?: number;
    session_token?: string;
    expires_at?: string;
    info?: {
        username?: string;
        subscription?: string;
        level?: number;
        status?: string;
        hwid_bound?: boolean;
        ip?: string;
        expires_at?: string;
        user_expires_at?: string | null;
        key?: string;
        [key: string]: unknown;
    };
    [key: string]: unknown;
}

export declare class EllenAuth {
    constructor(
        name: string,
        ownerid: string,
        secret: string,
        version?: string,
        apiUrl?: string,
    );

    readonly name: string;
    readonly ownerid: string;
    readonly secret: string;
    readonly version: string;
    readonly apiUrl: string;

    sessionToken: string | null;
    sessionid: string | null;
    initialized: boolean;
    username?: string;
    response: EllenAuthResponse;

    getHwid(): string;

    init(): Promise<boolean>;
    license(key: string, hwid?: string): Promise<EllenAuthResponse>;
    register(
        username: string,
        password: string,
        key: string,
        email?: string,
        hwid?: string,
    ): Promise<EllenAuthResponse>;
    login(
        username: string,
        password: string,
        hwid?: string,
        code?: string,
        token?: string,
    ): Promise<EllenAuthResponse>;
    loginEmail(
        email: string,
        password: string,
        hwid?: string,
        code?: string,
        token?: string,
    ): Promise<EllenAuthResponse>;
    check(): Promise<boolean>;
    logout(): Promise<boolean>;
    var(varId: string): Promise<unknown>;
    setvar(name: string, data: string): Promise<boolean>;
    getvar(name: string): Promise<unknown>;
    fetchStats(): Promise<unknown>;
    fetchOnline(): Promise<unknown>;
    upgrade(username: string, key: string): Promise<boolean>;
    changeUsername(newUsername: string): Promise<boolean>;
    forgot(username: string, email: string): Promise<boolean>;
    log(message: string, pcuser?: string): Promise<boolean>;
    webhook(
        webid: string,
        param?: string,
        body?: string,
        conttype?: string,
    ): Promise<unknown>;
    download(fileid: string): Promise<unknown>;
    chatsend(message: string, channel?: string): Promise<boolean>;
    chatget(channel?: string, limit?: number): Promise<unknown>;
    ban(reason?: string): Promise<boolean>;
    enable2fa(code?: string): Promise<unknown>;
    disable2fa(code: string): Promise<boolean>;
    resetHwid(): Promise<boolean>;
    changePassword(newPass: string): Promise<boolean>;
}

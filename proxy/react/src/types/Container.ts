export interface Container {
    ID: string;
    Status: string;
    Ports: string;
    Type: string;
    Names: string;
    JpName: string;
    Result: string;
    whitelist: boolean;
    test: boolean;
    kill: boolean;
}
export interface GetAllMasterCodesDto {
    id: number;
    codeType: string;
    codeName: string;
    displayName: string;
    sortOrder: number;
}

export interface GetMasterCodeTypesDto {
    id: number;
    codeType: string;
    codeName: string;
    displayName: string;
    sortOrder: number;
}

export interface GetMasterCodeDto {
    id: number;
    codeType: string;
    codeName: string;
    displayName: string;
    sortOrder: number;
    isActive: boolean;
}

export interface CreateMasterCodeDto {
    codeType: string;
    codeName: string;
    displayName: string;
    sortOrder: number;
}

export interface EditMasterCodeDto {
    id: number;
    codeType: string;
    codeName: string;
    displayName: string;
    sortOrder: number;
    isActive: boolean;
}
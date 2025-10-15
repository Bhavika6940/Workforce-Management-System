export interface GetAllMasterCodesDto {
    id: number;
    codeType: string;
    codeName: string;
    displayName: string;
    sortOrder: number;
}

export interface GetMasterCodeResponseDto {
    id: number;
    codeType: string;
    codeName: string;
    displayName: string;
    sortOrder: number;
    isActive: boolean;
}

export interface GetMasterCodeTypesDto {
    [key: string] : GetMasterCodeResponseDto[]; 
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
//Pagination Api Parametes
export interface PaginatedApiParams  {
    searchTerm: string;
    sortBy: string;
    sortDirection: string;
    pageNumber: number;
    pageSize: number;
}

//Pagination ApiResponse
export interface PaginatedResponse<T> {
    data: T[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
}

//Generic ApiResponse
export interface ApiResponse<T>  {
    data: T;
    success: boolean;
    message: string;
}
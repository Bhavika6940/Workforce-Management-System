export interface GetMenuDto {
    id: number;
    title: string;
    route?: string;
    icon?: string
    childMenus? : GetMenuDto[]; 
}
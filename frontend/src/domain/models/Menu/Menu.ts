export interface Menu {
    id: number;
    title: string;
    route?: string;
    icon?: string
    childMenus? : Menu[]; 
}
export class AuthorizedApiBase {
    protected transformOptions(options: AxiosRequestConfig): Promise<AxiosRequestConfig> {
        const base = import.meta.env.VITE_API_URL;
        options.baseURL = base;
        const token = localStorage.getItem('token');
        if (token) {
            options.headers = { ...options.headers, Authorization: `Bearer ${token}` };
        }

        // Thêm để bypass parsing NSwag:
        options.transformResponse = (data: any) => data;

        return Promise.resolve(options);
    }
}

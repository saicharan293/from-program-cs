import { createContext, useState } from "react";

export const LoadingContext = createContext(null);

export const LoadingProvider = ({ children }) => {
    const [loadingCount, setLoadingCount] = useState(0);

    const showLoader = () =>{
        setLoadingCount(prev => prev+1);
    }

    const hideLoader = () => {
        setLoadingCount(prev => Math.max(0, prev - 1))
    }

    const isLoading = loadingCount > 0;

    return(
        <LoadingContext.Provider value={{isLoading, showLoader, hideLoader}}>
            {children}
        </LoadingContext.Provider>
    )
}

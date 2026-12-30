import { useContext } from "react"
import { LoadingContext } from "../pages/Loading.context"

export const useLoading = () => {
    const context = useContext(LoadingContext);

    if(!context){
        throw new Error('Use loading must be inside the LoadingProvider')
    }

    return context;
}
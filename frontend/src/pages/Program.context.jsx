import { createContext, useState } from "react";

export const ProgramContext = createContext();

export const ProgramContextProvider = ({children}) => {
    const [problems, setProblems] = useState(null);

    return(
        <ProgramContext.Provider value={{problems, setProblems}}>
            {children}
        </ProgramContext.Provider>
    )
}
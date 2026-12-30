
import { useContext } from "react";
import { ProgramContext } from "../pages/Program.context";

import {
    getProblems,
    getProblemById,
    createProblem,
    updateProblem,
    deleteProblem,
    generateProblemMetaData
} from "../services/Program.service";
import { useLoading } from "./useLoading";

export const useProgram = () => {
    const context = useContext(ProgramContext);

    const { problems, setProblems } = context;
    const { showLoader, hideLoader } = useLoading();

    // GET ALL PROBLEMS
    const handleGetProblems = async () => {
        try {
            showLoader();

            const data = await getProblems();

            setProblems(data);

        } catch (error) {
            console.error("Error fetching problems:", error);
        } finally {
            hideLoader();
        }
    };

    // GET PROBLEM BY ID
    const handleGetProblemById = async (id) => {
        try {
            showLoader();

            const data = await getProblemById(id);

            return data;

        } catch (error) {
            console.error("Error fetching problem:", error);
        } finally {
            hideLoader();
        }
    };

    // CREATE PROBLEM
    const handleCreateProblem = async (problem) => {
        try {
            showLoader();

            const data = await createProblem(problem);

            setProblems(prev => [...prev, data]);

            return data;

        } catch (error) {
            console.error("Error creating problem:", error);
            throw error;
        } finally {
            hideLoader();
        }
    };

    // UPDATE PROBLEM
    const handleUpdateProblem = async (id, problem) => {
        try {
            showLoader();

            const data = await updateProblem(id, problem);

            setProblems(prev =>
                prev.map(item =>
                    item.id === id ? data : item
                )
            );

            return data;

        } catch (error) {
            console.error("Error updating problem:", error);
            throw error;
        } finally {
            hideLoader();
        }
    };

    // DELETE PROBLEM
    const handleDeleteProblem = async (id) => {
        try {
            showLoader();

            await deleteProblem(id);

            setProblems(prev =>
                prev.filter(item => item.id !== id)
            );

        } catch (error) {
            console.error("Error deleting problem:", error);
            throw error;
        } finally {
            hideLoader();
        }
    };

    // GENERATE METADATA
    const handleGenerateProblemMetaData = async (id) => {
        try {
            showLoader();

            const data = await generateProblemMetaData(id);

            // Refresh problems to get updated metadata
            await handleGetProblems();

            return data;

        } catch (error) {
            console.error("Error generating metadata:", error);
            throw error;
        } finally {
            hideLoader();
        }
    };

    return {
        loading,
        handleGetProblems,
        handleGetProblemById,
        handleCreateProblem,
        handleUpdateProblem,
        handleDeleteProblem,
        handleGenerateProblemMetaData
    };
};

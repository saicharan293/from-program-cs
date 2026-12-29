
const API_URL = "http://localhost:5102/api/Problems";

// GET ALL PROBLEMS
export const getProblems = async() => {
    const response = await fetch(API_URL);

    if(!response.ok){
        throw new Error("Failed to fetch problems.");
    }

    const problems = await response.json();

    return problems.sort((a, b) =>
        new Date(b.practicedDate) - new Date(a.practicedDate)
    );
}

// GET PROBLEM BY ID
export const getProblemById = async(id) => {
    const response = await fetch(`${API_URL}/${id}`);

    if(!response.ok){
        throw new Error("Failed to fetch problem.");
    }

    return await response.json();
}

//CREATE PROBLEM
export const createProblem = async(problem) => {
    const response = await fetch(API_URL, {
        method: "POST",
        headers: {
            "Content-Type" : "application/json"
        },
        body: JSON.stringify(problem)
    });

    if(!response.ok){
        throw new Error("Failed to create problem.");
    }

    return await response.json();
}

// UPDATE PROBLEM
export const updateProblem = async (id, problem) => {
    const response = await fetch(`${API_URL}/${id}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(problem)
    });

    if(!response.ok){
        throw new Error("Failed to update problem.");
    }

    return await response.json();
}

// DELETE PROBLEM 
export const deleteProblem = async(id) => {
    const response = await fetch(`${API_URL}/${id}`, {
        method: "DELETE",
    });

    if(!response.ok){
        throw new Error("Failed to delete problem.")
    }
};

// GENERATE META DATA
export const generateProblemMetaData = async(id) => {
    const response = await fetch(
        `${API_URL}/${id}/generate-metadata`,
        {
            method: "POST"
        }
    );

    if (!response.ok) {
        const errorMessage = await response.text();
        throw new Error(errorMessage || "Failed to generate metadata.");
    }

    return await response.json();
}
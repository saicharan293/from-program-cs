import { createBrowserRouter } from "react-router-dom";
// import App from "./App";
import Home from "./pages/Home/Home";
import Journey from "./pages/Journey/Journey";
import ProgramCs from "./pages/ProgramCs/ProgramCs";
import CSharp from "./pages/CSharp/CSharp";
import DotNet from "./pages/DotNet/DotNet";
import DotNetCore from "./pages/DotNetCore/DotNetCore";
import AspNetCore from "./pages/AspNetCore/AspNetCore";
import Kestrel from "./pages/Kestrel/Kestrel";
import RequestPipeline from "./pages/RequestPipeline/RequestPipeline";
import Routing from "./pages/Routing/Routing";
import ProblemLibrary from "./pages/ProblemLibrary/ProblemLibrary";
import TimeSpaceComplexity from "./pages/TimeSpaceComplexity/TimeSpaceComplexity";
import AppLayout from "./components/AppLayout";

export const router = createBrowserRouter([
    {
        path: '/',
        element: <AppLayout />,
        children: [
            {
                index: true,
                element: <Home />
            },
            {
                path: 'journey',
                element: <Journey />
            },
            {
                path: 'program-cs',
                element: <ProgramCs />
            },
            {
                path: 'csharp',
                element: <CSharp />
            },
            {
                path: 'dotnet',
                element: <DotNet />
            },
            {
                path: 'dotnet-core',
                element: <DotNetCore />
            },
            {
                path: 'aspnet-core',
                element: <AspNetCore />
            },
            {
                path: 'kestrel',
                element: <Kestrel />
            },
            {
                path: 'request-pipeline',
                element: <RequestPipeline />
            },
            {
                path: 'routing',
                element: <Routing />
            },
            {
                path: 'problems',
                element: <ProblemLibrary />
            },
            {
                path: 'tcs',
                element: <TimeSpaceComplexity />
            }
        ]
    }
])
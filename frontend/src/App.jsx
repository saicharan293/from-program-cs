import React, { useState } from 'react'
import Navbar from './components/Navbar'
import './App.css'
import Sidebar from './components/Sidebar'
import Home from './pages/Home/Home'
import { Route, RouterProvider, Routes } from 'react-router-dom'
import { router } from './app.routes'
import { ProgramContextProvider } from './pages/Program.context'
import { useLoading } from './hooks/useLoading'
import Loader from './components/Loader'
import { LoadingProvider } from './pages/Loading.context'

const GlobalLoader = () => {
  const { isLoading } = useLoading();

  if (!isLoading) return null;

  return (
    <Loader
      fullScreen
      size="lg"
      speed="normal"
      theme="aurora"
      label="Loading your workspace..."
    />
  );
};

const App = () => {

  return (
    <LoadingProvider>
      <ProgramContextProvider>
        <RouterProvider router={router}/>
        <GlobalLoader />
      </ProgramContextProvider>
    </LoadingProvider>
  )
}

export default App
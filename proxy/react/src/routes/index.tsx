import React from "react";
import { BrowserRouter, Routes, Route, redirect } from "react-router-dom";
import { Login } from "../pages/Login";
import { Home } from "../pages/Home";
import { TestServer } from "../pages/TestServer";
import { TestSet } from "../pages/TestSet";
import { LectureServer } from "../pages/LectureServer";
import { StudentPage } from "../pages/StudentPage";
import { StudentTestPage } from "../pages/StudentTestPage";

//<Route path={"/studentpage/StudentTestPage"} element={<StudentPage/>}/>

export const AppRouter = () => {
    return (
      <BrowserRouter basename="/tt_system">
            <Routes>
                <Route path={"/"} element={<Login/>}/>        
                <Route path={"/home"} element={<Home/>}/>
                <Route path={"/home/testserver"} element={<TestServer/>}/>
                <Route path={"/home/testserver/testset"} element={<TestSet/>}/>
                <Route path={"/home/lectureserver"} element={<LectureServer/>}/>
                <Route path={"/studentpage"} element={<StudentPage/>}/>
                <Route path={"/studentpage/StudentTestPage"} element={<StudentTestPage/>}/>
                <Route path="*" element={<>404</>} />
            </Routes>
        </BrowserRouter>
    );
};

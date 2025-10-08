import React, { useState } from "react";
import { Button } from "@mui/material";
import { useLocation, useNavigate } from 'react-router-dom';


export const Home = () => {
    const location = useLocation();
    const navigate = useNavigate();
    const { username } = location.state as { username: string } || {}; // stateがない場合の対応も含める
    
    return (
        <div>
            {username ? (
                <div>
                    <h1>Home</h1>
                    <br/><br/>
                    <Button variant="contained" color="primary" size="large" onClick={() => navigate("/home/testserver", {state: {username}})}>試験用サーバ作成</Button><br /><br/>
                </div>
            ) : (
                <div>404 Not Found</div>
            )}
        </div>
    );
}

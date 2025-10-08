import React, { useState } from 'react';
import { Button } from "@mui/material";
import { StudentPage } from "./StudentPage";
import { useNavigate } from 'react-router-dom';

export const Login = () => {
    const [username, setUsername] = useState('');
    const [password, setPassword] = useState('');
    const [message, setMessage] = useState('');
    const navigate = useNavigate();

    const handleLogin = async () => {
        try {
            
            // 開発環境用
            if(username == "x"){
                navigate('/home', { state: { username } });
            }
            

            const responseteacher = await fetch('https://(バックエンドAPI)/student/teacher_login', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({ username, password }),
            });

            const response = await fetch('https://(バックエンドAPI)/student/login', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({ username, password }),
            });

            if (responseteacher.ok) {
                setMessage('認証成功！');
                navigate('/home', { state: { username } });
            } else if (response.ok) {
                setMessage('認証成功！');
                navigate('/studentpage', { state: { username } });
            } else {
                setMessage('認証失敗。');
            }
        } catch (error) {
            setMessage('エラーが発生しました。');
            console.error('エラー:', error);
        }
    };

    return (
        <div>
            <h1>ログイン</h1>
            <input
                type="text"
                placeholder="ユーザー名"
                value={username}
                onChange={(e) => setUsername(e.target.value)}
            /><br/>
            <input
                type="password"
                placeholder="パスワード"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
            /><br/>
            <button onClick={handleLogin}>ログイン</button><br/>
            {message && <p>{message}</p>}<br/>
        </div>
    );
}

import React, { useEffect, useState, useRef } from 'react';
import axios from 'axios';
import './Server.css';
import { useLocation, useNavigate } from 'react-router-dom';
import ReactMarkdown from 'react-markdown';
import { Container } from '../types/Container';
import { Button } from '@mui/material';

export function StudentTestPage() {
  const location = useLocation();
  const navigate = useNavigate();
  const { username, container } = location.state as { username: string, container: Container } || {}; // stateがない場合の対応も含める

  const [markdown, setMarkdown] = useState(''); // サーバーから受け取ったmdファイルを格納

    // サーバーから受け取った残り秒数を格納
  const [remainingSeconds, setRemainingSeconds] = useState<number>(0);
  const [isCountingDown, setIsCountingDown] = useState<boolean>(false);
  const countdownInterval = useRef<NodeJS.Timeout | null>(null); // インターバルを保持するためのuseRef

  // 残り時間をフォーマットする関数（例: "00:05:00"）
  const formatTime = (seconds: number) => {
    const hours = Math.floor(seconds / 3600);
    const minutes = Math.floor((seconds % 3600) / 60);
    const sec = Math.floor(seconds % 60);
    return `${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}:${String(sec).padStart(2, '0')}`;
  };

  // ユーザ状態のデータを送信する処理，試験状態・試験時間の取得
  const SetUserData = async () => {
    const data = {
      user: username,
      port: container.Ports
    };

    const statusData = new FormData();
    statusData.append('container_name', container.Names);

    console.log(username, container.Ports, container.Names);

    try {
      const response = await axios.post('https://(バックエンドAPI)/student/access_student', 
        data, 
      {
        headers: {
          'Content-Type': 'application/json',
          'Access-Control-Allow-Origin': '*',
          'Accept': 'application/json',
          'X-Requested-With': 'XMLHttpRequest',
          'PortNumber': container.Ports  // ここで PortNumber をヘッダーに追加
        }
      });

      const responsetest = await axios.post('https://(バックエンドAPI)/student/exam/status/' + container.Names, 
        statusData,         
      {
        headers: {
          'Content-Type': 'application/json',
          'Access-Control-Allow-Origin': '*',
          'Accept': 'application/json',
          'X-Requested-With': 'XMLHttpRequest',
        }
      });
      
      console.log("Response Data:", response.data);

      console.log("ResponseTest Data:", responsetest.data.status);
      console.log("ResponseTesttime Data:", responsetest.data.remaining_time);
      if(responsetest.data.status) {
        setRemainingSeconds(responsetest.data.remaining_time);
        setIsCountingDown(true); // カウントダウン開始
      }else{
        setRemainingSeconds(0);
        setIsCountingDown(false); // カウントダウン停止
      }

    } catch (error) {
      if (axios.isAxiosError(error)) {
        console.error("Error response:", error.response);
      } else {
        console.error("Error fetching containers:", error);
      }
    }
  };

  // コンポーネントがマウントされた時に繰り返しデータを取得する処理
  useEffect(() => {
    // 初回データ取得
    SetUserData();

    // 5秒ごとにデータを更新（10000ミリ秒 = 10秒）
    const intervalId = setInterval(() => {
      SetUserData();
    }, 5000);

    // コンポーネントがアンマウントされたときにintervalをクリア
    return () => clearInterval(intervalId);
  }, []); // []の依存配列により、コンポーネントがマウント時にのみ実行される

  // 試験時間のカウントダウン
  useEffect(() => {
    // カウントダウンを開始する
    if (isCountingDown && remainingSeconds > 0) {
      countdownInterval.current = setInterval(() => {
        setRemainingSeconds((prev) => {
          if (prev > 0) {
            return prev - 1; // 1秒ずつ減らす
          } else {
            clearInterval(countdownInterval.current!); // 0秒になったらカウントダウンを停止
            setIsCountingDown(false);
            return 0;
          }
        });
      }, 1000); // 毎秒カウントダウン
    }

    return () => {
      clearInterval(countdownInterval.current!); // クリーンアップ
    };
  }, [isCountingDown, remainingSeconds]);

  useEffect(() => {
    // サーバからMarkdownデータを取得
    fetch('https://(バックエンドAPI)/student/download_file', {
      method: 'POST',  // メソッドをPOSTに設定
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({ save_directory: container.Names, filename: "test.md" })  // 必要に応じてデータを送信
    })  // FastAPIのエンドポイント
      .then((response) => response.text())
      .then((data) => {
        setMarkdown(data);  // Markdownデータをstateに保存
      })
      .catch((error) => {
        console.error('Error fetching the markdown:', error);
      });
  }, []);

  return (
    <div>
      {container ? (
        <div>
          <h1>{container.JpName}</h1>
          {isCountingDown ? (
            <div>
              <p>残り時間：{formatTime(remainingSeconds)}</p>
              <ReactMarkdown className="leftAlign">{markdown}</ReactMarkdown>
            </div>
          ) : (
            <div>
              <div>試験時間外です</div>
              <div className="leftAlign"><Button variant="contained" color="primary" onClick={() => navigate("/studentpage", {state: {username}})}>戻る</Button></div>
            </div>
          )}
        </div>
      ) : (
        <h2>科目を選択してください</h2>
      )}
    </div>
  );
}
import React, { useEffect, useState, useRef } from 'react';
import axios from 'axios';
import './Server.css';
import { useLocation, useNavigate } from 'react-router-dom';
import { Button } from '@mui/material';

interface User {
  port: string;
  user: string;
  timestamp: string;
  disconnect: number;
}

// 色を決める関数の型定義
interface GetColorFunction {
  (disconnect: number): string; // 数値を受け取り、文字列（色名）を返す関数
}

// 色を決める関数
const getColor: GetColorFunction = (value: number) => {
  if (value < 3) {
    return 'black'; // 3未満は黒
  } else if (value < 6) {
    return 'orange'; // 3以上6未満は黄色
  } else {
    return 'red'; // 6以上は赤
  }
};

export function TestSet() {
  const location = useLocation();
  const navigate = useNavigate();
  const { container, username } = location.state || {}; // stateがない場合の対応も含める
  const [UserStatus, setUserStatus] = React.useState<User[]>([]);

  // サーバーから受け取った残り秒数を格納
  const [remainingSeconds, setRemainingSeconds] = useState<number>(0);
  const [isCountingDown, setIsCountingDown] = useState<boolean>(false);
  const [testStarted, setTestStarted] = useState<boolean>(false); // TestStartのフラグ
  const countdownInterval = useRef<NodeJS.Timeout | null>(null); // インターバルを保持するためのuseRef

  // 残り時間をフォーマットする関数（例: "00:05:00"）
  const formatTime = (seconds: number) => {
    const hours = Math.floor(seconds / 3600);
    const minutes = Math.floor((seconds % 3600) / 60);
    const sec = Math.floor(seconds % 60);
    return `${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}:${String(sec).padStart(2, '0')}`;
  };

  // ユーザ状態のデータ取得の処理
  const fetchUserData = async () => {
    const formData = new FormData();
    formData.append('port', container.Ports);

    try {
      const response = await axios.post('https://(バックエンドAPI)/student/get_user_access', 
        formData, 
      {
        headers: {
          'Content-Type': 'application/x-www-form-urlencoded',
          'Access-Control-Allow-Origin': '*',
          'Accept': 'application/json',
          'X-Requested-With': 'XMLHttpRequest',
        }
      });

      console.log("Response Data:", response.data);

      // レスポンスデータを期待する形式に変換
      const mappedData: User[] = Object.entries(response.data).map(([key, value]: [string, any]) => ({
        port: key,
        user: key, // この部分は適宜修正、サーバーの'data'がuserに相当する場合
        timestamp: value.timestamp,
        disconnect: value.disconnect,
      }));

      setUserStatus(mappedData); // 状態を更新
      console.log("Mapped Data:", mappedData);
      console.log("Data:", UserStatus);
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
    fetchUserData();

    // 10秒ごとにデータを更新（10000ミリ秒 = 10秒）
    const intervalId = setInterval(() => {
      fetchUserData();
    }, 5000);

    // コンポーネントがアンマウントされたときにintervalをクリア
    return () => clearInterval(intervalId);
  }, []); // []の依存配列により、コンポーネントがマウント時にのみ実行される

  // 試験時間の取得
  useEffect(() => {
    // サーバーから残り秒数を取得
    const fetchRemainingTime = async () => {
      try {
        const response = await axios.post('https://(バックエンドAPI)/student/exam/time/' + container.Names, 
          { container_name: container.Names }, 
        {
          headers: {
            'Content-Type': 'application/json',
            'Access-Control-Allow-Origin': '*',
            'Accept': 'application/json',
            'X-Requested-With': 'XMLHttpRequest',
          }
        });
        console.log("Timer Data:", response.data);
        setRemainingSeconds(response.data);
        setIsCountingDown(true); // カウントダウン開始
      } catch (error) {
        console.error("Error fetching remaining time from server:", error);
      }
    };fetchRemainingTime();
  }, [testStarted]); // コンポーネントのマウント時に一度だけ実行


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

  const TestStart = async () => {
    const data = {
      container_name: container.Names,
    };
    console.log("Sending data:", data);

    try {
        const response = await axios.post('https://(バックエンドAPI)/student/exam/start/' + container.Names, 
            data
        , {
            headers: {
                'Content-Type': 'application/json',
                'Access-Control-Allow-Origin': '*',
                'Accept': 'application/json',
                'X-Requested-With': 'XMLHttpRequest',
            },
        });
        setTestStarted(true); // TestStartが実行されたらフラグを更新
        console.log(response.data);
        alert('試験開始しました');

    } catch (error) {
      console.error('Error uploading file: ', error);
      alert('Error');
    }
  };

  const TestEnd = async () => {
    const data = {
        container_name: container.Names,
    };
    console.log("Sending data:", data);

    try {
        const response = await axios.post('https://(バックエンドAPI)/student/exam/end/' + container.Names, 
            data
        , {
            headers: {
                'Content-Type': 'application/json',
                'Access-Control-Allow-Origin': '*',
                'Accept': 'application/json',
                'X-Requested-With': 'XMLHttpRequest',
            },
        });
        clearInterval(countdownInterval.current!); // インターバルをクリアしてカウントダウン停止
        setIsCountingDown(false);
        setTestStarted(false); // TestStartが実行されたらフラグを更新
        console.log(response.data);
          alert('試験終了しました');

    } catch (error) {
      console.error('Error uploading file: ', error);
      alert('Error');
    }
  };

  return (
    <div>
      <div className="leftAlign"><Button variant="contained" color="primary" onClick={() => navigate("/home/testserver", {state: {username}})}>戻る</Button></div>
      <h1>{container.JpName} 試験設定</h1>
      {container ? (
        <div>
          <p>残り時間：{formatTime(remainingSeconds)}</p>
          <button onClick={() => TestStart()}>試験開始</button><br/>
          <button onClick={() => TestEnd()}>試験終了</button><br/>
          {Array.isArray(UserStatus) && UserStatus.length > 0 ? (
            <table>
              <thead>
                  <tr>
                    <th>ユーザ名</th>
                    <th>接続開始時刻(Timestamp)</th>
                    <th>接続状況(Disconnect)</th>
                  </tr>
              </thead>  
              <tbody>
                {UserStatus.map((item, index) => (
                  <tr key={index}>
                    <td style={{ color: getColor(item.disconnect) }}>
                      {item.user}
                    </td>
                    <td style={{ color: getColor(item.disconnect) }}>
                      {item.timestamp} 
                    </td>
                    <td style={{ color: getColor(item.disconnect) }}>
                      {item.disconnect}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          ) : (
            <p>Loading data...</p>
          )} 
        </div>
      ) : (
        <p>データがありません</p>
      )}
    </div>
  );
};
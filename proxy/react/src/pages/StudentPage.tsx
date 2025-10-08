import React, { useEffect, useState, useRef } from 'react';
import axios from 'axios';
import './Server.css';
import { Link } from 'react-router-dom';
import { Container } from '../types/Container';
import { useLocation } from 'react-router-dom';

export function StudentPage() {
  const location = useLocation();
  const { username } = location.state as { username: string } || {}; // stateがない場合の対応も含める
  
  const [containerList, setContainerList] = useState<Container[]>([]);
  // データ取得の処理
  useEffect(() => {
    const fetchContainers = async () => {
        try {
            const response = await axios.post('https://(バックエンドAPI)/student/get_containers', 
                { label: "test" }, 
                {
                    headers: {
                        'Content-Type': 'application/json'
                    }
                });
            console.log("Response Data:", response.data);
            setContainerList(response.data);
        } catch (error) {
            if (axios.isAxiosError(error)) {
                console.error("Error response:", error.response);
            } else {
                console.error("Error fetching containers:", error);
            }
        }
    };

    fetchContainers();
}, []);

  return (
    <div>
      <h1>StudentPage</h1>
      {username ? (
        <div>
          <h2>ユーザ名：{username}</h2>
          <table>
            <colgroup>
              <col style={{ width: "100%" }} />
            </colgroup>
            <thead>
              <tr>
                <th>試験科目名</th>
              </tr>
            </thead>
            <tbody>
              {containerList.map((container, index) => (
                <tr key={index}>
                  <td><Link to="/studentpage/StudentTestPage" state={{username, container}}>{container.JpName}</Link></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      ) : (
        <h2>ユーザ名が指定されていません</h2>
      )}
    </div>
  );
}
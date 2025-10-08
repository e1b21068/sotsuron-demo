import React, { useEffect, useState, ChangeEvent } from 'react';
import axios from 'axios';
import './Server.css';
import { Container } from '../types/Container';
import { request } from 'http';
import { useLocation } from 'react-router-dom';

export function LectureServer() {
    const location = useLocation();
    const { username } = location.state as { username: string } || {}; // stateがない場合の対応も含める

    const [containerList, setContainerList] = useState<Container[]>([]);
    const [selectedFile, setSelectedFile] = React.useState<File | null>(null);
 
    const [whitelist, setwhitelist] = React.useState<File | null>(null);
    const [containerName, setContainerName] = React.useState('');
    const [courseName, setCourseName] = React.useState('');
    const [result, setResult] = React.useState('');
    
    // データ取得の処理
    useEffect(() => {
        const fetchContainers = async () => {
            try {
                const response = await axios.post('https://(バックエンドAPI)/student/get_containers', 
                    { label: "lecture" }, 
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
    }, [result]);

    //whitelistの設定
    const filewhitelist = (event: React.ChangeEvent<HTMLInputElement>) => {
        if(event.target.files){
            setwhitelist(event.target.files[0]);
        }
    };

    //ファイルアップロード
    const fileSelectedHander = (event:ChangeEvent<HTMLInputElement>) => {
        if(event.target.files){
            setSelectedFile(event.target.files[0]);
        }
    } 

    const fileUploadHander = async (index:number) => {
        if(!selectedFile){
            alert('Please select a file first.');
            return;
        }

        const formData = new FormData();
        formData.append('file', selectedFile);
        formData.append('directry_name', containerList[index].Names);

        try {
          const response = await axios.post('https://(バックエンドAPI)/student/post_file', formData, {
            headers: {
              'Content-Type': 'multipart/form-data',
            },
          });
          console.log(response.data);
          alert('File uploaded successfully');
        } catch (error) {
            console.error('Error uploading file: ', error);
            alert('Error uploading file');
          }
        };

    //pythonコードでコンテナ作成
    const CreateContainer = async () => {
        console.log("コンテナ名:", containerName);
        console.log("科目名:", courseName);
        console.log("ホワイトリスト:", whitelist);

        if(!whitelist){
            alert('Please select a file first.');
            return;
        }

        const data = {
            request: {
                container_name: containerName
            },
            lrequest: {
                label: courseName
            },
        };
            

        const formData = new FormData();
        //formData.append('container.request.container_name', containerName);
        //formData.append('container.lrequest.label', courseName);
        formData.append("container", JSON.stringify(data));
        formData.append('whitelist', whitelist);
        
        try {
            const response = await axios.post('https://(バックエンドAPI)/student/create_lecture_container', 
                formData,
                {
                    headers: {
                    'Content-Type': 'multipart/form-data',
                    'Accept': 'application/json',
                    'X-Requested-With': 'XMLHttpRequest',
                },
            });

            
            if (response.data.stdout) {
                setResult(`Response: ${response.data.stdout}`);
            } else if (response.data.stderr) {
                setResult(`Response: ${response.data.stderr}`);
            } else {
                setResult('No output received');
            }

        } catch (error) {
            setResult(`Fetch error: ${error}`);
        }
    };

    //コンテナ内のファイルリスト取得
    const FileListContainer = async (index:number) => {
        const data = {
            container_name: containerList[index].Names
        };
        console.log("Sending data:", data);

        try {
            const response = await axios.post('https://(バックエンドAPI)/student/get_files', 
                data
            , {
                headers: {
                    'Content-Type': 'application/json',
                    'Access-Control-Allow-Origin': '*',
                    'Accept': 'application/json',
                    'X-Requested-With': 'XMLHttpRequest',
                },
            });

            setContainerList(prevList =>
                prevList.map((container =>
                    container.ID === containerList[index].ID ?
                    { ...container, FileList: response.data } : container
                ))
            );
            
        } catch (error) {
            if (axios.isAxiosError(error)) {
                console.error("Error response:", error.response);
            } else {
                console.error("Error fetching file list:", error);
            }
        }
    };

    //コンテナ削除
    const RemoveContainer = async (index:number) => {
        const data = {
            container_name: containerList[index].Names
        };
        console.log("Sending data:", data);

        try {
            const response = await axios.post('https://(バックエンドAPI)/student/remove_container', 
                data
            , {
                headers: {
                    'Content-Type': 'application/json',
                    'Access-Control-Allow-Origin': '*',
                    'Accept': 'application/json',
                    'X-Requested-With': 'XMLHttpRequest',
                },
            });

            if (response.data.stdout) {
                setContainerList(prevList =>
                    prevList.map((container =>
                        container.ID === containerList[index].ID ?
                        { ...container, Result: `Response: ${response.data.stdout}` } : container
                    ))
                );
            } else {
                setContainerList(prevList =>
                    prevList.map((container =>
                        container.ID === containerList[index].ID ?
                        { ...container, Result: `Response: ${response.data.stderr}` } : container
                    ))
                );
            }
        } catch (error) {
            setResult(`Fetch error: ${error}`);
        }
    };

    return (
        <div>
            {username ? (
        <div className='container'>
            <h1>授業用サーバ</h1>
            <label>
                whitelistファイル
                <input type="file" onChange={filewhitelist} />
            </label>
            <br/>
            <input
                type="text"
                value={containerName}
                onChange={(e) => setContainerName(e.target.value)}
                placeholder="Container Name"
            />
            <br/>
            <input
                type="text"
                value={courseName}
                onChange={(e) => setCourseName(e.target.value)}
                placeholder="Course Name"
            />
            <br/>
            <button onClick={CreateContainer}>作成</button>
            <pre>{result}</pre><br/>
            <br/>
            <table>
                <thead>
                    <tr>
                        <th>コンテナ名</th>
                        <th>ファイルアップロード</th>
                        <th>ファイルリスト</th>
                        <th>ポート番号</th>
                        <th>コンテナ削除</th>
                    </tr>
                </thead>
                <tbody>
                    {containerList.map((container, index) => (
                        <tr key={index}>
                            <td>{container.JpName}</td>
                            <td>
                                <input type="file" onChange={fileSelectedHander} />
                                <button onClick={() => fileUploadHander(index)}>Upload</button>
                            </td>
                            <td>{container.Ports}</td>
                            <td>
                                <button onClick={() => RemoveContainer(index)}>削除</button><br/>
                                {container.Result}
                            </td>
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

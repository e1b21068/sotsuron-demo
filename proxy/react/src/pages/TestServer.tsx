import React, { useEffect, useState, ChangeEvent } from 'react';
import axios from 'axios';
import './Server.css';
import { Container } from '../types/Container';
import { Link } from 'react-router-dom';
import { useLocation, useNavigate } from 'react-router-dom';
import { Button, Box } from "@mui/material";

export function TestServer() {
    const location = useLocation();
    const navigate = useNavigate();
    const { username } = location.state as { username: string } || {}; // stateがない場合の対応も含める

    const [containerList, setContainerList] = useState<Container[]>([]);
    const [selectedFile, setSelectedFile] = React.useState<File | null>(null);
    const [selectedKillFile, setSelectedKillFile] = React.useState<File | null>(null);
 
    const [courseName, setCourseName] = React.useState('');
    const [result, setResult] = React.useState('');
    const [inputTime, setInputTime] = React.useState<string[]>([]);

    // VM 設定の処理
    const [selectedOption, setSelectedOption] = useState<string[]>([]);
    const handleOptionChange = (event: React.ChangeEvent<HTMLInputElement>, index:number) => {
        const updatedVM = [...selectedOption];  // 配列をコピーして更新
        updatedVM[index] = event.target.value;
        setSelectedOption(updatedVM);
    };

    // コンテナ一覧の取得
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

    const fetchUploadedFile = async (index: number, filename: string) => {
        const data = {
            save_directory: containerList[index].Names,
            filename: filename
        };
        try {
            const response = await axios.post('https://(バックエンドAPI)/student/get_file', 
                data
            , {
                headers: {
                    'Content-Type': 'application/json',
                    'Access-Control-Allow-Origin': '*',
                    'Accept': 'application/json',
                    'X-Requested-With': 'XMLHttpRequest',
                },
            });
            return response.data;
        } catch (error) {
            console.error("Error fetching file:", error);
            return "Error";
        }
    };

    const fetchAllFiles = async () => {
        for (let i = 0; i < containerList.length; i++) {
            const whitelist =  await fetchUploadedFile(i, "whitelist.txt");
            const test = await fetchUploadedFile(i, "test.md");
            const kill = await fetchUploadedFile(i, "killprocess.txt");
            
            if (whitelist !== containerList[i].whitelist || test !== containerList[i].test || kill !== containerList[i].kill){
                setContainerList(prevList =>
                    prevList.map((container =>
                        container.ID === containerList[i].ID ?
                        { ...container, whitelist: whitelist, test: test, kill: kill } : container
                    ))
                );
            }
        }
    };    

    // データ取得の処理
    useEffect(() => {
        fetchContainers();
        fetchAllFiles();
    }, [result]);

    useEffect(() => {
        fetchAllFiles();
    }, [containerList]);


    //試験時間の設定
    const timeset = (event: React.ChangeEvent<HTMLInputElement>, index:number) => {
        const updatedTimes = [...inputTime];  // 配列をコピーして更新
        updatedTimes[index] = event.target.value;
        setInputTime(updatedTimes);
    };

    const TestTime = async (index:number) => {
        const formData = new FormData();
            formData.append('time', inputTime[index]);
            formData.append('container_name', containerList[index].Names);
    
        try {
            const response = await axios.post('https://(バックエンドAPI)/student/set_exam_time', 
                formData
            , {
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                    'Access-Control-Allow-Origin': '*',
                    'Accept': 'application/json',
                    'X-Requested-With': 'XMLHttpRequest',
                },
            });
    
            console.log(response.data);
            alert('試験時間を設定しました');
    
        } catch (error) {
          console.error('Error uploading file: ', error);
          alert('Error');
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
        formData.append('filetype', 'test');
        

        try {
          const response = await axios.post('https://(バックエンドAPI)/student/post_file', formData, {
            headers: {
              'Content-Type': 'multipart/form-data',
            },
          });
          console.log(response.data);
          alert('試験ファイルを設定しました');
          fetchAllFiles();
        } catch (error) {
            console.error('Error uploading file: ', error);
            alert('Error uploading file');
        }
    };

    //プロセスkillファイルアップロード
    const killfileHander = (event:ChangeEvent<HTMLInputElement>) => {
        if(event.target.files){
            setSelectedKillFile(event.target.files[0]);
        }
    } 

    const killfileUploadHander = async (index:number) => {
        if(!selectedKillFile){
            alert('Please select a file first.');
            return;
        }

        const formData = new FormData();
        formData.append('file', selectedKillFile);
        formData.append('directry_name', containerList[index].Names);
        formData.append('filetype', 'killprocess');

        try {
          const response = await axios.post('https://(バックエンドAPI)/student/post_file', formData, {
            headers: {
              'Content-Type': 'multipart/form-data',
            },
          });
          console.log(response.data);
          alert('不許可プロセスファイルを設定しました');
          fetchAllFiles();
        } catch (error) {
            console.error('Error uploading file: ', error);
            alert('Error uploading file');
        }
    };

    //ホワイトリストファイルアップロード
    const whitelistHander = (event:ChangeEvent<HTMLInputElement>) => {
        if(event.target.files){
            setSelectedKillFile(event.target.files[0]);
        }
    } 

    const whitelistUploadHander = async (index:number) => {
        if(!selectedKillFile){
            alert('Please select a file first.');
            return;
        }

        const formData = new FormData();
        formData.append('file', selectedKillFile);
        formData.append('directry_name', containerList[index].Names);
        formData.append('filetype', 'whitelist');

        try {
          const response = await axios.post('https://(バックエンドAPI)/student/post_file', formData, {
            headers: {
              'Content-Type': 'multipart/form-data',
            },
          });
          console.log(response.data);
          alert('whitelistを設定しました');
          fetchAllFiles();
        } catch (error) {
            console.error('Error uploading file: ', error);
            alert('Error uploading file');
        }
    };

    //pythonコードでコンテナ作成
    const CreateContainer = async () => {
        console.log("科目名:", courseName);

        const data = {
            container_name: courseName
        };
            

        const formData = new FormData();
        formData.append("container", JSON.stringify(data));
        
        try {
            const response = await axios.post('https://(バックエンドAPI)/student/create_test_container', 
                formData,
                {
                    headers: {
                    'Content-Type': 'multipart/form-data',
                    'Accept': 'application/json',
                    'X-Requested-With': 'XMLHttpRequest',
                },
            });

            
            if (response.data.stdout) {
                setResult(`${courseName}を作成しました`);
            } else if (response.data.stderr) {
                setResult(`${courseName}の作成に失敗しました`);
            } else {
                setResult('No output received');
            }

        } catch (error) {
            setResult(`Fetch error: ${error}`);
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
                        { ...container, Result: `削除成功` } : container
                    ))
                );
            } else {
                setContainerList(prevList =>
                    prevList.map((container =>
                        container.ID === containerList[index].ID ?
                        { ...container, Result: `削除失敗` } : container
                    ))
                );
            }

            await fetchContainers();
        } catch (error) {
            setResult(`Fetch error: ${error}`);
        }
    };

    //VMフォーム送信
    const handleSubmit = async (event: React.FormEvent, index:number) => {
        event.preventDefault();

        const formData = new FormData();
        formData.append('container_name', containerList[index].Names);
        formData.append('vmset', selectedOption[index]);

        console.log("VM Sending data:", containerList[index].Names, selectedOption[index]);
    
        try {
            const response = await axios.post('https://(バックエンドAPI)/student/set_vm_block_setting', 
                formData,
                {
                    headers: {
                    'Content-Type': 'application/json',
                    'Access-Control-Allow-Origin': '*',
                    'Accept': 'application/json',
                    'X-Requested-With': 'XMLHttpRequest',
                },
            });

            alert('設定完了');
            console.log("サーバからのレスポンス:", response.data);
        } catch (error) {
            alert("通信エラー");
            console.error("通信エラー:", error);
        }
    }

    return (
        <div>
            {username ? (
            <div className='container'>
                <Box display="flex" justifyContent="space-between" width="100%">
                    <Button variant="contained" color="primary" onClick={() => navigate("/home", {state: {username}})}>戻る</Button>
                    <Button variant="contained" color="primary" onClick={() => navigate("/studentpage", {state: {username}})}>学生画面へ</Button>
                </Box>
                <h1>試験用サーバ</h1>
                <input
                    type="text"
                    value={courseName}
                    onChange={(e) => setCourseName(e.target.value)}
                    placeholder="科目名"
                />
                <br/>
                <button onClick={CreateContainer}>作成</button>
                <pre>{result}</pre><br/>
                <br/>
                <table>
                    <colgroup>
                        <col style={{ width: "11%" }} />
                        <col style={{ width: "22%" }} />
                        <col style={{ width: "22%" }} />
                        <col style={{ width: "22%" }} />
                        <col style={{ width: "13%" }} />
                        <col style={{ width: "5%" }} />
                        <col style={{ width: "5%" }} />
                    </colgroup>
                    <thead>
                        <tr>
                            <th>コンテナ名</th>
                            <th>whitelistファイル(.txt)</th>
                            <th>試験ファイル(.md)</th>
                            <th>不許可プロセスファイル(.txt)</th>
                            <th>時間設定(分)</th>
                            <th>VM設定</th>
                            <th>コンテナ削除</th>
                        </tr>
                    </thead>
                    <tbody>
                        {containerList.map((container, index) => (
                            <tr key={index}>
                                <td><Link to="/home/testserver/testset" state={{container, username}}>{container.JpName}</Link></td>
                                <td>
                                    <div>
                                        <input type="file" onChange={whitelistHander} />
                                        <button onClick={() => whitelistUploadHander(index)}>Upload</button>
                                    </div>
                                    {container.whitelist ? (
                                        <div>
                                            ファイル: (設定済み)
                                        </div>
                                    ) : (
                                        <div>
                                            ファイル: (未設定)
                                        </div>
                                    )}
                                </td>
                                <td>
                                    <div>
                                        <input type="file" onChange={fileSelectedHander} />
                                        <button onClick={() => fileUploadHander(index)}>Upload</button>
                                    </div>
                                    {container.test ? (
                                        <div>
                                            ファイル: (設定済み)
                                        </div>
                                    ) : (
                                        <div>
                                            ファイル: (未設定)
                                        </div>
                                    )}
                                </td>
                                <td>
                                    <div>
                                        <input type="file" onChange={killfileHander} />
                                        <button onClick={() => killfileUploadHander(index)}>Upload</button>
                                    </div>
                                    {container.kill ? (
                                        <div>
                                            ファイル: (設定済み)
                                        </div>
                                    ) : (
                                        <div>
                                            ファイル: (未設定)
                                        </div>
                                    )}
                                </td>
                                <td>
                                    <label>
                                        <input type="text" value={inputTime[index]} onChange={(event) => timeset(event, index)} placeholder="(例) 60"/>
                                    </label>
                                    <button onClick={() => TestTime(index)}>試験時間設定</button>
                                </td>
                                <td>
                                    <form onSubmit={(e) => handleSubmit(e, index)}>
                                        <label>
                                            許可
                                            <input
                                                type="radio"
                                                value="True"
                                                checked={selectedOption[index] === "True"}
                                                onChange={(event) => handleOptionChange(event, index)}
                                            />
                                        </label><br/>
                                        <label>
                                            不許可
                                            <input
                                                type="radio"
                                                value="False"
                                                checked={selectedOption[index] === "False"}
                                                onChange={(event) => handleOptionChange(event, index)}
                                            />
                                        </label><br/>
                                        <button type="submit">送信</button>
                                    </form>
                                </td>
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

const mysql = require('mysql2/promise');
const fs = require('fs/promises');

async function importData() {
    let connection;
    try {
        connection = await mysql.createConnection({
            host: 'localhost',
            user: 'root',
            password: '', 
            database: 'finalexams'
        });

        console.log('Connected to finalexams database.');

        async function parseCsvFile(filePath) {
            const fileContent = await fs.readFile(filePath, 'utf-8');
            // Splits by line and then by comma for each row
            return fileContent.trim().split(/\r?\n/).map(line => line.split(','));
        }

        // 1. Candidates
        const candidatesData = await parseCsvFile('candidates.txt');
        for (const row of candidatesData) {
            await connection.execute('INSERT IGNORE INTO candidates (id, studentname, grade, class) VALUES (?, ?, ?, ?)', row);
        }

        // 2. Teachers
        const teachersData = await parseCsvFile('teachers.txt');
        for (const row of teachersData) {
            await connection.execute('INSERT IGNORE INTO teachers (id, tname) VALUES (?, ?)', row);
        }

        // 3. Exams
        const examsData = await parseCsvFile('exams.txt');
        for (const row of examsData) {
            await connection.execute('INSERT IGNORE INTO exams (id, committee, subject, candidateid, teacherid) VALUES (?, ?, ?, ?, ?)', row);
        }

        console.log('Data imported successfully into rows!');
    } catch (error) {
        console.error('Import Error:', error);
    } finally {
        if (connection) await connection.end();
    }
}

importData();
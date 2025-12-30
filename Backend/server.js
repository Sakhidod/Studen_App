const express = require('express');
const mysql = require('mysql2/promise');
const bodyParser = require('body-parser');
const jwt = require('jsonwebtoken');
const swaggerUi = require('swagger-ui-express');
const swaggerSpec = require('./swagger');

const JWT_SECRET = '1234';
const app = express();
const port = 3000; 

app.use(bodyParser.json());

// Serve OpenAPI/Swagger documentation
app.use('/api-docs', swaggerUi.serve, swaggerUi.setup(swaggerSpec));

// Database Connection Pool
const dbConfig = {
    host: 'localhost',
    user: 'root',
    password: '',
    database: 'finalexams'
};

const pool = mysql.createPool(dbConfig);

// Middleware for Authentication (CUD operations)
function authenticateToken(req, res, next) {
    const authHeader = req.headers['authorization'];
    const token = authHeader && authHeader.split(' ')[1]; 

    if (token == null) return res.status(401).json({ message: "Token missing" });

    jwt.verify(token, JWT_SECRET, (err, user) => {
        if (err) return res.status(403).json({ message: "Token invalid or expired" });
        req.user = user; 
        next(); 
    });
}

// --- AUTHENTICATION ---
app.post('/login', (req, res) => {
    const { username, password } = req.body;
    // Simple test credentials
    if (username === 'testuser' && password === 'password') {
        const user = { username: username }; 
        const token = jwt.sign(user, JWT_SECRET, { expiresIn: '1h' });
        res.json({ token });
    } else {
        res.status(401).json({ message: 'Invalid credentials' });
    }
});

// --- CRUD OPERATIONS (exams table) ---

// READ: Get all exams
app.get('/exams', async (req, res) => {
    try {
        const [rows] = await pool.query('SELECT * FROM exams');
        res.json(rows);
    } catch (error) {
        res.status(500).json({ error: error.message });
    }
});

// CREATE: Add new exam (Protected)
app.post('/exams', authenticateToken, async (req, res) => {
    try {
        const { id, committee, subject, candidateid, teacherid } = req.body;
        await pool.query(
            'INSERT INTO exams (id, committee, subject, candidateid, teacherid) VALUES (?, ?, ?, ?, ?)',
            [id, committee, subject, candidateid, teacherid]
        );
        res.status(201).json({ message: "Exam created successfully" });
    } catch (error) {
        res.status(500).json({ error: error.message });
    }
});

// UPDATE: Update exam (Protected)
app.put('/exams/:id', authenticateToken, async (req, res) => {
    try {
        const { committee, subject, candidateid, teacherid } = req.body;
        const [result] = await pool.query(
            'UPDATE exams SET committee = ?, subject = ?, candidateid = ?, teacherid = ? WHERE id = ?',
            [committee, subject, candidateid, teacherid, req.params.id]
        );
        if (result.affectedRows === 0) return res.status(404).send("Exam not found");
        res.json({ message: "Exam updated successfully" });
    } catch (error) {
        res.status(500).json({ error: error.message });
    }
});

// DELETE: Remove exam (Protected)
app.delete('/exams/:id', authenticateToken, async (req, res) => {
    try {
        const [result] = await pool.query('DELETE FROM exams WHERE id = ?', [req.params.id]);
        if (result.affectedRows === 0) return res.status(404).send("Exam not found");
        res.json({ message: "Exam deleted successfully" });
    } catch (error) {
        res.status(500).json({ error: error.message });
    }
});

// --- MANDATORY QUERIES ---

// Query 1: List student names in specific grade and class (Alphabetical)
app.get('/query/students/:grade/:class', async (req, res) => {
    try {
        const { grade, class: className } = req.params;
        const [rows] = await pool.query(
            'SELECT studentname FROM candidates WHERE grade = ? AND class = ? ORDER BY studentname ASC',
            [grade, className]
        );
        res.json(rows.map(r => r.studentname));
    } catch (error) {
        res.status(500).json({ error: error.message });
    }
});

// Query 2: Number of students in each class of a specific grade
app.get('/query/stats/:grade', async (req, res) => {
    try {
        const { grade } = req.params;
        const [rows] = await pool.query(
            'SELECT grade, class, COUNT(*) as student_count FROM candidates WHERE grade = ? GROUP BY class',
            [grade]
        );
        res.json(rows);
    } catch (error) {
        res.status(500).json({ error: error.message });
    }
});

// Query 3: Names of teachers for a specific subject
app.get('/query/teachers/:subject', async (req, res) => {
    try {
        const { subject } = req.params;
        const [rows] = await pool.query(
            'SELECT DISTINCT t.tname FROM teachers t JOIN exams e ON t.id = e.teacherid WHERE e.subject = ?',
            [subject]
        );
        res.json(rows.map(r => r.tname));
    } catch (error) {
        res.status(500).json({ error: error.message });
    }
});

app.listen(port, () => {
    console.log(`Final Exams Server running at http://localhost:${port}`);
    console.log(`Documentation available at http://localhost:${port}/api-docs`);
});
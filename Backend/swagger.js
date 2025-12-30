const YAML = require('yamljs');
const path = require('path');

// Load the OpenAPI specification file
const swaggerSpec = YAML.load(path.join(__dirname, 'swagger.yaml'));

module.exports = swaggerSpec;
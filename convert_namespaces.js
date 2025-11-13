const fs = require('fs');
const path = require('path');

function convertFile(filepath) {
    try {
        // Read the file
        let content = fs.readFileSync(filepath, 'utf8');
        
        // Check if this file has a file-scoped namespace (namespace Name;)
        const namespacePattern = /^namespace\s+([^{;]+);\s*$/m;
        const match = content.match(namespacePattern);
        
        if (!match) {
            return { success: false, reason: 'no-match' };
        }
        
        const namespaceName = match[1].trim();
        const lines = content.split(/\r?\n/);
        const newLines = [];
        let namespaceConverted = false;
        let skipNext = false;
        
        for (let i = 0; i < lines.length; i++) {
            if (skipNext) {
                skipNext = false;
                continue;
            }
            
            const line = lines[i];
            
            // Check if this is the namespace line
            if (/^namespace\s+[^{;]+;\s*$/.test(line) && !namespaceConverted) {
                // Convert to block-scoped namespace
                newLines.push(`namespace ${namespaceName}`);
                newLines.push('{');
                namespaceConverted = true;
                
                // Skip the next line if it's empty
                if (i + 1 < lines.length && lines[i + 1].trim() === '') {
                    skipNext = true;
                }
            } else if (namespaceConverted) {
                // Indent all content after namespace declaration
                if (line.trim() === '') {
                    newLines.push(line);
                } else {
                    newLines.push('  ' + line);
                }
            } else {
                newLines.push(line);
            }
        }
        
        // Add closing brace if we converted a namespace
        if (namespaceConverted) {
            // Remove trailing empty lines
            while (newLines.length > 0 && newLines[newLines.length - 1].trim() === '') {
                newLines.pop();
            }
            newLines.push('}');
            newLines.push(''); // Add final newline
        }
        
        // Write back
        const newContent = newLines.join('\n');
        fs.writeFileSync(filepath, newContent, 'utf8');
        
        return { success: true };
    } catch (e) {
        return { success: false, reason: e.message };
    }
}

function walkDir(dir, excludeDirs, callback) {
    const files = fs.readdirSync(dir);
    
    files.forEach(file => {
        const filepath = path.join(dir, file);
        const stat = fs.statSync(filepath);
        
        if (stat.isDirectory()) {
            if (!excludeDirs.includes(file)) {
                walkDir(filepath, excludeDirs, callback);
            }
        } else if (file.endsWith('.cs')) {
            callback(filepath);
        }
    });
}

function main() {
    const rootDir = 'G:\\GAuto_Auto_None';
    const excludeDirs = ['Backup', 'Backup1', 'bin', 'obj', '.vs'];
    
    let convertedCount = 0;
    let errorCount = 0;
    let skippedCount = 0;
    
    console.log(`Scanning for C# files in ${rootDir}...`);
    
    walkDir(rootDir, excludeDirs, (filepath) => {
        const relativePath = path.relative(rootDir, filepath);
        const result = convertFile(filepath);
        
        if (result.success) {
            convertedCount++;
            console.log(`✓ Converted: ${relativePath}`);
        } else if (result.reason === 'no-match') {
            skippedCount++;
        } else {
            errorCount++;
            console.log(`✗ Error in ${relativePath}: ${result.reason}`);
        }
    });
    
    console.log('\n' + '='.repeat(60));
    console.log('Conversion complete!');
    console.log(`Files converted: ${convertedCount}`);
    console.log(`Files skipped: ${skippedCount}`);
    console.log(`Errors: ${errorCount}`);
    console.log('='.repeat(60));
}

main();

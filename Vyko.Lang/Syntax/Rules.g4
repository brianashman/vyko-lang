grammar Rules;

pathValue : STRING | ('$' IDENTIFIER);

STRING
    : '"' (~["\r\n])* '"'
    ;

IDENTIFIER : [a-zA-Z_][a-zA-Z_0-9]*;
identifier
    : IDENTIFIER
    | 'sourcePath'
    | 'outputPath'
    | 'recursive'
    | 'storage';

NUMBER : [0-9]+;

variableDeclaration : 'let' identifier '=' expression;

expression
    : expression ('*' | '/') expression
    | expression ('+' | '-') expression
    | '(' expression ')'
    | NUMBER
    | '$' IDENTIFIER
    | STRING
    ;

WS: [ \t\r\n]+ -> skip;
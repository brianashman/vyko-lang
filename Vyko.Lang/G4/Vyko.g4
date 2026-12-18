grammar Vyko;

import IntegrityCommand;

program
    : variableDeclaration*
    | integrityCommand
     EOF;




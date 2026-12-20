grammar IntegrityCommand;

import Rules;

integrityCommand: 'integrity' ':' integrityMode '{' statement '}';

integrityMode : ('createbaseline' | 'monitorbaseline');

statement : (variableDeclaration | baselineOptions)*;

baselineOptions
    : 
    (
        sourcePathStatement 
        | storageProviderStatement
        | recursiveStatement
    );

recursiveStatement : 'recursive' ':' ('true' | 'false');
sourcePathStatement : 'sourcePath' ':' pathValue;
outputPathStatement : 'outputPath' ':' pathValue;

//Storage
storageProviderStatement 
    : ('storage' | 'storageOptions') ':' storageProviderOptions;

//local and filesystem represent the same concept('filesystem' in this case is an alias for 'local')
storageProviderOptions :
    (
        'local' '{' localStorageProviderOptions '}'
        | 'filesystem' '{' localStorageProviderOptions '}'
        | 'console' 
        | 'azure' '{' azureStorageProviderOptions '}'
    );

//local options
localStorageProviderOptions : outputPathStatement;

//azure options
azureStorageProviderOptions 
    : (azureStorageAccount azureContainerName) | (azureContainerName azureStorageAccount);

azureStorageAccount : 'storageAccount' ':' STRING;
azureContainerName : 'containerName' ':' STRING;
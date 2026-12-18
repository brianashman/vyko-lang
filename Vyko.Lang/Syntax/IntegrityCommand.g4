grammar IntegrityCommand;

import Rules;

integrityCommand: 'integrity' ':' integrityMode '{' statement '}';

integrityMode : ('createbaseline' | 'monitorbaseline');

statement : baselineOptions;

baselineOptions
    : 
    (
        sourcePathStatement 
        | storageProviderStatement
        | outputPathStatement
        | recursiveStatement
    )*;

recursiveStatement : 'recursive' '=' ('true' | 'false');
sourcePathStatement : 'sourcePath' '=' pathValue;
outputPathStatement : 'outputPath' '=' pathValue;

//Storage

//local and filesystem represent the same concept('filesystem' in this case is an alias for 'local')
storageProviderStatement 
    : 'storage'
    '{'
    (
        'local' 
        | 'filesystem' 
        | 'console' 
        | 'azure' azureStorageProviderOptions
    )
    '}';

//azure options
azureStorageProviderOptions 
    : 'azureOptions' 
    '{' 
        (azureStorageAccount azureContainerName) | (azureContainerName azureStorageAccount) 
    '}';

azureStorageAccount : 'storageAccount' '=' STRING;
azureContainerName : 'containerName' '=' STRING;


window.AIStudio = {

getCode:function(){

return editor.getValue();

},

setCode:function(code){

editor.setValue(code);

},

insertCode:function(code){

editor.trigger('keyboard','type',{text:code});

},

showGhost:function(text){

const pos = editor.getPosition();

editor.executeEdits("ghost",[
{
range:new monaco.Range(
pos.lineNumber,
pos.column,
pos.lineNumber,
pos.column
),
text:text,
forceMoveMarkers:true
}
]);

},

markError:function(line,message){

monaco.editor.setModelMarkers(
editor.getModel(),
"AI",
[
{
startLineNumber:line,
startColumn:1,
endLineNumber:line,
endColumn:10,
message:message,
severity:monaco.MarkerSeverity.Error
}
]
);

}

};


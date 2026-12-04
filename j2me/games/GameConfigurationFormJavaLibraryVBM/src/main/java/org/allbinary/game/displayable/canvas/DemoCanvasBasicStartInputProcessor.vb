' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class DemoCanvasBasicStartInputProcessor
        Inherits BasicMenuInputProcessor
    

        Public Sub New(ByVal gameKeyEventList As BasicArrayList, ByVal gameCanvas As RunnableCanvas)
            MyBase.New(gameKeyEventList, -1, gameCanvas)
        
        End Sub
    

        Public Overloads Overrides Function processInputList() As Integer
        Dim list As BasicArrayList = Me.getGameKeyEventList()
        Dim size As Integer = list.size()
        Dim gameKeyEvent_ As GameKeyEvent = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            gameKeyEvent_ = CType(list.f_objectArray(index), GameKeyEvent)
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Start GameKey: ").append(StringUtil.getInstance().toString(gameKeyEvent_))), Me, GameInputStrings.getInstance().f_PROCESS_INPUT)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.getCanvas().getCustomCommandListener().commandAction(GameCommandsFactory.getInstance().f_START_COMMAND, NullCanvas.f_NULL_CANVAS)
        Return size
        End Function
    End Class

End Namespace


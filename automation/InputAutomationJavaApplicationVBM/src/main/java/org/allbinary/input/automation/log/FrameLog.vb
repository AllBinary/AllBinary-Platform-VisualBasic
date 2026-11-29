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

    Public Class FrameLog
        Public f_frame As Object
        Public f_infoStringBuffer As StringMaker
        Public f_actionsStringBuffer As StringMaker
        Public Shared f_frameBytes As SByte()
        Public Shared f_info As SByte()
        Public Shared f_actions As SByte()

        Shared Sub New()
            FrameLog.f_frameBytes = JString.getBytes(JString.newString("Frame: "))
            FrameLog.f_info = JString.getBytes(JString.newString(("Info: " & ChrW(10) & "")))
            FrameLog.f_actions = JString.getBytes(JString.newString(("Actions: " & ChrW(10) & "")))
        End Sub

        Private Sub jfields_FrameLog()
            Me.f_infoStringBuffer = New StringMaker()
            Me.f_actionsStringBuffer = New StringMaker()
        End Sub
    

        Public Sub New(ByVal frame As Object)
            Me.jfields_FrameLog()
        Me.f_frame = frame
        End Sub
    

        Public Overridable Overloads Sub addInfo(ByVal infoString As String)
        Me.f_infoStringBuffer.append(infoString)
        End Sub
    

        Public Overridable Overloads Sub addActions(ByVal vectorOfStrings As BasicArrayList)
        Dim size As Integer = vectorOfStrings.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.addAction(CType(vectorOfStrings.[get](index), String))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub addAction(ByVal action As String)
        Me.f_actionsStringBuffer.append(action)
        Me.f_actionsStringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        End Sub
    

        Public Overridable Overloads Sub write()
        Dim filePathStringBuffer As StringMaker = New StringMaker()
        filePathStringBuffer.append(ImageOutputData.f_SAVE_PATH)
        filePathStringBuffer.append(LongUtil.fillIn(JR.toString(Me.f_frame)))
        filePathStringBuffer.append(".txt")
        Dim filePath As String = JR.toString(filePathStringBuffer)
        Dim fileOutputStream As FileOutputStream = New FileOutputStream(New File(filePath))
        fileOutputStream.write(FrameLog.f_frameBytes)
        fileOutputStream.write(JString.getBytes(JR.toString(Me.getFrame())))
        fileOutputStream.write(ChrW(10))
        fileOutputStream.write(FrameLog.f_info)
        fileOutputStream.write(JString.getBytes(JR.toString(Me.f_infoStringBuffer)))
        fileOutputStream.write(ChrW(10))
        fileOutputStream.write(FrameLog.f_actions)
        fileOutputStream.write(JString.getBytes(JR.toString(Me.f_actionsStringBuffer)))
        fileOutputStream.close()
        End Sub
    

        Public Overridable Overloads Function getFrame() As Object
        Return Me.f_frame
        End Function
    End Class

End Namespace


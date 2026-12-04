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

    Public Class HighScore
        Public f_id As Integer
        Public f_name As String
        Public f_gameInfo As GameInfo
        Public f_score As Long
        Public f_scoreString As String
    

        Public Sub New(ByVal id_ As Integer, ByVal name As String, ByVal gameInfo_ As GameInfo, ByVal score As Long)
        Me.f_id = id_
        Me.f_name = name
        Me.f_gameInfo = gameInfo_
        Me.f_score = score
        Me.f_scoreString = JLong.toString(Me.f_score)
        End Sub
    

        Public Overridable Overloads Function getId() As Integer
        Return Me.f_id
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getScore() As Long
        Return Me.f_score
        End Function
    

        Public Overridable Overloads Function getAsBytes() As SByte()
        Dim byteArrayOutputStream_ As ByteArrayOutputStream = New ByteArrayOutputStream()
        Dim outputStream As DataOutputStream = New DataOutputStream(byteArrayOutputStream_)
        outputStream.writeUTF(Me.getName())
        outputStream.writeLong(Me.getScore())
        Return byteArrayOutputStream_.toByteArray()
        End Function
    

        Public Overridable Overloads Function getGameInfo() As GameInfo
        Return Me.f_gameInfo
        End Function
    

        Public Overridable Overloads Function getScoreString() As String
        Return Me.f_scoreString
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overrides Function ToString() As String
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Return JR.toString(New StringMaker().append(Me.f_name).append(commonSeps_.f_COLON).appendlong(Me.f_score).append(commonSeps_.f_FORWARD_SLASH).append(Me.f_scoreString))
        End Function
    End Class

End Namespace


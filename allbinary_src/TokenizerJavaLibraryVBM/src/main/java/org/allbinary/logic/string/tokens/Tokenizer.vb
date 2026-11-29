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

    Public Class Tokenizer
        Public f_sep As String
        Public f_endSep As String

        Private Sub jfields_Tokenizer()
            Me.f_endSep = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Sub New(ByVal sep As String)
            Me.jfields_Tokenizer()
        If TsUtil.getInstance().compareTo(sep, StringUtil.getInstance().f_EMPTY_STRING) = 0 Then
            Throw JR.toThrow(New JException("Sep provided is not valid"))
        End If
        Me.f_sep = sep
        End Sub
    

        Public Overridable Overloads Sub setSep(ByVal sep As String)
        Me.f_sep = sep
        End Sub
    

        Public Overridable Overloads Sub setEndSep(ByVal endSep As String)
        Me.f_endSep = endSep
        End Sub
    

        Public Overridable Overloads Function getInsideSep(ByVal [string] As String) As BasicArrayList
        Dim tokenList As BasicArrayList = New BasicArrayListD()
        Dim index As Integer = 0
        Dim size As Integer = JString.length([string])
        Do While index < size
            index = JString.indexOf([string], Me.f_sep, index)
            If index <> (-1) Then
                Dim [end] As Integer = JString.indexOf([string], Me.f_endSep, index + JString.length(Me.f_sep))
                If [end] <> (-1) Then
                    tokenList.add(JString.substring([string], index + JString.length(Me.f_sep), [end] - (JString.length(Me.f_endSep) - 1)))
                    index = [end] + JString.length(Me.f_endSep)
                Else
                End If
            Else
                GoTo jbreak1
            End If
        jcontinue1:
        Loop
        jbreak1:
        Return tokenList
        End Function
    

        Public Overridable Overloads Function getTokensFromString(ByVal [string] As String, ByVal tokenVector As BasicArrayList) As BasicArrayList
        Dim index As Integer = 0
        Dim [end] As Integer = 0
        Do While index < JString.length([string])
            [end] = JString.indexOf([string], Me.f_sep, index)
            If [end] <> (-1) Then
                tokenVector.add(JString.substring([string], index, [end]))
                index = [end] + JString.length(Me.f_sep)
            Else
                tokenVector.add(JString.substring([string], index, JString.length([string])))
                GoTo jbreak2
            End If
        jcontinue2:
        Loop
        jbreak2:
        Return tokenVector
        End Function
    

        Public Overridable Overloads Function getTokens(ByVal stringVector As BasicArrayList) As ABHashtable
        Dim tokenHashtable As ABHashtable = StdUtil.getInstance().createHashtable()
        Dim [string] As String = StringUtil.getInstance().f_EMPTY_STRING
        Dim [end] As Integer = 0
        Dim size As Integer = stringVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            [string] = CType(stringVector.f_objectArray(index), String)
            [end] = JString.indexOf([string], Me.f_sep)
            If [end] >= 0 Then
                tokenHashtable.put(JString.substring([string], 0, [end]), JString.substring([string], [end] + 1, JString.length([string])))
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return tokenHashtable
        End Function
    End Class

End Namespace


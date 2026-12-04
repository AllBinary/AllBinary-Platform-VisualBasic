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

    Public Class LogBuffer
        Public f_logUtil As LogUtil
        Public f_logEntryVector As BasicArrayList

        Private Sub jfields_LogBuffer()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_LogBuffer()
        Me.f_logEntryVector = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub add(ByVal log_ As Log)
        Me.f_logEntryVector.add(log_)
        End Sub
    

        Public Overridable Overloads Sub logAll()
        Dim size As Integer = Me.f_logEntryVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim log_ As Log = CType(Me.f_logEntryVector.[get](index), Log)
            Me.f_logUtil.putL(log_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace


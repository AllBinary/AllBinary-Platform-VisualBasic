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

    Public Class KeylessBasicArrayListCache
        Inherits IndexedBasicArrayListCache
        Public f_logUtil As LogUtil
        Public f_basicArrayListUtil As BasicArrayListUtil

        Private Sub jfields_KeylessBasicArrayListCache()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_KeylessBasicArrayListCache()
        End Sub
    

        Public Overridable Overloads Function [get]() As BasicArrayList
        Try
            If Me.f_index >= Me.f_list.size() Then
                Me.addDefault()
            End If
            Dim list As BasicArrayList = CType(Me.getAt(JR.postInc(Me.f_index)), BasicArrayList)
            Return list
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_GET, e)
            Return Me.f_basicArrayListUtil.getImmutableInstance()
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Sub clear()
        MyBase.clear()
        Dim basicArrayList_ As BasicArrayList = Nothing
        If True Then
        Dim index As Integer = Me.f_list.size() - 1
        Do While index >= 0
            basicArrayList_ = (CType(Me.f_list.f_objectArray(index), BasicArrayList))
            basicArrayList_.clear()
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Function log() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("S: ")
        stringBuffer.appendint(Me.f_list.size())
        Dim S_LABEL As String = " s: "
        Dim basicArrayList_ As BasicArrayList = Nothing
        If True Then
        Dim index As Integer = Me.f_list.size() - 1
        Do While index >= 0
            stringBuffer.append(S_LABEL)
            basicArrayList_ = (CType(Me.f_list.f_objectArray(index), BasicArrayList))
            stringBuffer.appendint(basicArrayList_.size())
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace


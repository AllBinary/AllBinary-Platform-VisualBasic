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

    Public Class BasicTouchButtonsBuilder
        Inherits BaseTouchInput
        Public f_logUtil As LogUtil
        Public Shared f_SINGLETON As BasicTouchButtonsBuilder

        Shared Sub New()
            BasicTouchButtonsBuilder.f_SINGLETON = New BasicTouchButtonsBuilder()
        End Sub

        Public Sub New()
            Me.jfields_BasicTouchButtonsBuilder()
        End Sub

        Private Sub jfields_BasicTouchButtonsBuilder()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As BaseTouchInput
        Return BasicTouchButtonsBuilder.f_SINGLETON
        End Function
    

        Public Overloads Overrides Function getList() As BasicArrayList
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_GET_LIST)
            Dim list As BasicArrayList = New BasicArrayListD()
            Return list
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_GET_LIST, e)
            Return BasicArrayListUtil.getInstance().getImmutableInstance()
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace


' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NumberStringHudFactory
        Public f_NULL_NUMBER_STRING_HUD As NumberStringHud
        Public Shared f_instance As Object

        Shared Sub New()
            NumberStringHudFactory.f_instance = NullUtil.getInstance()
        End Sub

        Public Sub New()
            Me.jfields_NumberStringHudFactory()
        End Sub

        Private Sub jfields_NumberStringHudFactory()
            Me.f_NULL_NUMBER_STRING_HUD = Me.createHud()
        End Sub
    

        Public Shared Overloads Function getInstance() As NumberStringHudFactory
        If JR.same(NumberStringHudFactory.f_instance, NullUtil.getInstance()) Then
            NumberStringHudFactory.f_instance = New NumberStringHudFactory()
        End If
        Return CType(NumberStringHudFactory.f_instance, NumberStringHudFactory)
        End Function
    

        Public Overridable Overloads Function createHud() As NumberStringHud
        Try
            Return New NumberStringHud(StringUtil.getInstance().f_EMPTY_STRING, 9, BasicHudFactory.getInstance().f_ABSOLUTE, 1, 0, BasicColorFactory.getInstance().f_NULL_COLOR)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            logUtil_.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_CONSTRUCTOR, e)
            Throw JR.toThrow(New JRuntimeException())
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace


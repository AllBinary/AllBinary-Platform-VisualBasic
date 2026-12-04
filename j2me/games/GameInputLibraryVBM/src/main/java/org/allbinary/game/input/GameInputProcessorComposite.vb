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

    Public Class GameInputProcessorComposite
        Inherits PlayerGameInput
        Public f_name As String
        Public f_gameInputProcessorInterface As GameInputProcessorInterface
        Public f_NAME_LABEL As String

        Private Sub jfields_GameInputProcessorComposite()
            Me.f_NAME_LABEL = " GameInputProcessorInterface: "
        End Sub
    

        Public Sub New(ByVal name As String, ByVal gameInputProcessorInterface_ As GameInputProcessorInterface)
            MyBase.New(New BasicArrayListD(), New BasicArrayListD(), -1)
            Me.jfields_GameInputProcessorComposite()
        
        Me.f_name = name
        Me.f_gameInputProcessorInterface = gameInputProcessorInterface_
        End Sub
    

        Public Overloads Overrides Sub update()
        Try
            Dim list As BasicArrayList = Me.getGameKeyEventList()
            Me.f_gameInputProcessorInterface.onInput(list)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_UPDATE, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append(MyBase.ToString()).append(Me.f_NAME_LABEL).append(Me.f_name))
        End Function
    End Class

End Namespace


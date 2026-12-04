' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class RepaintRunnable
        Inherits ARunnable
        Public f_canvas As Canvas
    

        Public Sub New(ByVal canvas_ As Canvas)
        Me.f_canvas = canvas_
        End Sub
    

        Public Overloads Overrides Sub run()
        Try
            Me.f_canvas.repaint()
            DisplayInfoSingleton.getInstance().process()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            logUtil_.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace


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

    Public Class LazyProgressCanvas
        Inherits ProgressCanvas
    

        Public Sub New(ByVal title As String, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(title, backgroundBasicColor, foregroundBasicColor)
        
        End Sub
    

        Public Overloads Overrides Sub start()
        MyBase.start()
        Me.f_hasPainted = False
        End Sub
    

        Public Overloads Overrides Sub [end]()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_END_METHOD_NAME)
            Me.endActual()
            Me.f_paintable = Me.f_GAUGE_PAINTABLE
            ImageCacheFactory.getInstance().runTask()
            ImageCacheFactory.getInstance().progressEnded()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.putF(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_END_METHOD_NAME)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub inGame()
        Me.f_inGameProcessor = Processor.getInstance()
        End Sub
    

        Public Overloads Overrides Sub endFromInitialLazyLoadingComplete()
        MyBase.endFromInitialLazyLoadingComplete()
        Me.f_paintable = NullPaintable.getInstance()
        End Sub
    

        Public Overloads Overrides Sub endIfPaintedSinceStart()
        If (JR.same(Me.f_paintable, Me.f_GAUGE_PAINTABLE)) AndAlso Me.f_hasPainted Then
            Me.endFromInitialLazyLoadingComplete()
        End If
        End Sub
    End Class

End Namespace


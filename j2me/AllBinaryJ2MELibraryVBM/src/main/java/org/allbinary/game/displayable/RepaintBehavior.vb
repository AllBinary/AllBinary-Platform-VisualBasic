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

    Public Class RepaintBehavior
        Public f_logUtil As LogUtil
        Public f_NAME As String
        Public Shared f_instance As RepaintBehavior

        Shared Sub New()
            RepaintBehavior.f_instance = New RepaintBehavior()
        End Sub

        Public Sub New()
            Me.jfields_RepaintBehavior()
        End Sub

        Private Sub jfields_RepaintBehavior()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_NAME = "RepaintBehavior"
        End Sub
    

        Public Shared Overloads Function getInstance() As RepaintBehavior
        Return RepaintBehavior.f_instance
        End Function
    

        Public Overridable Overloads Sub repaint(ByVal canvas As Canvas)
        End Sub
    

        Public Overridable Overloads Sub onChangeRepaint(ByVal canvas As Canvas)
        Dim features As Features = Features.getInstance()
        Dim openGLFeatureFactory As OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
        If features.isFeature(openGLFeatureFactory.f_OPENGL) Then
            DisplayInfoSingleton.getInstance().process()
        Else
            Dim thread As Thread = New Thread(New RepaintRunnable(canvas), Me.f_NAME)
            thread.start()
        End If
        End Sub
    End Class

End Namespace


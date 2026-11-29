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

    Public Class AlwaysRepaintBehavior
        Inherits RepaintBehavior
        Public f_NAME As String
        Public Shared f_instanceC As AlwaysRepaintBehavior

        Shared Sub New()
            AlwaysRepaintBehavior.f_instanceC = New AlwaysRepaintBehavior()
        End Sub

        Public Sub New()
            Me.jfields_AlwaysRepaintBehavior()
        End Sub

        Private Sub jfields_AlwaysRepaintBehavior()
            Me.f_NAME = "AlwaysRepaintBehavior"
        End Sub
    

        Public Shared Overloads Function getInstance() As AlwaysRepaintBehavior
        Return AlwaysRepaintBehavior.f_instanceC
        End Function
    

        Public Overloads Overrides Sub repaint(ByVal canvas As Canvas)
        Dim features As Features = Features.getInstance()
        Dim openGLFeatureFactory As OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
        If features.isFeature(openGLFeatureFactory.f_OPENGL) Then
            DisplayInfoSingleton.getInstance().process()
        Else
            Dim thread As Thread = New Thread(New RepaintRunnable(canvas), Me.f_NAME)
            thread.start()
        End If
        End Sub
    

        Public Overloads Overrides Sub onChangeRepaint(ByVal canvas As Canvas)
        End Sub
    End Class

End Namespace


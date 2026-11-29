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

    Public Class RendererStrings
        Public f_ON_SURFACE_CREATED As String
        Public f_ON_SURFACE_CHANGED As String
        Public f_ON_DRAW_FRAME As String
        Public f_ON_DRAW_FRAME_THREED As String
        Public f_ON_DRAW_FRAME_2D As String
        Public Shared f_instance As RendererStrings

        Shared Sub New()
            RendererStrings.f_instance = New RendererStrings()
        End Sub

        Public Sub New()
            Me.jfields_RendererStrings()
        End Sub

        Private Sub jfields_RendererStrings()
            Me.f_ON_SURFACE_CREATED = "onSurfaceCreated"
            Me.f_ON_SURFACE_CHANGED = "onSurfaceChanged"
            Me.f_ON_DRAW_FRAME = "onDrawFrame"
            Me.f_ON_DRAW_FRAME_THREED = "onDrawFrameThreed"
            Me.f_ON_DRAW_FRAME_2D = "onDrawFrame2d"
        End Sub
    

        Public Shared Overloads Function getInstance() As RendererStrings
        Return RendererStrings.f_instance
        End Function
    End Class

End Namespace


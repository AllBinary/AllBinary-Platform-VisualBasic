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

    Public Class RendererStateFactory
        Public f_loaded As Boolean
        Public f_surfaceChanged As Boolean
        Public Shared f_instance As RendererStateFactory

        Shared Sub New()
            RendererStateFactory.f_instance = New RendererStateFactory()
        End Sub

        Public Sub New()
            Me.jfields_RendererStateFactory()
        End Sub

        Private Sub jfields_RendererStateFactory()
            Me.f_loaded = False
            Me.f_surfaceChanged = False
        End Sub
    

        Public Shared Overloads Function getInstance() As RendererStateFactory
        Return RendererStateFactory.f_instance
        End Function
    

        Public Overridable Overloads Sub setLoaded(ByVal loaded As Boolean)
        Me.f_loaded = loaded
        End Sub
    

        Public Overridable Overloads Function isLoaded() As Boolean
        Return Me.f_loaded
        End Function
    

        Public Overridable Overloads Sub setSurfaceChanged(ByVal initialized As Boolean)
        Me.f_surfaceChanged = initialized
        End Sub
    

        Public Overridable Overloads Function isSurfaceChanged() As Boolean
        Return Me.f_surfaceChanged
        End Function
    End Class

End Namespace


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

    Public Class CaptionAnimationHelperBase
        Inherits Animation
        Public Shared f_INSTANCE As CaptionAnimationHelperBase

        Shared Sub New()
            CaptionAnimationHelperBase.f_INSTANCE = New CaptionAnimationHelperBase()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function isShowing() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub tick()
        End Sub
    

        Public Overridable Overloads Sub update(ByVal message As String, ByVal basicColor_ As BasicColor)
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        End Sub
    End Class

End Namespace


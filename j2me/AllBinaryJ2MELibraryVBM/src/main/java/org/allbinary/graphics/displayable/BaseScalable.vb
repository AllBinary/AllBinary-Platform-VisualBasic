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

    Public Class BaseScalable
        Implements ScalableListener

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getRatio(ByVal ratio As Single) As Single
        Return CSng(1)
        End Function
    

        Public Overridable Overloads Function getLeft(ByVal xOffset As Integer) As Integer
        Return -1
        End Function
    

        Public Overridable Overloads Function getTop(ByVal yOffset As Integer) As Integer
        Return -1
        End Function
    

        Public Overridable Overloads Sub scale(ByVal ratio As Single)
        End Sub

        Private Function jimpl_ScalableListener_getRatio_1(ByVal jp0 As Single) As Single Implements ScalableListener.getRatio
            Return Me.getRatio(jp0)
        End Function

        Private Function jimpl_ScalableListener_getLeft_2(ByVal jp0 As Integer) As Integer Implements ScalableListener.getLeft
            Return Me.getLeft(jp0)
        End Function

        Private Function jimpl_ScalableListener_getTop_3(ByVal jp0 As Integer) As Integer Implements ScalableListener.getTop
            Return Me.getTop(jp0)
        End Function

        Private Sub jimpl_ScalableListener_scale_4(ByVal jp0 As Single) Implements ScalableListener.scale
            Me.scale(jp0)
        End Sub
    End Class

End Namespace


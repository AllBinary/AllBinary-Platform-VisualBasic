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

    Public Class ColorUtil
        Public Shared f_instance As ColorUtil

        Shared Sub New()
            ColorUtil.f_instance = New ColorUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ColorUtil
        Return ColorUtil.f_instance
        End Function
    

        Public Overridable Overloads Function isGreyishOrWhiteLike(ByVal color As Color) As Boolean
        If ((JMath.abs(color.getRed() - color.getGreen()) > 20) OrElse (JMath.abs(color.getRed() - color.getBlue()) > 20)) OrElse (JMath.abs(color.getGreen() - color.getBlue()) > 20) Then
            Return False
        End If
        Return True
        End Function
    

        Public Overridable Overloads Function isDark(ByVal color As Color) As Boolean
        If ((color.getRed() < &H77) AndAlso (color.getRed() < &H77)) AndAlso (color.getRed() < &H77) Then
            Return True
        End If
        Return False
        End Function
    End Class

End Namespace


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

    Public Class ImageJ2SEUtil
        Public f_TRANSPARENT_COLOR As Color
        Public Shared f_instance As ImageJ2SEUtil

        Shared Sub New()
            ImageJ2SEUtil.f_instance = New ImageJ2SEUtil()
        End Sub

        Public Sub New()
            Me.jfields_ImageJ2SEUtil()
        End Sub

        Private Sub jfields_ImageJ2SEUtil()
            Me.f_TRANSPARENT_COLOR = New Color(0, 0, 0, 0)
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageJ2SEUtil
        Return ImageJ2SEUtil.f_instance
        End Function
    End Class

End Namespace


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

    Public Class AlphaProcessor
        Inherits AlphaBaseProcessor
        Public Shared f_instanceC As AlphaProcessor

        Shared Sub New()
            AlphaProcessor.f_instanceC = New AlphaProcessor()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As AlphaProcessor
        Return AlphaProcessor.f_instanceC
        End Function
    

        Public Overloads Overrides Sub setAlpha(ByVal imageModifierUtil_ As ImageModifierUtil, ByVal originalImage As Image, ByVal imageToShow As Image, ByVal alpha As Integer)
        imageModifierUtil_.setAlpha3(imageToShow, alpha)
        End Sub
    End Class

End Namespace


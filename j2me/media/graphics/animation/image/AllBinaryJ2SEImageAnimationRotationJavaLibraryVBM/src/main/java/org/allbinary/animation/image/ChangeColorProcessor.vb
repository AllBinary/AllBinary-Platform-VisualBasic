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

    Public Class ChangeColorProcessor
        Inherits ModifierBaseProcessor
        Public Shared f_instanceC As ChangeColorProcessor

        Shared Sub New()
            ChangeColorProcessor.f_instanceC = New ChangeColorProcessor()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ChangeColorProcessor
        Return ChangeColorProcessor.f_instanceC
        End Function
    

        Public Overloads Overrides Sub updateColor(ByVal imageModifierUtil_ As ImageModifierUtil, ByVal originalImage As Image, ByVal imageToShow As Image, ByVal index As Integer, ByVal basicColor_ As BasicColor)
        imageModifierUtil_.changeColor(originalImage, imageToShow, index, basicColor_)
        End Sub
    End Class

End Namespace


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

    Public Class ModifierBaseProcessor
        Public Shared f_instance As ModifierBaseProcessor

        Shared Sub New()
            ModifierBaseProcessor.f_instance = New ModifierBaseProcessor()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ModifierBaseProcessor
        Return ModifierBaseProcessor.f_instance
        End Function
    

        Public Overridable Overloads Sub updateColor(ByVal imageModifierUtil_ As ImageModifierUtil, ByVal originalImage As Image, ByVal imageToShow As Image, ByVal index As Integer, ByVal basicColor_ As BasicColor)
        End Sub
    

        Public Overridable Overloads Sub updateAlpha(ByVal imageModifierUtil_ As ImageModifierUtil, ByVal originalImage As Image, ByVal imageToShow As Image, ByVal index As Integer, ByVal alpha As Integer)
        End Sub
    End Class

End Namespace


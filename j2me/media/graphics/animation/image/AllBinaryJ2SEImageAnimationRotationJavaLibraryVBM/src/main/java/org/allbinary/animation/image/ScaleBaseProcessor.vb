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

    Public Class ScaleBaseProcessor
        Public Shared f_instance As ScaleBaseProcessor

        Shared Sub New()
            ScaleBaseProcessor.f_instance = New ScaleBaseProcessor()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ScaleBaseProcessor
        Return ScaleBaseProcessor.f_instance
        End Function
    

        Public Overridable Overloads Sub update(ByVal originalImage As Image, ByVal originalImageArray As Image(), ByVal imageToShowArray As Image(), ByVal index As Integer, ByVal scaleX As Single, ByVal scaleY As Single, ByVal maxScaleX As Single, ByVal maxScaleY As Single)
        End Sub
    End Class

End Namespace


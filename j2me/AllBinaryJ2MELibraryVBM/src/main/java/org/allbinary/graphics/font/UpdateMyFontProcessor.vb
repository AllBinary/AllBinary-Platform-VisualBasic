' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class UpdateMyFontProcessor
        Inherits MyFontProcessor
        Public f_updateMeasurementProcessor As UpdateMyFontInterface
    

        Public Sub New(ByVal keyValueDrawCharArray As UpdateMyFontInterface)
        Me.f_updateMeasurementProcessor = keyValueDrawCharArray
        End Sub
    

        Public Overloads Overrides Sub process(ByVal graphics_ As Graphics)
        Me.f_updateMeasurementProcessor.updateMeasurement(graphics_)
        End Sub
    End Class

End Namespace


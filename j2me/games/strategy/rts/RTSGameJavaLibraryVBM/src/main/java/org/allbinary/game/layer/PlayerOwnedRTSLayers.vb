' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class PlayerOwnedRTSLayers
        Public f_rtsLayerList As BasicArrayList

        Public Sub New()
            Me.jfields_PlayerOwnedRTSLayers()
        End Sub

        Private Sub jfields_PlayerOwnedRTSLayers()
            Me.f_rtsLayerList = New BasicArrayListD()
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("All: ")
        stringBuffer.appendint(Me.f_rtsLayerList.size())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace


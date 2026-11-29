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

    Public Class ABToGBUtil
        Public f_abCanvas As Canvas
        Public f_allBinaryGameLayerManager As AllBinaryGameLayerManager
        Public Shared f_instance As ABToGBUtil

        Shared Sub New()
            ABToGBUtil.f_instance = New ABToGBUtil()
        End Sub

        Public Sub New()
            Me.jfields_ABToGBUtil()
        End Sub

        Private Sub jfields_ABToGBUtil()
            Me.f_abCanvas = NullCanvas.f_NULL_CANVAS
            Me.f_allBinaryGameLayerManager = AllBinaryGameLayerManager.getNullInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ABToGBUtil
        Return ABToGBUtil.f_instance
        End Function
    End Class

End Namespace

